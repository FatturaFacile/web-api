<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\StrategicFinancialPlanning\Models\CovenantThreshold;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;
use Modules\StrategicFinancialPlanning\Models\PlanCapexItem;
use Modules\StrategicFinancialPlanning\Models\PlanDebtFacility;
use Modules\StrategicFinancialPlanning\Models\PlanHeadcountLine;

/**
 * Headcount plan, capex and depreciation plan, debt and leasing schedule and bank covenant thresholds of a plan. Each list is
 * replaced as a whole (the workbench edits it in a drawer and saves it in one call).
 */
final class PlanItemService
{
    /**
     * @param  list<array<string, mixed>>  $lines
     * @return Collection<int, PlanHeadcountLine>
     */
    public function replaceHeadcount(string $planId, array $lines, ?string $userId): Collection
    {
        $plan = FinancialPlan::query()->findOrFail($planId);

        DB::transaction(function () use ($plan, $lines, $userId): void {
            $plan->headcountLines()->forceDelete();

            foreach ($lines as $line) {
                PlanHeadcountLine::query()->create([
                    'plan_id' => $plan->id, 'role' => $line['role'], 'headcount' => $line['headcount'], 'gross_annual_salary' => $line['gross_annual_salary'],
                    'start_month' => $line['start_month'], 'end_month' => $line['end_month'] ?? null, 'created_by' => $userId, 'updated_by' => $userId,
                ]);
            }
        });

        return $plan->headcountLines()->get();
    }

    /**
     * @param  list<array<string, mixed>>  $items
     * @return Collection<int, PlanCapexItem>
     */
    public function replaceCapex(string $planId, array $items, ?string $userId): Collection
    {
        $plan = FinancialPlan::query()->findOrFail($planId);

        DB::transaction(function () use ($plan, $items, $userId): void {
            $plan->capexItems()->forceDelete();

            foreach ($items as $item) {
                PlanCapexItem::query()->create([
                    'plan_id' => $plan->id, 'category' => $item['category'], 'amount' => $item['amount'], 'month' => $item['month'],
                    'useful_life_months' => $item['useful_life_months'], 'depreciation_start_month' => $item['depreciation_start_month'] ?? $item['month'] + 1,
                    'created_by' => $userId, 'updated_by' => $userId,
                ]);
            }
        });

        return $plan->capexItems()->get();
    }

    /**
     * @param  list<array<string, mixed>>  $facilities
     * @return Collection<int, PlanDebtFacility>
     */
    public function replaceDebts(string $planId, array $facilities, ?string $userId): Collection
    {
        $plan = FinancialPlan::query()->findOrFail($planId);

        DB::transaction(function () use ($plan, $facilities, $userId): void {
            $plan->debtFacilities()->forceDelete();

            foreach ($facilities as $facility) {
                PlanDebtFacility::query()->create([
                    'plan_id' => $plan->id, 'name' => $facility['name'], 'principal' => $facility['principal'], 'start_month' => $facility['start_month'],
                    'duration_months' => $facility['duration_months'], 'amortization' => $facility['amortization'], 'benchmark' => $facility['benchmark'],
                    'fixed_rate_pct' => $facility['fixed_rate_pct'] ?? 0, 'spread_bps' => $facility['spread_bps'] ?? 0, 'created_by' => $userId, 'updated_by' => $userId,
                ]);
            }
        });

        return $plan->debtFacilities()->get();
    }

    /**
     * @param  list<array<string, mixed>>  $thresholds
     * @return Collection<int, CovenantThreshold>
     */
    public function replaceCovenants(string $planId, array $thresholds, ?string $userId): Collection
    {
        $plan = FinancialPlan::query()->findOrFail($planId);

        DB::transaction(function () use ($plan, $thresholds, $userId): void {
            $plan->covenantThresholds()->forceDelete();

            foreach ($thresholds as $row) {
                CovenantThreshold::query()->create([
                    'plan_id' => $plan->id, 'code' => $row['code'], 'comparator' => $row['comparator'], 'threshold' => $row['threshold'],
                    'warning_margin' => $row['warning_margin'] ?? 0, 'is_active' => $row['is_active'] ?? true, 'created_by' => $userId, 'updated_by' => $userId,
                ]);
            }
        });

        return $plan->covenantThresholds()->get();
    }
}
