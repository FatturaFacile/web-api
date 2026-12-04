<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

require_once __DIR__.'/AiOrchestratorSupport.php';

uses(RefreshDatabase::class);

test('a routing policy is saved, listed, and never shows its key', function (): void {
    aioSetUp($this);

    $saved = aioPut($this, 'ChatCopilot', aioCloudPayload())->assertOk();

    expect($saved->json('data.primary_provider'))->toBe('GoogleGemini')
        ->and($saved->json('data.has_api_key'))->toBeTrue()
        ->and($saved->json('data.api_key_last4'))->toBe('1234')
        ->and($saved->json('data.fallback_provider'))->toBe('LocalOllama')
        ->and($saved->json('data.fallback_endpoint_base_url'))->toBe('http://gpu01:11434')
        ->and($saved->json('data.endpoint_base_url'))->toBeNull();
    expect($saved->getContent())->not->toContain('AIza-test-key-1234');

    $list = $this->getJson(AIO_API.'/routing-policies')->assertOk();

    expect($list->json('data'))->toHaveCount(1)
        ->and($list->json('meta.missing_capabilities'))->toContain('DocumentVisionOcr')->and($list->json('meta.missing_capabilities'))->not->toContain('ChatCopilot')
        ->and(collect($list->json('meta.providers'))->firstWhere('provider', 'LocalOllama')['is_local'])->toBeTrue()
        ->and(collect($list->json('meta.providers'))->firstWhere('provider', 'AnthropicClaude')['supports_embeddings'])->toBeFalse();
    expect($list->getContent())->not->toContain('AIza-test-key-1234');
});

test('the API key is encrypted at rest and kept when it is not sent again', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());

    $raw = (string) DB::table('tenant_ai_provider_routings')->value('encrypted_api_key');
    expect($raw)->not->toBe('')->and($raw)->not->toContain('AIza-test-key-1234');

    // Saved again without a key: the stored one stays.
    $again = aioConfigure($this, 'ChatCopilot', aioCloudPayload(['api_key' => null, 'model_identifier' => 'gemini-2.5-flash']));

    expect($again->json('data.has_api_key'))->toBeTrue()->and($again->json('data.api_key_last4'))->toBe('1234')->and($again->json('data.model_identifier'))->toBe('gemini-2.5-flash')
        ->and(TenantAiProviderRouting::query()->firstOrFail()->encrypted_api_key)->toBe('AIza-test-key-1234');
});

test('the key is removed on request and does not carry over to another provider', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());

    // Another provider without a key: refused, the Gemini key is not reused.
    aioPut($this, 'ChatCopilot', aioCloudPayload(['primary_provider' => 'OpenAi', 'model_identifier' => 'gpt-4o', 'api_key' => null]))
        ->assertStatus(422)->assertJsonPath('code', 'api_key_required');

    aioConfigure($this, 'ChatCopilot', aioCloudPayload(['primary_provider' => 'LocalVllm', 'model_identifier' => 'meta-llama/Llama-3.3-70B-Instruct', 'api_key' => null, 'endpoint_base_url' => 'http://gpu01:8000', 'remove_api_key' => true]));

    expect(TenantAiProviderRouting::query()->firstOrFail()->hasApiKey())->toBeFalse();
});

test('the strict residency mode refuses a cloud provider on save', function (): void {
    aioSetUp($this);

    aioPut($this, 'ChatCopilot', aioCloudPayload(['data_residency_mode' => 'StrictLocalOnPremiseOnly', 'fallback_provider' => null]))
        ->assertForbidden()->assertJsonPath('code', 'residency_blocked');

    // A cloud fallback is refused too.
    aioPut($this, 'ChatCopilot', aioLocalPayload(['data_residency_mode' => 'StrictLocalOnPremiseOnly', 'fallback_provider' => 'OpenAi', 'fallback_model_identifier' => 'gpt-4o', 'fallback_api_key' => 'sk-test-0001']))
        ->assertForbidden()->assertJsonPath('code', 'residency_blocked');

    aioConfigure($this, 'ChatCopilot', aioLocalPayload(['data_residency_mode' => 'StrictLocalOnPremiseOnly']));
});

