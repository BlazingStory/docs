// Tokenizes texts with the JavaScript files the site serves.
// Usage: node tokenize.mjs <wwwroot folder> <model id> <input JSON file> <output JSON file>
import { readFile, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';

// The bundle is built for browsers and reads "self" while it loads, so this has to come before the imports below.
globalThis.self = globalThis;

const [wwwroot, modelId, inputPath, outputPath] = process.argv.slice(2);
const importFromSite = (path) => import(pathToFileURL(join(wwwroot, path)).href);

const { normalizeForEmbedding } = await importFromSite('js/search-embeddings.js');
const { AutoTokenizer } = await importFromSite('lib/transformers/transformers.min.js');

const tokenizer = await AutoTokenizer.from_pretrained(modelId);
const texts = JSON.parse(await readFile(inputPath, 'utf8'));

// "encode" is used because calling the tokenizer itself needs an ONNX runtime, which this bundle lacks on Node.js.
const results = texts.map(text => {
    const normalizedText = normalizeForEmbedding(text);
    return { normalizedText, tokenIds: tokenizer.encode(normalizedText) };
});

await writeFile(outputPath, JSON.stringify(results));
