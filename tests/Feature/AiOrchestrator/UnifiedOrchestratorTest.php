<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Testing\TestResponse;
use Modules\AiOrchestrator\Domain\Contracts\IUnifiedAiOrchestrator;
use Modules\AiOrchestrator\Domain\Enums\InvocationStatus;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\Exceptions\DataResidencyViolationException;
use Modules\AiOrchestrator\Domain\Exceptions\TenantAiBudgetExceededException;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;
use Modules\AiOrchestrator\Infrastructure\Services\AiSemanticCache;
use Modules\AiOrchestrator\Models\AiInvocationTelemetry;

require_once __DIR__.'/AiOrchestratorSupport.php';

uses(RefreshDatabase::class);

const AIO_GEMINI = 'generativelanguage.googleapis.com/*';
const AIO_OLLAMA = 'gpu01:11434/*';

function aioDispatch(object $test, array $payload = []): TestResponse
{
    return $test->postJson(AIO_API.'/dispatch', array_merge(['task_capability' => 'ChatCopilot', 'prompt' => 'Riassumi il fatturato del trimestre.'], $payload));
}

function aioLastTelemetry(): AiInvocationTelemetry
{
    return AiInvocationTelemetry::query()->latest('created_at')->latest('id')->firstOrFail();
}

test('the prompt goes to the primary provider and the answer carries provider, model, tokens, cost and latency', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer('Il fatturato è cresciuto.', 1_000_000, 100_000))]);

    $response = aioDispatch($this)->assertOk();

    expect($response->json('data.content'))->toBe('Il fatturato è cresciuto.')
        ->and($response->json('data.provider'))->toBe('GoogleGemini')->and($response->json('data.model'))->toBe('gemini-2.5-pro')
        ->and($response->json('data.input_tokens'))->toBe(1_000_000)->and($response->json('data.output_tokens'))->toBe(100_000)
        ->and($response->json('data.status'))->toBe('Success')->and($response->json('data.cache_hit'))->toBeFalse()->and($response->json('data.fallback_used'))->toBeFalse()
        ->and($response->json('data.currency'))->toBe('CHF')
        // 1M input at 1.25 USD + 100k output at 10 USD = 2.25 USD, times 0.88 (indicative USD to CHF rate).
        ->and((float) $response->json('data.cost'))->toEqualWithDelta(1.98, 0.001);

    $row = aioLastTelemetry();
    expect($row->provider_used->value)->toBe('GoogleGemini')->and($row->status)->toBe(InvocationStatus::Success)->and($row->input_tokens)->toBe(1_000_000)
        ->and($row->is_cache_hit)->toBeFalse()->and($row->is_fallback)->toBeFalse()->and($row->tenant_id)->toBe($this->tenant->id)->and($row->user_id)->toBe($this->actor->id);
});

test('personal data never reaches a cloud provider and is restored in the answer', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer('Il lavoratore [AHV_01] di [PERSON_01] ha IBAN [IBAN_01].'))]);

    $response = aioDispatch($this, [
        'prompt' => 'Verifica AHV 756.1234.5678.97 di Mario Rossi, IBAN CH93 0076 2011 6238 5295 7, mail mario.rossi@example.ch.',
        'system' => 'Rispondi per Mario Rossi.',
        'entities' => [['type' => 'PERSON', 'value' => 'Mario Rossi']],
    ])->assertOk();

    Http::assertSent(function (Request $request): bool {
        $sent = json_encode($request->data());

        return str_contains((string) $sent, '[AHV_01]') && str_contains((string) $sent, '[PERSON_01]') && str_contains((string) $sent, '[IBAN_01]') && str_contains((string) $sent, '[EMAIL_01]')
            && ! str_contains((string) $sent, '756.1234.5678.97') && ! str_contains((string) $sent, 'Mario Rossi') && ! str_contains((string) $sent, 'mario.rossi@example.ch')
            && ! str_contains((string) $sent, 'CH93 0076');
    });

    expect($response->json('data.content'))->toBe('Il lavoratore 756.1234.5678.97 di Mario Rossi ha IBAN CH93 0076 2011 6238 5295 7.')
        ->and($response->json('data.pii_redacted_count'))->toBeGreaterThanOrEqual(5)
        ->and(aioLastTelemetry()->pii_redacted_count)->toBeGreaterThanOrEqual(5);
});

