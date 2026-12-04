<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Projects\Enums\ProjectWipMethod;
use Modules\Projects\Models\EarnedValueAndWipValuation;
use Modules\Projects\Models\ProjectBaselineBudgetAndRevision;
use Modules\Projects\Models\ProjectBaselineWbsCostLine;
use Modules\Projects\Models\RealtimeProjectCostCommitment;
use Modules\Projects\Services\Wip\WipAccountingStrategyResolver;

final class CalculateProjectEacAndYearEndWipValuationCommand
{
    public function __construct(
        private readonly WipAccountingStrategyResolver $strategyResolver,
    ) {}

    /**
     * Computes WBS & project ETC/EAC, triggers CFO red alert + Onerous Contract loss provision
     * whenever EAC > ContractedRevenue, and resolves IProjectWipAccountingStrategy by country.
     */
    public function execute(
        string $tenantId,
        string $projectId,
        string $countryCode,
        string $asOfDate,
        float $pvBcws,
        float $evBcwp,
        float $billedToDate = 0.0,
        bool $isUltraAnnual = true,
    ): EarnedValueAndWipValuation {
        return DB::transaction(function () use (
            $tenantId,
            $projectId,
            $countryCode,
            $asOfDate,
            $pvBcws,
            $evBcwp,
            $billedToDate,
            $isUltraAnnual,
        ): EarnedValueAndWipValuation {
            /** @var ProjectBaselineBudgetAndRevision|null $budget */
            $budget = ProjectBaselineBudgetAndRevision::query()
                ->where('tenant_id', $tenantId)
                ->where('project_id', $projectId)
                ->orderByDesc('version_number')
                ->first();

            $contractedRevenue = $budget !== null ? (float) $budget->contracted_revenue_amount : 0.0;
            $wipMethod = $budget !== null ? $budget->wip_method : ProjectWipMethod::PocCostToCost;

            $lines = $budget !== null
                ? ProjectBaselineWbsCostLine::query()
                    ->where('tenant_id', $tenantId)
                    ->where('baseline_budget_id', $budget->id)
                    ->get()
                : collect();

            $bac = (float) $lines->sum('revised_budget');
            $manualEtcSum = $lines->whereNotNull('manual_etc_override')->sum('manual_etc_override');
            $hasManualEtc = $lines->whereNotNull('manual_etc_override')->isNotEmpty();

            $commitments = RealtimeProjectCostCommitment::query()
                ->where('tenant_id', $tenantId)
                ->where('project_id', $projectId)
                ->get();

            $acAcwp = (float) $commitments->sum(fn (RealtimeProjectCostCommitment $c): float => (float) $c->actual_invoiced_or_labor_amount);

            $cv = round($evBcwp - $acAcwp, 4);
            $sv = round($evBcwp - $pvBcws, 4);
            $cpi = $acAcwp > 0.0 ? round($evBcwp / $acAcwp, 4) : 1.0;
            $spi = $pvBcws > 0.0 ? round($evBcwp / $pvBcws, 4) : 1.0;

            if ($hasManualEtc) {
                $etc = round((float) $manualEtcSum, 4);
                $eac = round($acAcwp + $etc, 4);
            } else {
                $eac = $cpi > 0.0 && $bac > 0.0 ? round($bac / $cpi, 4) : $acAcwp;
                $etc = round(max(0.0, $eac - $acAcwp), 4);
            }

            $cfoRedAlert = $contractedRevenue > 0.0 && $eac > $contractedRevenue;

            $strategy = $this->strategyResolver->resolve($countryCode);
            $wipResult = $strategy->calculate([
                'project_id' => $projectId,
                'wip_method' => $wipMethod,
                'contracted_revenue' => $contractedRevenue,
                'actual_cost' => $acAcwp,
                'eac' => $eac,
                'billed_to_date' => $billedToDate,
                'is_ultra_annual' => $isUltraAnnual,
                'as_of_date' => $asOfDate,
            ]);

            $payload = $wipResult['tax_schedule_payload'];
            $payload['journal_lines'] = $wipResult['journal_lines'];

            return EarnedValueAndWipValuation::query()->create([
                'id' => (string) Str::uuid(),
                'tenant_id' => $tenantId,
                'project_id' => $projectId,
                'as_of_date' => $asOfDate,
                'pv_bcws' => number_format($pvBcws, 4, '.', ''),
                'ev_bcwp' => number_format($evBcwp, 4, '.', ''),
                'ac_acwp' => number_format($acAcwp, 4, '.', ''),
                'cv' => number_format($cv, 4, '.', ''),
                'sv' => number_format($sv, 4, '.', ''),
                'cpi' => number_format($cpi, 4, '.', ''),
                'spi' => number_format($spi, 4, '.', ''),
                'etc' => number_format($etc, 4, '.', ''),
                'eac' => number_format($eac, 4, '.', ''),
                'poc_pct' => number_format($wipResult['poc_pct'], 4, '.', ''),
                'accrued_wip_asset_amount' => number_format($wipResult['accrued_wip_asset_amount'], 4, '.', ''),
                'deferred_revenue_liability_amount' => number_format($wipResult['deferred_revenue_liability_amount'], 4, '.', ''),
                'onerous_contract_loss_provision_amount' => number_format($wipResult['onerous_contract_loss_provision_amount'], 4, '.', ''),
                'standard_applied' => $wipResult['standard_applied']->value,
                'tax_schedule_payload' => $payload,
                'cfo_red_alert_triggered' => $cfoRedAlert,
            ]);
        });
    }
}