test('the regional mode accepts a cloud provider only with an explicit regional endpoint', function (): void {
    aioSetUp($this);

    aioPut($this, 'ChatCopilot', aioCloudPayload(['data_residency_mode' => 'EuChRegionOnly', 'fallback_provider' => null]))
        ->assertForbidden()->assertJsonPath('code', 'residency_blocked');

    aioConfigure($this, 'ChatCopilot', aioCloudPayload([
        'data_residency_mode' => 'EuChRegionOnly', 'fallback_provider' => null, 'endpoint_base_url' => 'https://europe-west6-aiplatform.googleapis.com',
    ]));
});

test('a cloud provider needs a key, Claude has no embeddings, and the fallback must differ', function (): void {
    aioSetUp($this);

    aioPut($this, 'ChatCopilot', aioCloudPayload(['api_key' => null]))->assertStatus(422)->assertJsonPath('code', 'api_key_required');
    aioPut($this, 'TextEmbeddingsRag', aioCloudPayload(['primary_provider' => 'AnthropicClaude', 'model_identifier' => 'claude-3-7-sonnet-latest', 'fallback_provider' => null]))
        ->assertStatus(422)->assertJsonPath('code', 'capability_not_supported');
    aioPut($this, 'ChatCopilot', aioLocalPayload(['fallback_provider' => 'LocalOllama', 'fallback_model_identifier' => 'llama3.3:70b', 'fallback_endpoint_base_url' => 'http://gpu01:11434']))
        ->assertStatus(422)->assertJsonPath('code', 'fallback_same_as_primary');
});

test('an unsafe endpoint is refused', function (): void {
    aioSetUp($this);

    foreach (['http://169.254.169.254/latest', 'ftp://gpu01/ollama', 'http://user:pass@gpu01:11434'] as $url) {
        aioPut($this, 'ChatCopilot', aioLocalPayload(['endpoint_base_url' => $url]))->assertStatus(422)->assertJsonPath('code', 'endpoint_invalid');
    }

    aioPut($this, 'ChatCopilot', aioCloudPayload(['endpoint_base_url' => 'http://eu.api.example.com', 'fallback_provider' => null]))->assertStatus(422)->assertJsonPath('code', 'endpoint_invalid');
});

test('a local provider without an endpoint gets the conventional one', function (): void {
    aioSetUp($this);

    $saved = aioConfigure($this, 'AnomalyClassification', aioLocalPayload(['endpoint_base_url' => null]));

    expect($saved->json('data.endpoint_base_url'))->toBe('http://localhost:11434');
});

test('the request is validated', function (): void {
    aioSetUp($this);

    aioPut($this, 'ChatCopilot', ['primary_provider' => 'Nope', 'data_residency_mode' => 'Anywhere'])->assertStatus(422)->assertJsonValidationErrors(['primary_provider', 'model_identifier', 'data_residency_mode']);
    $this->putJson(AIO_API.'/routing-policies/NotACapability', aioLocalPayload())->assertNotFound();
});

test('the residency mode of the company applies to every capability and is refused while a cloud route remains', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());

    $this->putJson(AIO_API.'/residency', ['data_residency_mode' => 'StrictLocalOnPremiseOnly'])
        ->assertStatus(422)->assertJsonPath('code', 'residency_conflicts')->assertJsonPath('context.capabilities', 'ChatCopilot');
    expect(TenantAiProviderRouting::query()->where('task_capability', 'ChatCopilot')->firstOrFail()->data_residency_mode->value)->toBe('CloudAllowed');

    aioConfigure($this, 'ChatCopilot', aioLocalPayload());
    $applied = $this->putJson(AIO_API.'/residency', ['data_residency_mode' => 'StrictLocalOnPremiseOnly'])->assertOk();

    expect($applied->json('data'))->toHaveCount(5);
    expect(collect($applied->json('data'))->pluck('data_residency_mode')->unique()->all())->toBe(['StrictLocalOnPremiseOnly']);
});

