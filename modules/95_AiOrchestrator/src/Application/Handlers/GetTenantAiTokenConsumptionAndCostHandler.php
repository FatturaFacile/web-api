<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\AiOrchestrator\Application\Queries\GetTenantAiTokenConsumptionAndCostQuery;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;
use Modules\AiOrchestrator\Domain\Services\CostEstimator;
use Modules\AiOrchestrator\Infrastructure\Services\BudgetGuard;
use Modules\AiOrchestrator\Infrastructure\Services\RoutingPolicyRepository;
use Modules\AiOrchestrator\Infrastructure\Services\TenantRunner;
use Modules\AiOrchestrator\Models\AiInvocationTelemetry;

/**
 * Consumption, cost and privacy telemetry of a company: totals, budget utilisation, the breakdown by capability, provider, model and
 * status, and the daily trend. Everything is aggregated by the database; costs booked in another currency than the budget one are
 * converted. Blocked calls count as invocations with zero tokens.
 */
final readonly class GetTenantAiTokenConsumptionAndCostHandler
{
    public function __construct(
        private TenantRunner $runner,
        private RoutingPolicyRepository $policies,
        private BudgetGuard $budget,
        private CostEstimator $costs,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetTenantAiTokenConsumptionAndCostQuery $query): array
    {
        return $this->runner->run($query->tenantId, function () use ($query): array {
            $from = ($query->from ?? $this->budget->monthStart())->copy()->startOfDay();
            $to = ($query->to ?? now())->copy()->endOfDay();

            $policy = $this->policies->all($query->tenantId)->first();
            $currency = $policy->budget_currency ?? BudgetCurrency::CHF;
            $cap = $policy?->monthly_token_budget_cap_amount;

            $monthSpend = $this->budget->monthSpend($query->tenantId, $currency);
            $totals = $this->totals($query->tenantId, $from, $to, $currency);

            return [
                'period' => ['from' => $from->toDateString(), 'to' => $to->toDateString()],
                'totals' => $totals,
                'budget' => [
                    'monthly_cap' => $cap,
                    'currency' => $currency->value,
                    'month_spend' => number_format($monthSpend, 6, '.', ''),
                    'utilization_percent' => $cap !== null && (float) $cap > 0 ? round($monthSpend / (float) $cap * 100, 2) : null,
                    'exceeded' => $cap !== null && (float) $cap > 0 && $monthSpend >= (float) $cap,
                    'degrade_to_local_on_budget_exceeded' => $policy->degrade_to_local_on_budget_exceeded ?? true,
                    'data_residency_mode' => $policy->data_residency_mode->value ?? 'CloudAllowed',
                ],
                'by_capability' => $this->breakdown($query->tenantId, $from, $to, $currency, 'task_capability'),
                'by_provider' => $this->breakdown($query->tenantId, $from, $to, $currency, 'provider_used'),
                'by_model' => $this->breakdown($query->tenantId, $from, $to, $currency, 'model_used'),
                'by_status' => $this->breakdown($query->tenantId, $from, $to, $currency, 'status'),
                'daily' => $this->daily($query->tenantId, $from, $to, $currency),
            ];
        });
    }

    /**
     * @return array<string, mixed>
     */
    private function totals(string $tenantId, CarbonInterface $from, CarbonInterface $to, BudgetCurrency $currency): array
    {
        $rows = $this->base($tenantId, $from, $to)
            ->groupBy('currency')
            ->select('currency')
            ->selectRaw('COUNT(*) AS invocations')
            ->selectRaw('SUM(input_tokens) AS input_tokens')
            ->selectRaw('SUM(output_tokens) AS output_tokens')
            ->selectRaw('SUM(estimated_cost) AS cost')
            ->selectRaw('SUM(pii_redacted_count) AS pii')
            ->selectRaw('SUM(CASE WHEN is_cache_hit THEN 1 ELSE 0 END) AS cache_hits')
            ->selectRaw('SUM(CASE WHEN latency_ms > 0 THEN latency_ms ELSE 0 END) AS latency_total')
            ->selectRaw('SUM(CASE WHEN latency_ms > 0 THEN 1 ELSE 0 END) AS latency_count')
            ->get();

        $totals = ['invocations' => 0, 'input_tokens' => 0, 'output_tokens' => 0, 'cost' => 0.0, 'pii' => 0, 'cache_hits' => 0, 'latency_total' => 0, 'latency_count' => 0];

        foreach ($rows as $row) {
            $totals['invocations'] += (int) $row->getAttribute('invocations');
            $totals['input_tokens'] += (int) $row->getAttribute('input_tokens');
            $totals['output_tokens'] += (int) $row->getAttribute('output_tokens');
            $totals['cost'] += $this->costs->convert((float) $row->getAttribute('cost'), (string) $row->getAttribute('currency'), $currency->value);
            $totals['pii'] += (int) $row->getAttribute('pii');
            $totals['cache_hits'] += (int) $row->getAttribute('cache_hits');
            $totals['latency_total'] += (int) $row->getAttribute('latency_total');
            $totals['latency_count'] += (int) $row->getAttribute('latency_count');
        }

        return [
            'invocations' => $totals['invocations'],
            'input_tokens' => $totals['input_tokens'],
            'output_tokens' => $totals['output_tokens'],
            'total_tokens' => $totals['input_tokens'] + $totals['output_tokens'],
            'estimated_cost' => number_format($totals['cost'], 6, '.', ''),
            'currency' => $currency->value,
            'average_latency_ms' => $totals['latency_count'] > 0 ? (int) round($totals['latency_total'] / $totals['latency_count']) : 0,
            'pii_redacted_count' => $totals['pii'],
            'cache_hits' => $totals['cache_hits'],
            'cache_hit_rate' => $totals['invocations'] > 0 ? round($totals['cache_hits'] / $totals['invocations'] * 100, 2) : 0.0,
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function breakdown(string $tenantId, CarbonInterface $from, CarbonInterface $to, BudgetCurrency $currency, string $column): array
    {
        $rows = $this->base($tenantId, $from, $to)
            ->groupBy($column, 'currency')
            ->select($column, 'currency')
            ->selectRaw('COUNT(*) AS invocations')
            ->selectRaw('SUM(input_tokens) AS input_tokens')
            ->selectRaw('SUM(output_tokens) AS output_tokens')
            ->selectRaw('SUM(estimated_cost) AS cost')
            ->selectRaw('SUM(pii_redacted_count) AS pii')
            ->get();

        return $this->fold($rows, $column, $currency);
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function daily(string $tenantId, CarbonInterface $from, CarbonInterface $to, BudgetCurrency $currency): array
    {
        $rows = $this->base($tenantId, $from, $to)
            ->groupBy(DB::raw('DATE(created_at)'), 'currency')
            ->select('currency')
            ->selectRaw('DATE(created_at) AS day')
            ->selectRaw('COUNT(*) AS invocations')
            ->selectRaw('SUM(input_tokens) AS input_tokens')
            ->selectRaw('SUM(output_tokens) AS output_tokens')
            ->selectRaw('SUM(estimated_cost) AS cost')
            ->selectRaw('SUM(pii_redacted_count) AS pii')
            ->get();

        $folded = $this->fold($rows, 'day', $currency);
        usort($folded, static fn (array $a, array $b): int => strcmp((string) $a['key'], (string) $b['key']));

        return array_map(static fn (array $row): array => ['date' => $row['key']] + $row, $folded);
    }

    /**
     * Sums the rows of one key booked in different currencies into one entry in the budget currency.
     *
     * @param  iterable<AiInvocationTelemetry>  $rows
     * @return list<array<string, mixed>>
     */
    private function fold(iterable $rows, string $column, BudgetCurrency $currency): array
    {
        $groups = [];

        foreach ($rows as $row) {
            $key = (string) ($row->getAttribute($column) instanceof \BackedEnum ? $row->getAttribute($column)->value : $row->getAttribute($column));
            $group = $groups[$key] ?? ['key' => $key, 'invocations' => 0, 'input_tokens' => 0, 'output_tokens' => 0, 'estimated_cost' => 0.0, 'pii_redacted_count' => 0];
            $group['invocations'] += (int) $row->getAttribute('invocations');
            $group['input_tokens'] += (int) $row->getAttribute('input_tokens');
            $group['output_tokens'] += (int) $row->getAttribute('output_tokens');
            $group['estimated_cost'] += $this->costs->convert((float) $row->getAttribute('cost'), (string) $row->getAttribute('currency'), $currency->value);
            $group['pii_redacted_count'] += (int) $row->getAttribute('pii');
            $groups[$key] = $group;
        }

        $result = [];

        foreach ($groups as $group) {
            $group['estimated_cost'] = number_format((float) $group['estimated_cost'], 6, '.', '');
            $group['currency'] = $currency->value;
            $result[] = $group;
        }

        usort($result, static fn (array $a, array $b): int => $b['invocations'] <=> $a['invocations']);

        return $result;
    }

    /**
     * @return Builder<AiInvocationTelemetry>
     */
    private function base(string $tenantId, CarbonInterface $from, CarbonInterface $to): Builder
    {
        return AiInvocationTelemetry::query()
            ->where('tenant_id', $tenantId)
            ->where('created_at', '>=', $from)
            ->where('created_at', '<=', $to);
    }
}
