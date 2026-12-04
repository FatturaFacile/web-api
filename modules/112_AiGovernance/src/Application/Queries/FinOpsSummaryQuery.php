<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Queries;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\AiGovernance\Application\Services\BudgetService;
use Modules\AiGovernance\Application\Services\PricingMatrix;
use Modules\AiGovernance\Domain\Enums\HitlStatus;
use Modules\AiGovernance\Models\AiAuditLog;
use Modules\AiGovernance\Models\AiTokenLedger;

/**
 * Real-time consumption of a billing period for the FinOps dashboard: tokens and estimated cost by feature, department, user and model, the personal
 * data redacted, the share of sovereign traffic, the reviews waiting and every budget with its state.
 */
final class FinOpsSummaryQuery
{
    public function __construct(private readonly PricingMatrix $pricing, private readonly BudgetService $budgets) {}

    /**
     * @return array<string, mixed>
     */
    public function run(string $tenantId, ?string $period = null): array
    {
        $period = $period !== null && preg_match('/^\d{4}-(0[1-9]|1[0-2])$/', $period) === 1 ? $period : now()->format('Y-m');
        $currency = $this->currency($tenantId);
        $start = CarbonImmutable::createFromFormat('Y-m-d', $period.'-01')?->startOfDay() ?? CarbonImmutable::now()->startOfMonth();

        $totals = $this->aggregate($tenantId, $period, $currency, null);
        $audit = AiAuditLog::query()->where('tenant_id', $tenantId)->whereBetween('created_at', [$start, $start->endOfMonth()]);
        $routed = (clone $audit)->whereNotNull('provider_used');
        $routedCount = (clone $routed)->count();
        $sovereignCount = (clone $routed)->where('is_sovereign_route', true)->count();

        return [
            'billing_period' => $period,
            'currency' => $currency,
            'totals' => [
                'tokens' => $totals['tokens'],
                'input_tokens' => $totals['input_tokens'],
                'output_tokens' => $totals['output_tokens'],
                'cost' => $totals['cost'],
                'requests' => $totals['requests'],
            ],
            'pii_entities_redacted' => (int) (clone $audit)->sum('pii_entities_detected_count'),
            'traffic' => [
                'routed_requests' => $routedCount,
                'sovereign_requests' => $sovereignCount,
                'cloud_requests' => $routedCount - $sovereignCount,
                'sovereign_percent' => $routedCount === 0 ? 100.0 : round($sovereignCount / $routedCount * 100, 2),
                'cloud_percent' => $routedCount === 0 ? 0.0 : round(($routedCount - $sovereignCount) / $routedCount * 100, 2),
            ],
            'blocked_requests' => (clone $audit)->whereIn('status', ['blocked_budget', 'blocked_opt_out', 'blocked_sovereignty_policy'])->count(),
            'pending_hitl' => AiAuditLog::query()->where('tenant_id', $tenantId)->where('hitl_status', HitlStatus::PENDING->value)->count(),
            'by_feature' => $this->breakdown($tenantId, $period, $currency, 'feature_code'),
            'by_department' => $this->breakdown($tenantId, $period, $currency, 'department_id'),
            'by_user' => $this->withUserNames($this->breakdown($tenantId, $period, $currency, 'user_id')),
            'by_model' => $this->breakdown($tenantId, $period, $currency, 'model_name'),
            'budgets' => array_map(static fn (array $row): array => ['id' => (string) $row['budget']->getKey(), 'level' => $row['budget']->level(), 'user_id' => $row['budget']->user_id, 'department_id' => $row['budget']->department_id, 'feature_code' => $row['budget']->feature_code, 'currency' => $row['budget']->currency, 'monthly_token_limit' => $row['budget']->monthly_token_limit, 'monthly_cost_limit' => $row['budget']->monthly_cost_limit, 'alert_threshold_percent' => $row['budget']->alert_threshold_percent, 'hard_cap_enabled' => $row['budget']->hard_cap_enabled, 'usage' => $row['usage']], $this->budgets->list($tenantId, $period)),
        ];
    }

    /**
     * @return array{tokens: int, input_tokens: int, output_tokens: int, cost: float, requests: int}
     */
    private function aggregate(string $tenantId, string $period, string $currency, ?string $column): array
    {
        $rows = AiTokenLedger::query()
            ->where('tenant_id', $tenantId)
            ->where('billing_period', $period)
            ->groupBy('currency')
            ->selectRaw('currency, SUM(input_tokens) as input_tokens, SUM(output_tokens) as output_tokens, SUM(estimated_cost) as cost, COUNT(*) as requests')
            ->get();

        $total = ['tokens' => 0, 'input_tokens' => 0, 'output_tokens' => 0, 'cost' => 0.0, 'requests' => 0];

        foreach ($rows as $row) {
            $total['input_tokens'] += (int) $row->getAttribute('input_tokens');
            $total['output_tokens'] += (int) $row->getAttribute('output_tokens');
            $total['requests'] += (int) $row->getAttribute('requests');
            $total['cost'] += $this->pricing->convert((float) $row->getAttribute('cost'), (string) $row->getAttribute('currency'), $currency);
        }

        $total['tokens'] = $total['input_tokens'] + $total['output_tokens'];
        $total['cost'] = round($total['cost'], 4);

        return $total;
    }

    /**
     * @return list<array{key: string|null, tokens: int, cost: float, requests: int}>
     */
    private function breakdown(string $tenantId, string $period, string $currency, string $column): array
    {
        $rows = AiTokenLedger::query()
            ->where('tenant_id', $tenantId)
            ->where('billing_period', $period)
            ->groupBy($column, 'currency')
            ->selectRaw($column.' as bucket, currency, SUM(total_tokens) as tokens, SUM(estimated_cost) as cost, COUNT(*) as requests')
            ->get();

        $buckets = [];

        foreach ($rows as $row) {
            $key = $row->getAttribute('bucket') === null ? '' : (string) $row->getAttribute('bucket');
            $buckets[$key] ??= ['key' => $key === '' ? null : $key, 'tokens' => 0, 'cost' => 0.0, 'requests' => 0];
            $buckets[$key]['tokens'] += (int) $row->getAttribute('tokens');
            $buckets[$key]['requests'] += (int) $row->getAttribute('requests');
            $buckets[$key]['cost'] += $this->pricing->convert((float) $row->getAttribute('cost'), (string) $row->getAttribute('currency'), $currency);
        }

        $list = array_map(static fn (array $bucket): array => ['cost' => round($bucket['cost'], 4)] + $bucket, array_values($buckets));
        usort($list, static fn (array $a, array $b): int => $b['tokens'] <=> $a['tokens']);

        return $list;
    }

    /**
     * @param  list<array{key: string|null, tokens: int, cost: float, requests: int}>  $rows
     * @return list<array<string, mixed>>
     */
    private function withUserNames(array $rows): array
    {
        $ids = array_values(array_filter(array_column($rows, 'key')));
        $names = $ids === [] ? [] : DB::table('users')->whereIn('id', $ids)->pluck('name', 'id')->all();

        return array_map(static fn (array $row): array => $row + ['user_name' => $row['key'] !== null ? ($names[$row['key']] ?? null) : null], $rows);
    }

    private function currency(string $tenantId): string
    {
        $currency = strtoupper((string) Tenant::query()->whereKey($tenantId)->value('default_currency'));

        return in_array($currency, ['CHF', 'EUR'], true) ? $currency : 'CHF';
    }
}
