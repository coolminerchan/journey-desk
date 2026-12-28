import assert from 'node:assert/strict'
import { test } from 'node:test'
import { generateKeyPairSync, createHash, sign } from 'node:crypto'
import { mkdtemp, mkdir, rm, writeFile, readFile, copyFile, realpath } from 'node:fs/promises'
import { join, resolve, dirname } from 'node:path'
import { fileURLToPath } from 'node:url'
import { tmpdir } from 'node:os'
import { execFile } from 'node:child_process'
import { promisify } from 'node:util'
import { ClientUpdater } from '../client-update.mjs'
import { createManifest, apply, makePlan, EXECUTABLE } from '../client-update-install.mjs'

const run = promisify(execFile), digest = bytes => createHash('sha256').update(bytes).digest('hex')
const scripts = dirname(dirname(fileURLToPath(import.meta.url)))
for (const signedInventory of [true, false]) test('prepared update survives offline restart; signed inventory: ' + signedInventory, async () => {
  const base = await realpath(await mkdtemp(join(tmpdir(), 'journey-signed-test-')))
  try {
    const { publicKey, privateKey } = generateKeyPairSync('ed25519')
    const trust = { public_key: publicKey.export({ type: 'spki', format: 'pem' }), repository: 'test/fixture' }
    const install = join(base, 'install'), bundle = join(base, 'package'), userData = join(base, 'user-data')
    const make = async (root, version) => {
      const files = { [EXECUTABLE]: 'host', 'runtime/node.exe': 'fixture', 'resources/app/product.json': JSON.stringify({ role:'client', version }),
        'resources/app/client-update.json': JSON.stringify(trust), 'resources/app/main.mjs': version,
        'resources/app/rendered/index.html':'ok', 'resources/dependencies/tools/python/python.exe':'python',
        'resources/core/overfield-client.exe':'sdk','resources/core/overfield-server.exe':'sdk','resources/pcgame/PCGameSDK.dll':'sdk',
        'resources/offline/Lolo.exe':'engine','resources/offline/Lolo-source.zip':'source' }
      for (const [name,value] of Object.entries(files)) {
        await mkdir(dirname(join(root,name)),{recursive:true}); await writeFile(join(root,name), value)
      }
      for (const name of ['client_update_package.py', 'client_update_delta.py']) {
        await copyFile(join(scripts, name), join(root, 'resources/app', name))
      }
      await createManifest(root,version)
    }
    await make(install,'1.0.3'); await make(bundle,'1.1.0'); await mkdir(userData)
    const zip = join(base,'fixture.zip')
    await run('python',['-c', "import sys,zipfile,pathlib; p=pathlib.Path(sys.argv[1]); z=zipfile.ZipFile(sys.argv[2],'w'); [z.write(f,'Journey-Desk-1.1.0-Windows-x64/'+f.relative_to(p).as_posix()) for f in p.rglob('*') if f.is_file()]; z.close()", bundle, zip])
    const data = await readFile(zip), payload = { schema:1,role:'client',repository:trust.repository,version:'1.1.0',
      url:'https://github.com/test/fixture/releases/download/1.1.0/client.zip',bytes:data.length,sha256:digest(data) }
    if (signedInventory) payload.target_manifest_sha256 = digest(await readFile(join(bundle,'app-files.json')))
    const body = Buffer.from(JSON.stringify(payload)), envelope = { payload:body.toString('base64'),signature:sign(null,body,privateKey).toString('base64') }
    const ctx = { here:join(install,'resources/app'), userData, python:()=> 'python',
      command:(exe,args)=>({done:run(exe,args,{windowsHide:true}).then(v=>v.stdout)}) }
    const first = new ClientUpdater(ctx,{fetcher:async url=>new Response(url.pathname.endsWith('json') ? JSON.stringify(envelope):data)})
    await first.check(); await first.prepare()
    let requests = 0
    const reopen = () => new ClientUpdater(ctx,{fetcher:async()=>{requests++;throw Error('offline')}})
    const second = reopen()
    assert.equal(await second.restorePrepared(),true)
    const stage = second.installed.path, helper = join(base,'helper')
    await mkdir(helper)
    const plan = await makePlan(install,stage,helper,'1.1.0',[],second.installed.manifestHash)
    await writeFile(join(stage,'resources/app/main.mjs'),'modified')
    assert.equal(await reopen().restorePrepared(),false)
    await assert.rejects(apply(plan))
    await writeFile(join(stage,'resources/app/main.mjs'),'1.1.0')
    const record = join(userData,'updates/prepared.json'), before = await readFile(record,'utf8')
    await writeFile(record, JSON.stringify({...JSON.parse(before),envelope:{...envelope,signature:'AAAA'}}))
    assert.equal(await reopen().restorePrepared(),false)
    await writeFile(record,before)
    await apply(plan)
    assert.equal(await readFile(join(install,'resources/app/main.mjs'),'utf8'),'1.1.0')
    assert.equal(await reopen().restorePrepared(),false)
    assert.equal(requests,0)
  } finally { assert.equal(dirname(base),await realpath(tmpdir())); await rm(base,{recursive:true,force:true}) }
})
