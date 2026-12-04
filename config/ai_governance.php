<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| AI governance and PII gateway (Mod 208 / Issue #454)
|--------------------------------------------------------------------------
|
| Technical constants of the gateway. The behaviour that a tenant decides (redaction mode, vault TTL, routing, budgets, human review) lives in the
| database (tenant_ai_policies, tenant_llm_routing_policies, ai_token_budgets) and is edited through the API.
|
*/

return [
    'vault' => [
        // Cache store of the ephemeral pseudonymisation vault (Redis in production). Null = the default store. Never a database store.
        'store' => env('AI_GOVERNANCE_VAULT_STORE'),
        'prefix' => 'ai-pii-vault',
        'min_ttl_seconds' => 30,
        'max_ttl_seconds' => 3600,
        'default_ttl_seconds' => 300,
    ],

    // Tenant dictionary (customer, supplier, contact and employee names) used by the named entity recognition.
    'names' => [
        'cache_ttl_seconds' => 600,
        'max_rows' => 20000,
        'min_length' => 3,
    ],

    // Characters of the redacted prompt and response kept in the audit log.
    'preview_length' => 400,

    'http' => [
        'timeout_seconds' => 60,
        'connect_timeout_seconds' => 10,
        'retries' => 1,
        'retry_sleep_ms' => 250,
        // Circuit breaker per provider endpoint: after N consecutive failures the endpoint is not called for the cooldown.
        'circuit_failure_threshold' => 5,
        'circuit_cooldown_seconds' => 60,
    ],

    'azure_api_version' => '2024-10-21',
    'anthropic_version' => '2023-06-01',

    // Reference conversion for the cost estimate when a price list is in another currency than the ledger.
    'chf_per_eur' => 0.94,

    /*
    | Price list in EUR per one million tokens, resolved by "provider:model", then "provider:*", then "*". Local models cost nothing per token.
    | The values are indicative list prices to be reviewed against the contract of the tenant.
    */
    'pricing_eur_per_million' => [
        'ollama:*' => ['input' => 0.0, 'output' => 0.0],
        'vllm:*' => ['input' => 0.0, 'output' => 0.0],
        'azure_openai_ch_north:gpt-4o' => ['input' => 2.5, 'output' => 10.0],
        'azure_openai_ch_north:gpt-4o-mini' => ['input' => 0.15, 'output' => 0.6],
        'azure_openai_ch_north:*' => ['input' => 2.5, 'output' => 10.0],
        'vertex_ai_eu:gemini-1.5-pro' => ['input' => 1.25, 'output' => 5.0],
        'vertex_ai_eu:*' => ['input' => 1.25, 'output' => 5.0],
        'anthropic_eu:*' => ['input' => 3.0, 'output' => 15.0],
        'openai_zdr:gpt-4o-mini' => ['input' => 0.15, 'output' => 0.6],
        'openai_zdr:*' => ['input' => 2.5, 'output' => 10.0],
        '*' => ['input' => 3.0, 'output' => 15.0],
    ],

    // Default action category (human in the loop) of the features that always end in a ledger, tax or HR mutation.
    'feature_action_category' => [
        'accounting_assistant' => 'accounting',
    ],

    // Baseline routes created for a tenant that has none (local models first, a Swiss region cloud deployment as the cloud option).
    'presets' => [
        'local' => ['provider' => 'ollama', 'model' => 'llama3.1:8b', 'endpoint' => 'http://localhost:11434', 'region' => 'CH'],
        'cloud' => ['provider' => 'azure_openai_ch_north', 'model' => 'gpt-4o-mini', 'endpoint' => 'https://example-ch-north.openai.azure.com', 'region' => 'CH'],
    ],
];
