import { env, pipeline } from '../lib/transformers/transformers.min.js';
env.allowLocalModels = false;
let extractor = null;
export async function initModel(model) {
    if (!extractor) {
        env.backends.onnx.wasm.wasmPaths = { wasm: new URL('../lib/transformers/ort-wasm-simd-threaded.wasm', import.meta.url).href };
        extractor = await pipeline('feature-extraction', model, { device: 'wasm', dtype: 'q8' });
    }
}
export function normalizeForEmbedding(text) {
    return text.replace(/[\p{S}\p{Pc}]/gu, ' ').replace(/\s+/g, ' ').trim();
}
export async function embed(text) {
    const output = await extractor?.(normalizeForEmbedding(text), { pooling: 'mean', normalize: true });
    return Array.from(output?.data ?? []);
}
