<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use App\Models\Tenant;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AiGovernance\Application\DTOs\BudgetContext;
use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Domain\Events\TokenBudgetThresholdReachedEvent;
use Modules\AiGovernance\Domain\Exceptions\TokenBudgetExceededException;
use Modules\AiGovernance\Models\AiTokenBudget;
use Modules\AiGovernance\Models\AiTokenLedger;

/**
 * FinOps control of the model consumption. Before a call every budget that applies (the user, the department, the feature and the company) is
 * evaluated in that order: a hard capped budget that is used up blocks the call. After the call the ledger row is appended with the price list
 * applied, and a budget that crosses its alert threshold emits TokenBudgetThresholdReachedEvent once per billing period.
 */
final class TokenConsumptionBudgetService
{
    use RunsInTenant;

    private const array LEVEL_ORDER = ['user' => 0, 'department' => 1, 'feature' => 2, 'tenant' => 3];

    public function __construct(private readonly PricingMatrix $pricing) {}

    /**
     * @throws TokenBudgetExceededException
     */
    public function assertWithinBudget(BudgetContext $context, int $projectedTokens = 0, ?string $period = null): void
    {
        $period ??= now()->format('Y-m');

        foreach ($this->applicableBudgets($context) as $budget) {
            if (! $budget->hard_cap_enabled) {
                continue;
            }

            $usage = $this->usage($budget, $period);
            $projectedOver = $budget->monthly_token_limit !== null && $budget->monthly_token_limit < $usage['tokens'] + $projectedTokens;

            if ($usage['percent'] >= 100.0 || $projectedOver) {
                throw new TokenBudgetExceededException((string) $budget->getKey(), $budget->level());
            }
        }
    }

    /**
     * Appends the ledger row of a call and raises the threshold alerts.
     */
    public function record(BudgetContext $context, ResolvedRoute $route, LlmCompletion $completion, ?string $auditLogId = null): AiTokenLedger
    {
        return $this->inTenant($context->tenantId, function () use ($context, $route, $completion, $auditLogId): AiTokenLedger {
            $currency = $this->ledgerCurrency($context->tenantId);
            $unit = $this->pricing->unitCosts($route->provider, $route->model, $currency);
            $period = now()->format('Y-m');
            $alerts = [];

            $ledger = DB::transaction(function () use ($context, $route, $completion, $auditLogId, $currency, $unit, $period, &$alerts): AiTokenLedger {
                $ledger = AiTokenLedger::query()->create([
                    'tenant_id' => $context->tenantId,
                    'user_id' => $context->userId,
                    'department_id' => $context->departmentId,
                    'audit_log_id' => $auditLogId,
                    'feature_code' => $context->feature->value,
                    'provider' => $route->provider->value,
                    'model_name' => $route->model,
                    'region_code' => $route->region->value,
                    'input_tokens' => $completion->inputTokens,
                    'output_tokens' => $completion->outputTokens,
                    'total_tokens' => $completion->totalTokens(),
                    'unit_input_cost' => $unit['input'],
                    'unit_output_cost' => $unit['output'],
                    'estimated_cost' => $this->pricing->cost($completion->inputTokens, $completion->outputTokens, $unit),
                    'currency' => $currency,
                    'billing_period' => $period,
                    'created_at' => now(),
                ]);

                $alerts = $this->thresholdAlerts($context, $period);

                return $ledger;
            });

            foreach ($alerts as $alert) {
                event($alert);
            }

            return $ledger;
        });
    }

