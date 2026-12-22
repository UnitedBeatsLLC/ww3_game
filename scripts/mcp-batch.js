// Generic MCP batch driver: runs a JSON array of calls in one server lifetime.
// Usage: node scripts/mcp-batch.js <workdir> <cmd> <args...> -- <callsFile>
// callsFile: [{ "label": "x", "method": "tools/call", "params": {...}, "timeout": ms? }, ...]
// Full responses written to /tmp/mcp-out/<NN>-<label>.json; stdout gets 300-char summaries.
// NOTE: write callsFile with the write tool or `printf '%s'` — plain printf strips JSON escapes.
const { spawn } = require('child_process');
const fs = require('fs');
const sep = process.argv.indexOf('--');
const [workdir, cmd, ...rest] = process.argv.slice(2, sep);
const callsFile = process.argv[sep + 1];
const calls = JSON.parse(fs.readFileSync(callsFile, 'utf8'));
const outDir = '/tmp/mcp-out';
fs.mkdirSync(outDir, { recursive: true });
const child = spawn(cmd, rest, { cwd: workdir || process.cwd(), stdio: ['pipe', 'pipe', 'inherit'] });
let buf = '', id = 0; const pending = new Map();
child.stdout.on('data', d => {
  buf += d.toString();
  let i;
  while ((i = buf.indexOf('\n')) >= 0) {
    const line = buf.slice(0, i).trim(); buf = buf.slice(i + 1);
    if (!line) continue;
    try { const m = JSON.parse(line); if (m.id !== undefined && pending.has(m.id)) { pending.get(m.id)(m); pending.delete(m.id); } } catch {}
  }
});
const call = (m, p, t = 60000) => new Promise((res, rej) => {
  const k = ++id; pending.set(k, res);
  child.stdin.write(JSON.stringify({ jsonrpc: '2.0', id: k, method: m, params: p }) + '\n');
  setTimeout(() => { if (pending.has(k)) { pending.delete(k); rej(new Error('timeout ' + m)); } }, t);
});
(async () => {
  const init = await call('initialize', { protocolVersion: '2024-11-05', capabilities: {}, clientInfo: { name: 'ww3-batch', version: '0.1' } });
  console.log('SERVER:', JSON.stringify(init.result && init.result.serverInfo));
  child.stdin.write(JSON.stringify({ jsonrpc: '2.0', method: 'notifications/initialized' }) + '\n');
  let n = 0;
  for (const c of calls) {
    n++;
    try {
      const out = await call(c.method, c.params, c.timeout || 60000);
      const file = `${outDir}/${String(n).padStart(2, '0')}-${c.label.replace(/[^a-z0-9_-]/gi, '_')}.json`;
      fs.writeFileSync(file, JSON.stringify(out, null, 1));
      let s = JSON.stringify(out.result !== undefined ? out.result : out);
      const isErr = out.result && out.result.isError;
      console.log(`${isErr ? 'ERR ' : 'OK  '} ${c.label} -> ${file} :: ${s.slice(0, 300)}`);
    } catch (e) {
      console.log(`FAIL ${c.label} :: ${e.message}`);
    }
  }
  child.kill(); process.exit(0);
})().catch(e => { console.error('FATAL:', e.message); child.kill(); process.exit(1); });
