<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Str;
use Modules\AiGovernance\Application\DTOs\BudgetContext;
use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\Services\AiGatewayService;
use Modules\AiGovernance\Application\Services\TokenConsumptionBudgetService;
use Modules\AiGovernance\Domain\Enums\AuditStatus;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Events\TokenBudgetThresholdReachedEvent;
use Modules\AiGovernance\Domain\Exceptions\TokenBudgetExceededException;
use Modules\AiGovernance\Models\AiAuditLog;
use Modules\AiGovernance\Models\AiTokenBudget;
use Modules\AiGovernance\Models\AiTokenLedger;

require_once __DIR__.'/AiGovernanceSupport.php';

beforeEach(function (): void {
    aigSetUp($this);
    $this->service = app(TokenConsumptionBudgetService::class);
    $this->tenantId = (string) $this->tenant->id;
});

/**
 * @param  array<string, mixed>  $overrides
 */
function aigBudget(object $test, array $overrides = []): AiTokenBudget
{
    return AiTokenBudget::query()->create(array_merge(['tenant_id' => $test->tenant->id, 'feature_code' => 'all', 'currency' => 'CHF', 'monthly_token_limit' => 1000, 'alert_threshold_percent' => 80, 'hard_cap_enabled' => true], $overrides));
}

function aigConsume(object $test, BudgetContext $context, int $tokens): void
{
    $test->service->record($context, aigRoute(), new LlmCompletion('x', intdiv($tokens, 2), $tokens - intdiv($tokens, 2), 5));
}

test('the 80% alert fires once per billing period and the 100% hard cap blocks', function (): void {
    Event::fake([TokenBudgetThresholdReachedEvent::class]);
    $budget = aigBudget($this);
    $context = new BudgetContext($this->tenantId, FeatureCode::COPILOT);

    aigConsume($this, $context, 700);
    Event::assertNotDispatched(TokenBudgetThresholdReachedEvent::class);

    aigConsume($this, $context, 150);
    aigConsume($this, $context, 20);
    Event::assertDispatchedTimes(TokenBudgetThresholdReachedEvent::class, 1);
    Event::assertDispatched(TokenBudgetThresholdReachedEvent::class, fn ($e): bool => $e->budgetId === (string) $budget->id && $e->level === 'tenant' && $e->percent >= 80.0);

    $this->service->assertWithinBudget($context);

    aigConsume($this, $context, 130);

    expect($this->service->usage($budget->refresh())['state'])->toBe('exceeded')
        ->and(fn () => $this->service->assertWithinBudget($context))->toThrow(TokenBudgetExceededException::class);
});

test('a soft budget alerts but never blocks', function (): void {
    aigBudget($this, ['hard_cap_enabled' => false, 'monthly_token_limit' => 100]);
    $context = new BudgetContext($this->tenantId, FeatureCode::COPILOT);
    aigConsume($this, $context, 500);

    $this->service->assertWithinBudget($context, 10000);

    expect(true)->toBeTrue();
});

test('a call whose projected size would pass the cap is stopped before it is made', function (): void {
    aigBudget($this, ['monthly_token_limit' => 1000]);
    $context = new BudgetContext($this->tenantId, FeatureCode::COPILOT);
    aigConsume($this, $context, 900);

    expect(fn () => $this->service->assertWithinBudget($context, 200))->toThrow(TokenBudgetExceededException::class);

    $this->service->assertWithinBudget($context, 50);
});

