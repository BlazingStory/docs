// Computes the embedding vector of a search text in the browser, with the same model the build
// time index generator uses. Both sides have to use the same quantized ONNX file and the same
// tokenization, otherwise every search result silently breaks. "Docs.Test" checks that.
import { env, type FeatureExtractionPipeline, pipeline } from '../lib/transformers/transformers.min.js';

// Skips the library's default attempt to fetch the model from a same-origin "/models/" path first,
// which always 404s here since we don't host a local copy, before it falls back to the hub.
env.allowLocalModels = false;

let extractor: FeatureExtractionPipeline | null = null;

/**
 * Loads the feature extraction pipeline used to compute the embedding vectors.
 * The first call downloads about 23 MB, which the browser keeps in its cache storage,
 * so later visits do not pay for it again. Calling this again does nothing.
 *
 * @param {string} model - The name of the model to load for feature extraction.
 * @returns {Promise<void>} A promise that resolves once the model is ready.
 */
export async function initModel(model: string): Promise<void> {
    if (!extractor) {
        // Loads the ONNX runtime from this site. The default is a CDN, which the Content Security Policy blocks.
        env.backends.onnx.wasm!.wasmPaths = { wasm: new URL('../lib/transformers/ort-wasm-simd-threaded.wasm', import.meta.url).href };

        // "q8" is "model_quantized.onnx", the file the index generator uses.
        extractor = await pipeline('feature-extraction', model, { device: 'wasm', dtype: 'q8' });
    }
}

/**
 * Normalizes the given text before it goes to the tokenizer.
 *
 * The text is stripped of every symbol character, because the two tokenizers disagree about
 * them: "Microsoft.ML.Tokenizers", which the build time index generator uses, drops each of them,
 * while the one here keeps each as its own token. Characters such as "<", ">", "=" and "→" are
 * common in this content, so leaving that difference in place would put the search queries in a
 * slightly different embedding space than the index. Connector punctuation such as "_" is stripped
 * too, since the tokenizer here splits a word at it while "Microsoft.ML.Tokenizers" keeps it inside
 * the word, so "my_component" would get different tokens on each side. The counterpart of this
 * lives in "MarkdownChunker.NormalizeForEmbedding" of the index generator, and the two have to keep
 * doing the same thing.
 *
 * @param {string} text - The input text to normalize.
 * @returns {string} The normalized text.
 */
export function normalizeForEmbedding(text: string): string {
    return text.replace(/[\p{S}\p{Pc}]/gu, ' ').replace(/\s+/g, ' ').trim();
}

/**
 * Computes a normalized embedding vector for the given text.
 *
 * @param {string} text - The input text to embed.
 * @returns {Promise<number[]>} A promise that resolves to the embedding vector as an array of numbers.
 */
export async function embed(text: string): Promise<number[]> {
    const output = await extractor?.(normalizeForEmbedding(text), { pooling: 'mean', normalize: true });
    return Array.from(output?.data ?? []);
}