    /**
     * Budgets that apply to the call: a budget with a user, a department or a feature matches only calls of that scope.
     *
     * @return Collection<int, AiTokenBudget>
     */
    public function applicableBudgets(BudgetContext $context): Collection
    {
        return AiTokenBudget::query()
            ->where('tenant_id', $context->tenantId)
            ->where(static fn (Builder $q) => $q->whereNull('user_id')->when($context->userId !== null, static fn (Builder $w) => $w->orWhere('user_id', $context->userId)))
            ->where(static fn (Builder $q) => $q->whereNull('department_id')->when($context->departmentId !== null, static fn (Builder $w) => $w->orWhere('department_id', $context->departmentId)))
            ->whereIn('feature_code', ['all', $context->feature->value])
            ->get()
            ->sortBy(fn (AiTokenBudget $budget): int => self::LEVEL_ORDER[$budget->level()])
            ->values();
    }

    /**
     * Consumption of a budget in a billing period and how much of its caps it used.
     *
     * @return array{tokens: int, cost: float, token_percent: float|null, cost_percent: float|null, percent: float, state: string}
     */
    public function usage(AiTokenBudget $budget, ?string $period = null): array
    {
        $period ??= now()->format('Y-m');
        $rows = AiTokenLedger::query()
            ->where('tenant_id', $budget->tenant_id)
            ->where('billing_period', $period)
            ->when($budget->user_id !== null, static fn (Builder $q) => $q->where('user_id', $budget->user_id))
            ->when($budget->department_id !== null, static fn (Builder $q) => $q->where('department_id', $budget->department_id))
            ->when($budget->feature_code !== 'all', static fn (Builder $q) => $q->where('feature_code', $budget->feature_code))
            ->groupBy('currency')
            ->selectRaw('currency, SUM(total_tokens) as tokens, SUM(estimated_cost) as cost')
            ->get();

        $tokens = 0;
        $cost = 0.0;

        foreach ($rows as $row) {
            $tokens += (int) $row->getAttribute('tokens');
            $cost += $this->pricing->convert((float) $row->getAttribute('cost'), (string) $row->getAttribute('currency'), $budget->currency);
        }

        $tokenPercent = $budget->monthly_token_limit === null ? null : ($budget->monthly_token_limit === 0 ? 100.0 : $tokens / $budget->monthly_token_limit * 100);
        $limit = $budget->monthly_cost_limit === null ? null : (float) $budget->monthly_cost_limit;
        $costPercent = $limit === null ? null : ($limit <= 0.0 ? 100.0 : $cost / $limit * 100);
        $percent = max($tokenPercent ?? 0.0, $costPercent ?? 0.0);

        return [
            'tokens' => $tokens,
            'cost' => round($cost, 4),
            'token_percent' => $tokenPercent === null ? null : round($tokenPercent, 2),
            'cost_percent' => $costPercent === null ? null : round($costPercent, 2),
            'percent' => round($percent, 2),
            'state' => $percent >= 100.0 ? 'exceeded' : ($percent >= $budget->alert_threshold_percent ? 'warning' : 'ok'),
        ];
    }

    /**
     * @return list<TokenBudgetThresholdReachedEvent>
     */
    private function thresholdAlerts(BudgetContext $context, string $period): array
    {
        $alerts = [];

        foreach ($this->applicableBudgets($context) as $budget) {
            $usage = $this->usage($budget, $period);

            if ($usage['percent'] < $budget->alert_threshold_percent) {
                continue;
            }

            // One alert per budget and billing period.
            if ($budget->last_alert_sent_at !== null && $budget->last_alert_sent_at->format('Y-m') === $period) {
                continue;
            }

            $budget->forceFill(['last_alert_sent_at' => now()])->save();
            $measure = ($usage['cost_percent'] ?? -1.0) > ($usage['token_percent'] ?? -1.0) ? 'cost' : 'tokens';
            $alerts[] = new TokenBudgetThresholdReachedEvent($context->tenantId, (string) $budget->getKey(), $budget->level(), $usage['percent'], $measure, $period);
        }

        return $alerts;
    }

    private function ledgerCurrency(string $tenantId): string
    {
        $currency = strtoupper((string) Tenant::query()->whereKey($tenantId)->value('default_currency'));

        return in_array($currency, ['CHF', 'EUR'], true) ? $currency : 'CHF';
    }
}