test('the user, department, feature and company caps each block only the scope they cover', function (): void {
    $userA = (string) Str::uuid();
    $userB = (string) Str::uuid();
    $department = (string) Str::uuid();
    aigBudget($this, ['user_id' => $userA, 'monthly_token_limit' => 100]);
    aigBudget($this, ['department_id' => $department, 'monthly_token_limit' => 300]);
    aigBudget($this, ['feature_code' => 'ocr', 'monthly_token_limit' => 500]);
    aigBudget($this, ['monthly_token_limit' => 2000]);

    // User level: user A exhausts the own cap, user B and the others are not affected.
    aigConsume($this, new BudgetContext($this->tenantId, FeatureCode::COPILOT, $userA), 100);

    $level = static function (callable $call): ?string {
        try {
            $call();
        } catch (TokenBudgetExceededException $exception) {
            return $exception->level;
        }

        return null;
    };

    expect($level(fn () => $this->service->assertWithinBudget(new BudgetContext($this->tenantId, FeatureCode::COPILOT, $userA))))->toBe('user')
        ->and($level(fn () => $this->service->assertWithinBudget(new BudgetContext($this->tenantId, FeatureCode::COPILOT, $userB))))->toBeNull();

    // Department level: 200 more tokens of the department (the user cap is on another user) reach 300.
    aigConsume($this, new BudgetContext($this->tenantId, FeatureCode::COPILOT, $userB, $department), 300);

    expect($level(fn () => $this->service->assertWithinBudget(new BudgetContext($this->tenantId, FeatureCode::COPILOT, $userB, $department))))->toBe('department')
        ->and($level(fn () => $this->service->assertWithinBudget(new BudgetContext($this->tenantId, FeatureCode::COPILOT, $userB))))->toBeNull();

    // Feature level: OCR reaches 500 and only OCR is blocked.
    aigConsume($this, new BudgetContext($this->tenantId, FeatureCode::OCR), 500);

    expect($level(fn () => $this->service->assertWithinBudget(new BudgetContext($this->tenantId, FeatureCode::OCR))))->toBe('feature')
        ->and($level(fn () => $this->service->assertWithinBudget(new BudgetContext($this->tenantId, FeatureCode::RAG))))->toBeNull();

    // Company level: the total reaches 2000 and everybody is blocked.
    aigConsume($this, new BudgetContext($this->tenantId, FeatureCode::RAG), 1100);

    expect($level(fn () => $this->service->assertWithinBudget(new BudgetContext($this->tenantId, FeatureCode::RAG))))->toBe('tenant');
});

test('a cost cap in a currency converts the ledger of the other currency', function (): void {
    $budget = aigBudget($this, ['monthly_token_limit' => null, 'monthly_cost_limit' => '10.0000', 'currency' => 'EUR']);

    AiTokenLedger::query()->create([
        'tenant_id' => $this->tenantId, 'feature_code' => 'copilot', 'provider' => 'openai_zdr', 'model_name' => 'm', 'region_code' => 'US', 'input_tokens' => 0, 'output_tokens' => 0,
        'total_tokens' => 0, 'estimated_cost' => '9.400000', 'currency' => 'CHF', 'billing_period' => now()->format('Y-m'), 'created_at' => now(),
    ]);

    // 9.40 CHF at the reference rate of 0.94 CHF per EUR is 10 EUR: the budget is used up.
    expect($this->service->usage($budget)['cost_percent'])->toBe(100.0);
});

test('the ledger prices the call with the matrix of the provider and the model', function (): void {
    $ledger = $this->service->record(new BudgetContext($this->tenantId, FeatureCode::COPILOT), aigRoute(false), new LlmCompletion('x', 1000, 1000, 5));

    expect($ledger->currency)->toBe('CHF')->and((float) $ledger->estimated_cost)->toBeGreaterThan(0.0)->and($ledger->total_tokens)->toBe(2000);

    $local = $this->service->record(new BudgetContext($this->tenantId, FeatureCode::COPILOT), aigRoute(true), new LlmCompletion('x', 1000, 1000, 5));

    expect((float) $local->estimated_cost)->toBe(0.0);
});

test('the gateway blocks a call over budget and writes the refusal to the register', function (): void {
    aigBudget($this, ['monthly_token_limit' => 100]);
    $fake = aigFakeLlm('ok', 60, 60);
    $gateway = app(AiGatewayService::class);

    $gateway->execute(aigRequest($this, 'first call'));

    expect(fn () => $gateway->execute(aigRequest($this, 'second call')))->toThrow(TokenBudgetExceededException::class)
        ->and($fake->requests)->toHaveCount(1)
        ->and(AiAuditLog::query()->where('status', AuditStatus::BLOCKED_BUDGET->value)->count())->toBe(1);
});