test('with the guardrail off the prompt goes as written, and a local model always receives it as written', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload(['enable_pii_scrubbing_before_cloud_call' => false]));
    aioConfigure($this, 'AnomalyClassification', aioLocalPayload());
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer()), AIO_OLLAMA => Http::response(aioOllamaAnswer())]);

    aioDispatch($this, ['prompt' => 'Mail mario.rossi@example.ch'])->assertOk();
    aioDispatch($this, ['task_capability' => 'AnomalyClassification', 'prompt' => 'Mail anna.bianchi@example.ch'])->assertOk();

    Http::assertSent(fn (Request $request): bool => str_contains($request->url(), 'generativelanguage') && str_contains((string) json_encode($request->data()), 'mario.rossi@example.ch'));
    Http::assertSent(fn (Request $request): bool => str_contains($request->url(), 'gpu01') && str_contains((string) json_encode($request->data()), 'anna.bianchi@example.ch'));
    expect(AiInvocationTelemetry::query()->sum('pii_redacted_count'))->toBe(0);
});

test('a rate limit on the primary fails over to the fallback', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response(['error' => 'quota'], 429), AIO_OLLAMA => Http::response(aioOllamaAnswer('Risposta dal fallback'))]);

    $response = aioDispatch($this)->assertOk();

    expect($response->json('data.provider'))->toBe('LocalOllama')->and($response->json('data.content'))->toBe('Risposta dal fallback')
        ->and($response->json('data.status'))->toBe('FallbackSuccess')->and($response->json('data.fallback_used'))->toBeTrue()
        ->and((float) $response->json('data.cost'))->toBe(0.0);
    expect(aioLastTelemetry()->is_fallback)->toBeTrue();
});

test('a timeout and a gateway error fail over too', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());

    // First call: the connection times out; second call: the gateway answers 503. Both move to the local fallback.
    $calls = 0;
    Http::fake([
        AIO_GEMINI => function () use (&$calls) {
            $calls++;

            return $calls === 1 ? throw new ConnectionException('cURL error 28: timed out') : Http::response([], 503);
        },
        AIO_OLLAMA => Http::response(aioOllamaAnswer()),
    ]);

    aioDispatch($this, ['prompt' => 'uno'])->assertOk()->assertJsonPath('data.status', 'FallbackSuccess');
    aioDispatch($this, ['prompt' => 'due'])->assertOk()->assertJsonPath('data.status', 'FallbackSuccess');

    expect($calls)->toBe(2);
});

test('when every provider is down the call fails with 503 and is recorded', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response([], 503), AIO_OLLAMA => Http::response([], 502)]);

    aioDispatch($this)->assertStatus(503)->assertJsonPath('code', 'provider_unavailable');

    $row = aioLastTelemetry();
    expect($row->status)->toBe(InvocationStatus::Failed)->and($row->error_code)->toBe('provider_unavailable')->and($row->input_tokens)->toBe(0);
});

test('a rejected key is final: there is no failover for it', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response(['error' => 'bad key'], 401), AIO_OLLAMA => Http::response(aioOllamaAnswer())]);

    aioDispatch($this)->assertStatus(502)->assertJsonPath('code', 'provider_auth_failed');

    Http::assertNotSent(fn (Request $request): bool => str_contains($request->url(), 'gpu01'));
    expect(aioLastTelemetry()->status)->toBe(InvocationStatus::Failed)->and(aioLastTelemetry()->error_code)->toBe('provider_auth_failed');
});

test('a cloud provider is blocked at run time when the residency mode became strict, and nothing is sent', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    DB::table('tenant_ai_provider_routings')->update(['data_residency_mode' => 'StrictLocalOnPremiseOnly']);
    Http::fake();

    aioDispatch($this)->assertForbidden()->assertJsonPath('code', 'residency_blocked');

    Http::assertNothingSent();
    expect(aioLastTelemetry()->status)->toBe(InvocationStatus::BlockedResidency);
});

test('a fallback the residency mode does not allow is dropped, not called', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload(['fallback_provider' => 'OpenAi', 'fallback_model_identifier' => 'gpt-4o', 'fallback_api_key' => 'sk-test-0001']));
    DB::table('tenant_ai_provider_routings')->update(['data_residency_mode' => 'StrictLocalOnPremiseOnly']);
    Http::fake([AIO_OLLAMA => Http::response([], 503), 'api.openai.com/*' => Http::response(['choices' => [['message' => ['content' => 'cloud']]]])]);

    aioDispatch($this)->assertStatus(503);

    Http::assertNotSent(fn (Request $request): bool => str_contains($request->url(), 'openai'));
});

