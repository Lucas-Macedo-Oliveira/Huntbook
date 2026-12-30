// Capturas em resolução real (o painel do navegador embutido tem só ~400 px): Edge headless via CDP. Uso: node tools/cdp-shot.mjs steps.json
import { spawn } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
const steps = JSON.parse(readFileSync(process.argv[2], 'utf8'));
const dir = process.env.SHOTS || 'D:/claude-scratch/shots'; /* no HD (D:), nunca no SSD (C:) */
import { mkdirSync, rmSync } from 'node:fs'; mkdirSync(dir, { recursive: true });
const port = 9300 + Math.floor(Math.random() * 600); /* porta e perfil próprios: várias capturas podem rodar ao mesmo tempo */
const ed = spawn('C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', ['--headless', '--disable-gpu', '--hide-scrollbars', `--remote-debugging-port=${port}`, `--user-data-dir=${dir}/edgecdp-${port}`, 'about:blank'], { stdio: 'ignore' });
const sleep = ms => new Promise(r => setTimeout(r, ms));
let page;
for (let i = 0; i < 50 && !page; i++) { await sleep(200); try { page = (await (await fetch(`http://127.0.0.1:${port}/json/list`)).json()).find(t => t.type === 'page'); } catch {} }
const ws = new WebSocket(page.webSocketDebuggerUrl); await new Promise(r => ws.onopen = r);
let id = 0; const pend = {};
ws.onmessage = m => { const d = JSON.parse(m.data); if (d.method === 'Runtime.exceptionThrown') console.log('EXC', d.params.exceptionDetails.exception?.description || d.params.exceptionDetails.text); if (d.method === 'Runtime.consoleAPICalled' && ['error','assert'].includes(d.params.type)) console.log('CONSOLE', d.params.type, JSON.stringify(d.params.args.map(a => a.value ?? a.description))); if (d.id && pend[d.id]) { pend[d.id](d); delete pend[d.id]; } };
const cmd = (method, params = {}) => new Promise(r => { pend[++id] = r; ws.send(JSON.stringify({ id, method, params })); });
await cmd('Page.enable'); await cmd('Runtime.enable');
for (const s of steps) {
  if (s.size) await cmd('Emulation.setDeviceMetricsOverride', { width: s.size[0], height: s.size[1], deviceScaleFactor: 1, mobile: false });
  if (s.net) { await cmd('Network.enable'); await cmd('Network.setCacheDisabled', { cacheDisabled: true }); await cmd('Network.emulateNetworkConditions', { offline: false, latency: s.net[0], downloadThroughput: s.net[1], uploadThroughput: s.net[1] }); } // [ms, bytes/s]: simula o link público lento
  if (s.go) { await cmd('Page.navigate', { url: s.go }); await sleep(s.after || 4000); }
  if (s.wait) await sleep(s.wait);
  if (s.js) { const r = await cmd('Runtime.evaluate', { expression: s.js, awaitPromise: true, returnByValue: true }); console.log(JSON.stringify(r.result?.result?.value ?? r.result?.exceptionDetails?.exception?.description ?? r)); }
  if (s.shot) { const r = await cmd('Page.captureScreenshot', { format: 'png' }); writeFileSync(`${dir}/${s.shot}`, Buffer.from(r.result.data, 'base64')); console.log('shot', s.shot); }
}
ws.close(); ed.kill(); await sleep(800); try { rmSync(`${dir}/edgecdp-${port}`, { recursive: true, force: true }); } catch {} /* o perfil do Edge é descartável */
