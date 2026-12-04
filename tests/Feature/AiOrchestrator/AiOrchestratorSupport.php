<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\AiOrchestrator\Models\AiInvocationTelemetry;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const AIO_API = '/api/v1/ai-orchestrator';

/**
 * Builders of the AI orchestrator tests (Mod 119): a Swiss company and another one, an owner signed in, routing policies saved through the
 * API, members with their own permissions, and the telemetry rows of a month of use.
 */
function aioSetUp(object $test, string $role = 'owner'): void
{
    $test->travelTo('2027-02-10 09:00:00');
    $test->tenant = Tenant::create(['name' => 'Studio AI '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Studio AI SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Altro Studio', 'legal_name' => 'Altro Studio SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function aioLocalPayload(array $overrides = []): array
{
    return array_merge([
        'primary_provider' => 'LocalOllama',
        'model_identifier' => 'llama3.3:70b',
        'endpoint_base_url' => 'http://gpu01:11434',
        'data_residency_mode' => 'CloudAllowed',
        'enable_pii_scrubbing_before_cloud_call' => true,
    ], $overrides);
}

/**
 * A cloud primary (Gemini) with a local Ollama fallback on its own host.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function aioCloudPayload(array $overrides = []): array
{
    return array_merge([
        'primary_provider' => 'GoogleGemini',
        'model_identifier' => 'gemini-2.5-pro',
        'api_key' => 'AIza-test-key-1234',
        'fallback_provider' => 'LocalOllama',
        'fallback_model_identifier' => 'llama3.3:70b',
        'fallback_endpoint_base_url' => 'http://gpu01:11434',
        'data_residency_mode' => 'CloudAllowed',
        'enable_pii_scrubbing_before_cloud_call' => true,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $payload
 */
function aioPut(object $test, string $capability, array $payload): TestResponse
{
    return $test->putJson(AIO_API.'/routing-policies/'.$capability, $payload);
}

/**
 * @param  array<string, mixed>  $payload
 */
function aioConfigure(object $test, string $capability, array $payload): TestResponse
{
    return aioPut($test, $capability, $payload)->assertOk();
}

/**
 * A member of the company with the given role and permissions; the session stays on the previous user.
 *
 * @param  list<string>  $permissions
 */
function aioMember(object $test, array $permissions, string $role = 'member'): User
{
    $previous = $test->actor;
    $user = User::create(['name' => ucfirst($role), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($test->tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode($permissions)]);
    treasuryActAs($test, $previous);

    return $user;
}

/**
 * One telemetry row of the active company.
 *
 * @param  array<string, mixed>  $overrides
 */
function aioTelemetry(object $test, array $overrides = []): AiInvocationTelemetry
{
    return AiInvocationTelemetry::query()->create(array_merge([
        'tenant_id' => $test->tenant->id,
        'task_capability' => 'ChatCopilot',
        'provider_used' => 'GoogleGemini',
        'model_used' => 'gemini-2.5-pro',
        'is_fallback' => false,
        'is_cache_hit' => false,
        'input_tokens' => 1000,
        'output_tokens' => 500,
        'estimated_cost' => '0.250000',
        'currency' => 'CHF',
        'latency_ms' => 800,
        'pii_redacted_count' => 2,
        'status' => 'Success',
    ], $overrides));
}

/**
 * @return array<string, mixed>
 */
function aioGeminiAnswer(string $text = 'Risposta del modello', int $in = 120, int $out = 30): array
{
    return [
        'candidates' => [['content' => ['parts' => [['text' => $text]]]]],
        'usageMetadata' => ['promptTokenCount' => $in, 'candidatesTokenCount' => $out],
    ];
}

/**
 * @return array<string, mixed>
 */
function aioOllamaAnswer(string $text = 'Risposta locale', int $in = 80, int $out = 20): array
{
    return ['message' => ['role' => 'assistant', 'content' => $text], 'prompt_eval_count' => $in, 'eval_count' => $out];
}
