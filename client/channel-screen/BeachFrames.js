// Runs in the supported Bilibili embed. Only pixels from a browser-readable,
// unprotected video element enter the local screen buffer.
(() => {
  const bridge = window.chrome.webview;
  let pixels, video, inFlight = false, last = -1000;
  let quality=2;
  let anchor, offset, lastSeek = -5000, volume = 0;
  const canvas = document.createElement('canvas');
  const ctx = canvas.getContext('2d', {alpha:false, willReadFrequently:true});
  const send = msg => bridge.postMessage(msg);
  const stop = reason => { pixels = null; send({kind:'error', reason}); };
  bridge.addEventListener('message', e => {
    if (pixels && Number.isFinite(e.data?.clock)) { offset=e.data.clock; anchor=performance.now(); }
    if ([1,2,3].includes(e.data?.quality)) quality=e.data.quality;
    if (e.data === 'ready') inFlight = false;
    if (Number.isFinite(e.data?.volume) && e.data.volume >= 0 && e.data.volume <= 1) volume = e.data.volume;
  });
  bridge.addEventListener('sharedbufferreceived', e => {
    pixels = new Uint8Array(e.getBuffer());
    const live = e.additionalData.live === true;
    offset = e.additionalData.offset;
    anchor = performance.now();
    const tick = () => {
      if (!pixels) return;
      const current = document.querySelector('video');
      if (!current || current.readyState < 2) return;
      if (current.mediaKeys) { stop('protected'); return; }
      const now = performance.now();
      const target = offset + (now-anchor)/1000;
      const d = current.duration;
      if (current.ended || !live && Number.isFinite(d) && d>0 && target>=d) {
        pixels=null; send({kind:'ended'}); return;
      }
      current.muted = volume === 0;
      if (current.volume !== volume) current.volume = volume;
      const delta = target-current.currentTime;
      if (!live && !current.seeking && Number.isFinite(d) && target<d-.3) {
        if (Math.abs(delta)>.65 && now-lastSeek>1800) {
          current.currentTime=target; lastSeek=now;
        } else current.playbackRate = Math.abs(delta)>.13 ? Math.max(.96,Math.min(1.04,1+delta*.08)) : 1;
      }
      if (current.paused) current.play().catch(()=>{});
      if (video !== current) {
        video=current;
        const sample = (ts,meta) => {
          if (!pixels || current!==video) return;
          current.requestVideoFrameCallback(sample);
          if (inFlight || current.seeking || ts-last<[0,64,40,26][quality] || !current.videoWidth) return;
          try {
            const w=current.videoWidth,h=current.videoHeight;
            // Limit work to the true source size. Fit its aspect ratio to the physical 16:9 screen.
            const maxW=[0,640,960,1280][quality],maxH=maxW*9/16;
            const scale=Math.min(1,maxW/w,maxH/h);
            const height=Math.min(maxH, Math.ceil(Math.max(h,w*9/16)*scale/2)*2);
            const width=Math.min(maxW, Math.ceil(height*16/9/2)*2);
            if(canvas.width!==width || canvas.height!==height){canvas.width=width;canvas.height=height;}
            const fit=Math.min(width/w,height/h);
            ctx.setTransform(1,0,0,-1,0,height);
            ctx.fillStyle="black";ctx.fillRect(0,0,width,height);
            ctx.drawImage(current,(width-w*fit)/2,(height-h*fit)/2,w*fit,h*fit);
            pixels.set(ctx.getImageData(0,0,width,height).data);
            last=ts;inFlight=true;
            send({kind:'frame',width,height,sourceWidth:w,sourceHeight:h,at:meta.mediaTime});
          } catch(err) {stop('unavailable');}
        };
        if(typeof current.requestVideoFrameCallback!=='function') {stop('runtime'); return;}
        current.requestVideoFrameCallback(sample);
      }
    };
    setInterval(tick,250);tick();
  });
})();