test('a spent budget degrades the call to the local model and tags it', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 1, 'budget_currency' => 'CHF', 'degrade_to_local_on_budget_exceeded' => true])->assertOk();
    aioTelemetry($this, ['estimated_cost' => '1.500000']);
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer()), AIO_OLLAMA => Http::response(aioOllamaAnswer('Risposta locale gratuita'))]);

    $response = aioDispatch($this)->assertOk();

    expect($response->json('data.provider'))->toBe('LocalOllama')->and($response->json('data.status'))->toBe('DegradedLocal')->and($response->json('data.content'))->toBe('Risposta locale gratuita');
    Http::assertNotSent(fn (Request $request): bool => str_contains($request->url(), 'generativelanguage'));
    expect(aioLastTelemetry()->status)->toBe(InvocationStatus::DegradedLocal);
});

test('a spent budget without degradation stops the call with 402', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 1, 'budget_currency' => 'CHF', 'degrade_to_local_on_budget_exceeded' => false])->assertOk();
    aioTelemetry($this, ['estimated_cost' => '1.000000']);
    Http::fake();

    aioDispatch($this)->assertStatus(402)->assertJsonPath('code', 'budget_exceeded');

    Http::assertNothingSent();
    expect(aioLastTelemetry()->status)->toBe(InvocationStatus::BlockedBudget);
});

test('a spent budget without a local endpoint stops the call even when degradation is on', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload(['fallback_provider' => null]));
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 1, 'budget_currency' => 'CHF'])->assertOk();
    aioTelemetry($this, ['estimated_cost' => '2.000000']);
    Http::fake();

    aioDispatch($this)->assertStatus(402);
});

test('the budget counts the current month only and converts another currency', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 10, 'budget_currency' => 'CHF'])->assertOk();
    // Last month's spend does not count; 5 USD is 4.40 CHF at the indicative rate.
    $old = aioTelemetry($this, ['estimated_cost' => '50.000000']);
    DB::table('ai_invocation_telemetries')->where('id', $old->id)->update(['created_at' => '2027-01-20 10:00:00']);
    aioTelemetry($this, ['estimated_cost' => '5.000000', 'currency' => 'USD']);
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer())]);

    aioDispatch($this)->assertOk()->assertJsonPath('data.provider', 'GoogleGemini');
});

test('a local primary keeps serving when the budget is spent', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload());
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 1, 'budget_currency' => 'CHF', 'degrade_to_local_on_budget_exceeded' => false])->assertOk();
    aioTelemetry($this, ['estimated_cost' => '9.000000']);
    Http::fake([AIO_OLLAMA => Http::response(aioOllamaAnswer())]);

    aioDispatch($this)->assertOk()->assertJsonPath('data.provider', 'LocalOllama')->assertJsonPath('data.status', 'Success');
});

test('a deterministic prompt is answered from the cache the second time, at no cost', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer('Una sola chiamata'))]);

    $first = aioDispatch($this, ['prompt' => 'Spiega  il  margine lordo', 'temperature' => 0.1])->assertOk();
    // The cache key is the normalised prompt: spacing and case do not matter.
    $second = aioDispatch($this, ['prompt' => 'spiega il margine lordo', 'temperature' => 0.1])->assertOk();

    expect($first->json('data.cache_hit'))->toBeFalse()->and($second->json('data.cache_hit'))->toBeTrue()
        ->and($second->json('data.content'))->toBe('Una sola chiamata')->and($second->json('data.input_tokens'))->toBe(0)->and((float) $second->json('data.cost'))->toBe(0.0);
    Http::assertSentCount(1);
    expect(AiInvocationTelemetry::query()->where('is_cache_hit', true)->count())->toBe(1);
});

test('a creative prompt is never cached, and the cache is per company and can be flushed', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer())]);

    aioDispatch($this, ['temperature' => 0.9]);
    aioDispatch($this, ['temperature' => 0.9]);
    Http::assertSentCount(2);

    aioDispatch($this, ['temperature' => 0.0]);
    aioDispatch($this, ['temperature' => 0.0])->assertJsonPath('data.cache_hit', true);
    Http::assertSentCount(3);

    app(AiSemanticCache::class)->flushTenant($this->tenant->id);
    aioDispatch($this, ['temperature' => 0.0])->assertJsonPath('data.cache_hit', false);
    Http::assertSentCount(4);
});

