<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/AiOrchestratorSupport.php';

uses(RefreshDatabase::class);

/**
 * Telemetry and access rules of the AI orchestrator (Mod 119).
 */
function telemetrySeedMonth(object $test): void
{
    $test->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 10, 'budget_currency' => 'CHF'])->assertOk();

    aioTelemetry($test, ['input_tokens' => 1000, 'output_tokens' => 500, 'estimated_cost' => '0.250000', 'latency_ms' => 800, 'pii_redacted_count' => 2]);
    aioTelemetry($test, ['input_tokens' => 0, 'output_tokens' => 0, 'estimated_cost' => '0', 'latency_ms' => 0, 'pii_redacted_count' => 1, 'is_cache_hit' => true]);
    aioTelemetry($test, ['task_capability' => 'DocumentVisionOcr', 'provider_used' => 'LocalOllama', 'model_used' => 'qwen2.5vl:7b', 'input_tokens' => 2000, 'output_tokens' => 100, 'estimated_cost' => '0', 'latency_ms' => 400, 'pii_redacted_count' => 0, 'status' => 'DegradedLocal']);
    aioTelemetry($test, ['input_tokens' => 1000, 'output_tokens' => 500, 'estimated_cost' => '1.000000', 'currency' => 'USD', 'latency_ms' => 800, 'pii_redacted_count' => 2]);
}

test('the consumption report totals tokens, converted cost, latency, redactions and cache hits', function (): void {
    aioSetUp($this);
    telemetrySeedMonth($this);

    $report = $this->getJson(AIO_API.'/telemetry/consumption')->assertOk()->json('data');

    expect($report['totals']['invocations'])->toBe(4)
        ->and($report['totals']['input_tokens'])->toBe(4000)->and($report['totals']['output_tokens'])->toBe(1100)->and($report['totals']['total_tokens'])->toBe(5100)
        // 0.25 CHF + 1 USD at the indicative 0.88 CHF per USD.
        ->and($report['totals']['estimated_cost'])->toBe('1.130000')->and($report['totals']['currency'])->toBe('CHF')
        ->and($report['totals']['average_latency_ms'])->toBe(667)
        ->and($report['totals']['pii_redacted_count'])->toBe(5)->and($report['totals']['cache_hits'])->toBe(1)->and($report['totals']['cache_hit_rate'])->toBe(25.0);
});

test('the report shows the budget utilisation of the month', function (): void {
    aioSetUp($this);
    telemetrySeedMonth($this);

    $budget = $this->getJson(AIO_API.'/telemetry/consumption')->json('data.budget');

    expect($budget['monthly_cap'])->toBe('10.00')->and($budget['currency'])->toBe('CHF')->and($budget['month_spend'])->toBe('1.130000')
        ->and($budget['utilization_percent'])->toBe(11.3)->and($budget['exceeded'])->toBeFalse()->and($budget['degrade_to_local_on_budget_exceeded'])->toBeTrue();

    aioTelemetry($this, ['estimated_cost' => '9.000000']);

    expect($this->getJson(AIO_API.'/telemetry/consumption')->json('data.budget.exceeded'))->toBeTrue();
});

test('the report breaks the use down by capability, provider, model, status and day', function (): void {
    aioSetUp($this);
    telemetrySeedMonth($this);

    $report = $this->getJson(AIO_API.'/telemetry/consumption')->json('data');
    $byKey = static fn (array $rows): array => collect($rows)->mapWithKeys(fn (array $row): array => [$row['key'] => $row['invocations']])->all();

    expect($byKey($report['by_capability']))->toBe(['ChatCopilot' => 3, 'DocumentVisionOcr' => 1])
        ->and($byKey($report['by_provider']))->toBe(['GoogleGemini' => 3, 'LocalOllama' => 1])
        ->and($byKey($report['by_model']))->toBe(['gemini-2.5-pro' => 3, 'qwen2.5vl:7b' => 1])
        ->and($byKey($report['by_status']))->toBe(['Success' => 3, 'DegradedLocal' => 1])
        ->and($report['daily'])->toHaveCount(1)->and($report['daily'][0]['date'])->toBe('2027-02-10')->and($report['daily'][0]['invocations'])->toBe(4)
        ->and($report['by_capability'][0]['estimated_cost'])->toBe('1.130000');
});

test('the period of the report can be chosen', function (): void {
    aioSetUp($this);
    telemetrySeedMonth($this);

    $later = $this->getJson(AIO_API.'/telemetry/consumption?from=2027-02-11&to=2027-02-28')->assertOk()->json('data');

    expect($later['totals']['invocations'])->toBe(0)->and($later['totals']['average_latency_ms'])->toBe(0)->and($later['by_capability'])->toBe([])->and($later['daily'])->toBe([])
        ->and($later['period'])->toBe(['from' => '2027-02-11', 'to' => '2027-02-28']);

    $this->getJson(AIO_API.'/telemetry/consumption?from=2027-02-11&to=2027-02-01')->assertStatus(422)->assertJsonValidationErrors(['to']);
});

