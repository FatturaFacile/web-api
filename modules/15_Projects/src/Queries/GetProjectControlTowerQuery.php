<?php

declare(strict_types=1);

namespace Modules\Projects\Queries;

use Modules\Projects\Models\EarnedValueAndWipValuation;
use Modules\Projects\Models\ProjectBaselineBudgetAndRevision;
use Modules\Projects\Models\ProjectBaselineWbsCostLine;
use Modules\Projects\Models\ProjectPoBudgetDerogation;
use Modules\Projects\Models\RealtimeProjectCostCommitment;

final class GetProjectControlTowerQuery
{
    /**
     * @return array<string, mixed>
     */
    public function execute(string $tenantId, string $projectId): array
    {
        /** @var ProjectBaselineBudgetAndRevision|null $budget */
        $budget = ProjectBaselineBudgetAndRevision::query()
            ->where('tenant_id', $tenantId)
            ->where('project_id', $projectId)
            ->orderByDesc('version_number')
            ->first();

        $lines = $budget !== null
            ? ProjectBaselineWbsCostLine::query()
                ->where('tenant_id', $tenantId)
                ->where('baseline_budget_id', $budget->id)
                ->get()
            : collect();

        $commitments = RealtimeProjectCostCommitment::query()
            ->where('tenant_id', $tenantId)
            ->where('project_id', $projectId)
            ->get()
            ->keyBy(fn (RealtimeProjectCostCommitment $c): string => $c->wbs_node_id . ':' . $c->cost_category->value);

        $wbsRows = [];
        $totalBaseline = 0.0;
        $totalVariations = 0.0;
        $totalRevised = 0.0;
        $totalCommitted = 0.0;
        $totalAccrued = 0.0;
        $totalActual = 0.0;
        $totalEtc = 0.0;

        foreach ($lines as $line) {
            $key = $line->wbs_node_id . ':' . $line->cost_category->value;
            /** @var RealtimeProjectCostCommitment|null $c */
            $c = $commitments->get($key);

            $committed = $c !== null ? (float) $c->committed_uninvoiced_amount : 0.0;
            $accrued = $c !== null ? (float) $c->received_uninvoiced_accrual_amount : 0.0;
            $actual = $c !== null ? (float) $c->actual_invoiced_or_labor_amount : 0.0;
            $exposure = $committed + $accrued + $actual;
            $revised = (float) $line->revised_budget;
            $etc = $line->manual_etc_override !== null
                ? (float) $line->manual_etc_override
                : max(0.0, $revised - $exposure);
            $eac = $actual + $accrued + $committed + $etc;

            $totalBaseline += (float) $line->total_baseline_cost;
            $totalVariations += (float) $line->approved_variations;
            $totalRevised += $revised;
            $totalCommitted += $committed;
            $totalAccrued += $accrued;
            $totalActual += $actual;
            $totalEtc += $etc;

            $wbsRows[] = [
                'id' => $line->id,
                'wbs_node_id' => $line->wbs_node_id,
                'cost_category' => $line->cost_category->value,
                'baseline_cost' => (float) $line->total_baseline_cost,
                'approved_variations' => (float) $line->approved_variations,
                'revised_budget' => $revised,
                'committed_uninvoiced' => $committed,
                'received_accrued' => $accrued,
                'actual_invoiced_labor' => $actual,
                'total_exposure' => $exposure,
                'etc' => $etc,
                'eac' => $eac,
                'manual_etc_override' => $line->manual_etc_override !== null ? (float) $line->manual_etc_override : null,
            ];
        }

        $totalExposure = $totalCommitted + $totalAccrued + $totalActual;
        $totalEac = $totalExposure + $totalEtc;
        $contractedRevenue = $budget !== null ? (float) $budget->contracted_revenue_amount : 0.0;
        $initialMarginPct = $contractedRevenue > 0.0
            ? round((($contractedRevenue - $totalBaseline) / $contractedRevenue) * 100.0, 2)
            : 0.0;
        $expectedMarginPct = $contractedRevenue > 0.0
            ? round((($contractedRevenue - $totalEac) / $contractedRevenue) * 100.0, 2)
            : 0.0;

        $latestValuation = EarnedValueAndWipValuation::query()
            ->where('tenant_id', $tenantId)
            ->where('project_id', $projectId)
            ->orderByDesc('as_of_date')
            ->first();

        $pendingDerogations = ProjectPoBudgetDerogation::query()
            ->where('tenant_id', $tenantId)
            ->where('project_id', $projectId)
            ->where('status', 'pending')
            ->get();

        return [
            'project_id' => $projectId,
            'budget' => $budget,
            'kpis' => [
                'contracted_revenue' => $contractedRevenue,
                'total_baseline' => $totalBaseline,
                'total_variations' => $totalVariations,
                'total_revised_budget' => $totalRevised,
                'total_committed' => $totalCommitted,
                'total_accrued' => $totalAccrued,
                'total_actual' => $totalActual,
                'total_exposure' => $totalExposure,
                'total_etc' => $totalEtc,
                'total_eac' => $totalEac,
                'initial_margin_pct' => $initialMarginPct,
                'expected_margin_pct' => $expectedMarginPct,
                'cfo_red_alert' => $contractedRevenue > 0.0 && $totalEac > $contractedRevenue,
            ],
            'wbs_rows' => $wbsRows,
            'latest_valuation' => $latestValuation,
            'pending_derogations' => $pendingDerogations,
        ];
    }
}