test('the cache holds the answer with its placeholders and no personal value', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer('Scrivere a [EMAIL_01].'))]);

    $first = aioDispatch($this, ['prompt' => 'Contatta mario.rossi@example.ch', 'temperature' => 0.0])->assertOk();
    // The same sentence about another person shares the cached answer, restored with that person's own value.
    $second = aioDispatch($this, ['prompt' => 'Contatta anna.bianchi@example.ch', 'temperature' => 0.0])->assertOk();

    expect($first->json('data.content'))->toBe('Scrivere a mario.rossi@example.ch.')->and($second->json('data.cache_hit'))->toBeTrue()
        ->and($second->json('data.content'))->toBe('Scrivere a anna.bianchi@example.ch.');
    Http::assertSentCount(1);
});

test('the vision capability reads the images and refuses a call without one', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'DocumentVisionOcr', aioCloudPayload(['model_identifier' => 'gemini-2.5-flash']));
    Http::fake([AIO_GEMINI => Http::response(aioGeminiAnswer('{"total": "122.50"}'))]);

    aioDispatch($this, ['task_capability' => 'DocumentVisionOcr', 'prompt' => 'Estrai i dati', 'images' => [['mime_type' => 'image/png', 'base64' => 'QUJD']]])
        ->assertOk()->assertJsonPath('data.content', '{"total": "122.50"}');
    Http::assertSent(fn (Request $request): bool => ($request->data()['contents'][0]['parts'][1]['inlineData']['data'] ?? null) === 'QUJD');

    aioDispatch($this, ['task_capability' => 'DocumentVisionOcr', 'prompt' => 'Estrai i dati'])->assertStatus(422)->assertJsonPath('code', 'vision_input_required');
});

test('a capability without an active policy is refused', function (): void {
    aioSetUp($this);

    aioDispatch($this)->assertNotFound()->assertJsonPath('code', 'routing_policy_missing');

    aioConfigure($this, 'ChatCopilot', aioLocalPayload(['is_active' => false]));
    aioDispatch($this)->assertNotFound()->assertJsonPath('code', 'routing_policy_missing');
});

test('the dispatch request is validated', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload());

    aioDispatch($this, ['task_capability' => 'Nope'])->assertStatus(422)->assertJsonValidationErrors(['task_capability']);
    aioDispatch($this, ['prompt' => ''])->assertStatus(422)->assertJsonPath('code', 'prompt_required');
    aioDispatch($this, ['temperature' => 9])->assertStatus(422)->assertJsonValidationErrors(['temperature']);
});

test('the orchestrator contract serves the other modules without an HTTP request', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'AnomalyClassification', aioLocalPayload());
    Http::fake([AIO_OLLAMA => Http::response(aioOllamaAnswer('anomalia'))]);

    $result = app(IUnifiedAiOrchestrator::class)->generateText($this->tenant->id, null, TaskCapability::AnomalyClassification, new AiPrompt('Classifica questa riga'));

    expect($result->content)->toBe('anomalia')->and($result->provider->value)->toBe('LocalOllama')->and($result->status)->toBe(InvocationStatus::Success)->and($result->latencyMs)->toBeGreaterThanOrEqual(0);

    $chunks = iterator_to_array(app(IUnifiedAiOrchestrator::class)->streamChat($this->tenant->id, null, TaskCapability::AnomalyClassification, new AiPrompt('Un altro prompt')), false);
    expect(implode('', $chunks))->toBe('anomalia');
});

test('the contract applies the same rules to a caller that has no request', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioCloudPayload());
    DB::table('tenant_ai_provider_routings')->update(['data_residency_mode' => 'StrictLocalOnPremiseOnly']);
    Http::fake();

    expect(fn () => app(IUnifiedAiOrchestrator::class)->generateText($this->tenant->id, null, TaskCapability::ChatCopilot, new AiPrompt('ciao')))->toThrow(DataResidencyViolationException::class);

    DB::table('tenant_ai_provider_routings')->update(['data_residency_mode' => 'CloudAllowed', 'monthly_token_budget_cap_amount' => '1.00', 'degrade_to_local_on_budget_exceeded' => false, 'fallback_provider' => null]);
    aioTelemetry($this, ['estimated_cost' => '3.000000']);

    expect(fn () => app(IUnifiedAiOrchestrator::class)->generateText($this->tenant->id, null, TaskCapability::ChatCopilot, new AiPrompt('ciao')))->toThrow(TenantAiBudgetExceededException::class);
    Http::assertNothingSent();
});

test('every call of one company is booked to that company only', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload());
    Http::fake([AIO_OLLAMA => Http::response(aioOllamaAnswer())]);
    aioDispatch($this)->assertOk();

    expect(AiInvocationTelemetry::query()->count())->toBe(1);
    expect(AiInvocationTelemetry::withoutGlobalScopes()->where('tenant_id', $this->otherTenant->id)->count())->toBe(0);
});