test('the report of a company never includes another company', function (): void {
    aioSetUp($this);
    aioTelemetry($this);

    DB::table('ai_invocation_telemetries')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => $this->otherTenant->id, 'task_capability' => 'ChatCopilot', 'provider_used' => 'OpenAi', 'model_used' => 'gpt-4o',
        'is_fallback' => false, 'is_cache_hit' => false, 'input_tokens' => 99999, 'output_tokens' => 99999, 'estimated_cost' => '99.000000', 'currency' => 'CHF',
        'latency_ms' => 1, 'pii_redacted_count' => 0, 'status' => 'Success', 'created_at' => now(),
    ]);

    $totals = $this->getJson(AIO_API.'/telemetry/consumption')->json('data.totals');

    expect($totals['invocations'])->toBe(1)->and($totals['input_tokens'])->toBe(1000);
});

test('an empty month reports zeros and the default budget', function (): void {
    aioSetUp($this);

    $report = $this->getJson(AIO_API.'/telemetry/consumption')->assertOk()->json('data');

    expect($report['totals']['invocations'])->toBe(0)->and($report['budget']['monthly_cap'])->toBeNull()->and($report['budget']['utilization_percent'])->toBeNull()
        ->and($report['budget']['exceeded'])->toBeFalse()->and($report['budget']['currency'])->toBe('CHF');
});

test('without a session the API answers 401', function (): void {
    $this->getJson(AIO_API.'/routing-policies')->assertUnauthorized();
    $this->postJson(AIO_API.'/dispatch', ['task_capability' => 'ChatCopilot', 'prompt' => 'ciao'])->assertUnauthorized();
});

test('a plain member can neither configure, read the policies nor call the models', function (): void {
    aioSetUp($this);
    treasuryActAs($this, aioMember($this, []));

    $this->getJson(AIO_API.'/routing-policies')->assertForbidden();
    $this->getJson(AIO_API.'/telemetry/consumption')->assertForbidden();
    aioPut($this, 'ChatCopilot', aioLocalPayload())->assertForbidden();
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 5, 'budget_currency' => 'CHF'])->assertForbidden();
    $this->putJson(AIO_API.'/residency', ['data_residency_mode' => 'CloudAllowed'])->assertForbidden();
    $this->postJson(AIO_API.'/routing-policies/test-connectivity', ['task_capability' => 'ChatCopilot'])->assertForbidden();
    $this->postJson(AIO_API.'/dispatch', ['task_capability' => 'ChatCopilot', 'prompt' => 'ciao'])->assertForbidden();
    $this->postJson(AIO_API.'/rag/search', ['query' => 'ciao'])->assertForbidden();
});

test('finance reads the policies and the cost report but cannot change anything', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload());
    treasuryActAs($this, aioMember($this, [], 'accountant'));

    $this->getJson(AIO_API.'/routing-policies')->assertOk();
    $this->getJson(AIO_API.'/telemetry/consumption')->assertOk();
    aioPut($this, 'ChatCopilot', aioLocalPayload())->assertForbidden();
    $this->putJson(AIO_API.'/budget-cap', ['monthly_token_budget_cap_amount' => 5, 'budget_currency' => 'CHF'])->assertForbidden();
});

test('the permissions of the module open exactly what they name', function (): void {
    aioSetUp($this);
    aioConfigure($this, 'ChatCopilot', aioLocalPayload());

    treasuryActAs($this, aioMember($this, ['ai.orchestrator.view']));
    $this->getJson(AIO_API.'/routing-policies')->assertOk();
    aioPut($this, 'ChatCopilot', aioLocalPayload())->assertForbidden();
    $this->postJson(AIO_API.'/dispatch', ['task_capability' => 'ChatCopilot', 'prompt' => 'ciao'])->assertForbidden();

    treasuryActAs($this, aioMember($this, ['ai.orchestrator.configure']));
    aioPut($this, 'ChatCopilot', aioLocalPayload(['model_identifier' => 'mistral-nemo']))->assertOk();

    // The invoke permission opens the gateway (the policy is there, the provider is not: the call is not stopped by access).
    treasuryActAs($this, aioMember($this, ['ai.orchestrator.invoke']));
    expect($this->postJson(AIO_API.'/dispatch', ['task_capability' => 'AnomalyClassification', 'prompt' => 'ciao'])->status())->toBe(404);
    $this->getJson(AIO_API.'/routing-policies')->assertForbidden();
});

test('a sales role calls the models without being able to configure them', function (): void {
    aioSetUp($this);
    treasuryActAs($this, aioMember($this, [], 'sales'));

    expect($this->postJson(AIO_API.'/dispatch', ['task_capability' => 'ChatCopilot', 'prompt' => 'ciao'])->status())->toBe(404);
    aioPut($this, 'ChatCopilot', aioLocalPayload())->assertForbidden();
});
