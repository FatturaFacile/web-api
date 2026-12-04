<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Multi-AI and LLM orchestrator (Mod 119 / Issue #365)
|--------------------------------------------------------------------------
|
| Routing is stored per company (table tenant_ai_provider_routings); this file holds the platform defaults. Every label of the
| administration console lives in the translation store (seeder AiOrchestratorUiFrontendTranslations, group AI_ORCH).
|
| The prices are INDICATIVE list prices in USD per one million tokens and must be checked against the contract of the vendor:
| they feed the budget guard and the cost report, not an invoice. A local model (Ollama, vLLM) costs nothing.
|
*/

return [
    'cache' => [
        'enabled' => (bool) env('AI_ORCHESTRATOR_CACHE_ENABLED', true),
        'ttl_seconds' => (int) env('AI_ORCHESTRATOR_CACHE_TTL', 3600),
        // Only deterministic prompts (low temperature) are cached.
        'max_temperature' => 0.3,
    ],

    'http' => [
        'timeout_seconds' => (int) env('AI_ORCHESTRATOR_TIMEOUT', 90),
        'connect_timeout_seconds' => 10,
        'health_timeout_seconds' => 10,
    ],

    // Model used when a budget overrun degrades a capability to a local server and the policy names no local model of its own.
    'local_defaults' => [
        'ChatCopilot' => 'llama3.3:70b',
        'DocumentVisionOcr' => 'qwen2.5vl:7b',
        'TextEmbeddingsRag' => 'nomic-embed-text',
        'CodeAndFormulaGeneration' => 'qwen2.5-coder:32b',
        'AnomalyClassification' => 'llama3.3:70b',
    ],

    'rag' => [
        // Native pgvector dimension. A 768 dimension local embedding (nomic-embed-text) is zero padded to it: padding keeps the cosine similarity.
        'dimension' => 1536,
        'chunk_chars' => 1200,
        'chunk_overlap_chars' => 150,
        'max_chunks_per_entity' => 200,
        // Portable (SQLite) search: rows that pass the tenant and permission filter are ranked in the application, newest first up to this many.
        'candidate_limit' => 5000,
        'default_limit' => 8,
        'max_limit' => 50,
    ],

    // Model identifiers the console suggests per provider (technical names of the vendors; the administrator may type any other).
    'model_presets' => [
        'GoogleGemini' => ['gemini-2.5-pro', 'gemini-2.5-flash', 'text-embedding-004'],
        'OpenAi' => ['gpt-4o', 'gpt-4o-mini', 'text-embedding-3-small', 'text-embedding-3-large'],
        'GitHubCopilotModels' => ['openai/gpt-4o', 'openai/gpt-4o-mini', 'meta/llama-3.3-70b-instruct', 'openai/text-embedding-3-small'],
        'AnthropicClaude' => ['claude-3-7-sonnet-latest', 'claude-3-5-haiku-latest'],
        'LocalOllama' => ['llama3.3:70b', 'mistral-nemo', 'qwen2.5vl:7b', 'qwen2.5-coder:32b', 'nomic-embed-text'],
        'LocalVllm' => ['meta-llama/Llama-3.3-70B-Instruct', 'mistralai/Mistral-Nemo-Instruct-2407', 'Qwen/Qwen2.5-VL-7B-Instruct'],
    ],

    // Units of one USD, to total the cost of a company that changed its budget currency during the month. Indicative.
    'usd_rates' => ['USD' => 1.0, 'EUR' => 0.92, 'CHF' => 0.88],

    // USD per 1M tokens, first matching prefix of the model name wins; `*` is the default of the provider.
    'pricing' => [
        'GoogleGemini' => [
            'gemini-2.5-pro' => ['input' => 1.25, 'output' => 10.0],
            'gemini-2.5-flash' => ['input' => 0.30, 'output' => 2.50],
            'text-embedding' => ['input' => 0.15, 'output' => 0.0],
            '*' => ['input' => 1.25, 'output' => 10.0],
        ],
        'OpenAi' => [
            'gpt-4o-mini' => ['input' => 0.15, 'output' => 0.60],
            'gpt-4o' => ['input' => 2.50, 'output' => 10.0],
            'text-embedding-3-small' => ['input' => 0.02, 'output' => 0.0],
            'text-embedding-3-large' => ['input' => 0.13, 'output' => 0.0],
            '*' => ['input' => 2.50, 'output' => 10.0],
        ],
        'GitHubCopilotModels' => [
            'openai/gpt-4o-mini' => ['input' => 0.15, 'output' => 0.60],
            'openai/gpt-4o' => ['input' => 2.50, 'output' => 10.0],
            '*' => ['input' => 2.50, 'output' => 10.0],
        ],
        'AnthropicClaude' => [
            'claude-3-5-haiku' => ['input' => 0.80, 'output' => 4.0],
            '*' => ['input' => 3.0, 'output' => 15.0],
        ],
        'LocalOllama' => ['*' => ['input' => 0.0, 'output' => 0.0]],
        'LocalVllm' => ['*' => ['input' => 0.0, 'output' => 0.0]],
    ],
];
