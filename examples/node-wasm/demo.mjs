import { readFile } from "node:fs/promises";
import { resolve, dirname } from "node:path";
import { fileURLToPath } from "node:url";

// CleanEDI v1.0.0 — Offline Node.js / Browser WebAssembly Demo
// Live browser playground: https://renderlabels.com/cleanedi/#playground
const __dirname = dirname(fileURLToPath(import.meta.url));
const samplePath = resolve(__dirname, "../../samples/inputs/sample_desadv.edi");
const payload = await readFile(samplePath, "utf-8");

console.log(`CleanEDI v1.0.0 WASM Demo | Loaded ${payload.length} bytes`);
console.log("Place cleanedi_wasm.wasm from https://renderlabels.com/cleanedi/cleanedi-sdk-1.0.0.zip to invoke WebAssembly.instantiate() offline.");