test('the monthly budget applies to every capability, creating the missing ones inactive and local', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());

    $saved = $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 250.5, 'budget_currency' => 'EUR', 'degrade_to_local_on_budget_exceeded' => false])->assertOk();
    $policies = collect($saved->json('data'));

    expect($policies)->toHaveCount(5)
        ->and($policies->pluck('monthly_token_budget_cap_amount')->unique()->all())->toBe(['250.50'])
        ->and($policies->pluck('budget_currency')->unique()->all())->toBe(['EUR'])
        ->and($policies->pluck('degrade_to_local_on_budget_exceeded')->unique()->all())->toBe([false]);

    $created = $policies->firstWhere('task_capability', 'DocumentVisionOcr');
    expect($created['is_active'])->toBeFalse()->and($created['primary_provider'])->toBe('LocalOllama');

    // A policy created later inherits the budget of the company.
    $later = aioConfigure($this, 'DocumentVisionOcr', aioLocalPayload(['model_identifier' => 'qwen2.5vl:7b']));
    expect($later->json('data.budget_currency'))->toBe('EUR')->and($later->json('data.monthly_token_budget_cap_amount'))->toBe('250.50');

    // The cap is removed with null.
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => null, 'budget_currency' => 'EUR'])->assertOk();
    expect(TenantAiProviderRouting::query()->whereNotNull('monthly_token_budget_cap_amount')->count())->toBe(0);
});

test('an invalid budget is refused', function (): void {
    aioSetUp($this);

    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => -5, 'budget_currency' => 'CHF'])->assertStatus(422)->assertJsonValidationErrors(['monthly_token_budget_cap_amount']);
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 10, 'budget_currency' => 'GBP'])->assertStatus(422)->assertJsonValidationErrors(['budget_currency']);
});

test('the connectivity test measures the latency and finds the model', function (): void {
    aioSetUp($this);
    Http::fake(['gpu01:11434/api/tags' => Http::response(['models' => [['name' => 'llama3.3:70b'], ['name' => 'nomic-embed-text:latest']]])]);

    $ok = $this->postJson(AIO_API.'/routing-policies/test-connectivity', [
        'task_capability' => 'ChatCopilot', 'provider' => 'LocalOllama', 'model' => 'llama3.3:70b', 'endpoint_base_url' => 'http://gpu01:11434',
    ])->assertOk();

    expect($ok->json('data.ok'))->toBeTrue()->and($ok->json('data.reachable'))->toBeTrue()->and($ok->json('data.model_available'))->toBeTrue()
        ->and($ok->json('data.latency_ms'))->toBeGreaterThanOrEqual(0)->and($ok->json('data.available_models'))->toContain('nomic-embed-text:latest');

    $missing = $this->postJson(AIO_API.'/routing-policies/test-connectivity', [
        'task_capability' => 'ChatCopilot', 'provider' => 'LocalOllama', 'model' => 'mistral-nemo', 'endpoint_base_url' => 'http://gpu01:11434',
    ])->assertOk();

    expect($missing->json('data.ok'))->toBeFalse()->and($missing->json('data.error_code'))->toBe('model_not_found');
});

test('the connectivity test uses the stored key, never returns it, and asks for one when there is none', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload(['fallback_provider' => null]));
    Http::fake(['generativelanguage.googleapis.com/*' => Http::response(['name' => 'models/gemini-2.5-pro'])]);

    $stored = $this->postJson(AIO_API.'/routing-policies/test-connectivity', ['task_capability' => 'ChatCopilot'])->assertOk();

    expect($stored->json('data.ok'))->toBeTrue()->and($stored->getContent())->not->toContain('AIza-test-key-1234');
    Http::assertSent(fn ($request): bool => $request->hasHeader('x-goog-api-key', 'AIza-test-key-1234'));

    $noKey = $this->postJson(AIO_API.'/routing-policies/test-connectivity', ['task_capability' => 'ChatCopilot', 'provider' => 'OpenAi', 'model' => 'gpt-4o'])->assertOk();
    expect($noKey->json('data.ok'))->toBeFalse()->and($noKey->json('data.error_code'))->toBe('api_key_required');

    $this->postJson(AIO_API.'/routing-policies/test-connectivity', ['task_capability' => 'AnomalyClassification'])->assertNotFound();
});

test('a strict local company cannot test a cloud provider: nothing may leave', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload(['data_residency_mode' => 'StrictLocalOnPremiseOnly']));
    Http::fake();

    $this->postJson(AIO_API.'/routing-policies/test-connectivity', ['task_capability' => 'ChatCopilot', 'provider' => 'OpenAi', 'model' => 'gpt-4o', 'api_key' => 'sk-test-0001'])
        ->assertForbidden()->assertJsonPath('code', 'residency_blocked');
    Http::assertNothingSent();
});

test('the policies of a company are invisible to another company', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload());

    $intruder = treasuryActor($this, 'owner', $this->otherTenant);

    expect($intruder->id)->not->toBe($this->actor->id);
    expect($this->getJson(AIO_API.'/routing-policies')->json('data'))->toBe([]);
});
