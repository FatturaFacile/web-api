<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Services;

use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterCategory;
use Modules\IndustrialCostAccounting\Domain\Enums\RunStatus;
use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;
use Modules\IndustrialCostAccounting\Models\CostAllocationCascadeRun;
use Modules\IndustrialCostAccounting\Models\CostCenterPeriodResult;

/**
 * Standard versus actual dashboard of a run: price / spending, efficiency and volume absorption variances per production center and in total
 * (positive = unfavorable, negative = favorable).
 */
final class StandardVsActualVarianceService
{
    /**
     * @return array{run_id: string, period_year: int, period_month: int, accounting_standard: string, totals: array<string, float>, centers: list<array<string, mixed>>}
     */
    public function forRun(?string $runId, ?int $year = null, ?int $month = null): array
    {
        $query = CostAllocationCascadeRun::query();

        if ($runId !== null) {
            $query->whereKey($runId);
        } else {
            $query->when($year !== null, fn ($q) => $q->where('period_year', $year))->when($month !== null, fn ($q) => $q->where('period_month', $month));
        }

        $run = $query->orderByRaw("CASE status WHEN '".RunStatus::CLOSED->value."' THEN 0 WHEN '".RunStatus::EXPORTED->value."' THEN 0 ELSE 1 END")->latest('created_at')->first();

        if ($run === null) {
            throw IndustrialCostException::notFound('run_not_found');
        }

        $centers = [];
        $totals = ['price' => 0.0, 'efficiency' => 0.0, 'volume' => 0.0, 'total' => 0.0];

        $results = CostCenterPeriodResult::query()->where('run_id', $run->id)->with('costCenter')->get()
            ->filter(static fn (CostCenterPeriodResult $r): bool => $r->costCenter?->category === CostCenterCategory::ProductionDirect);

        foreach ($results as $result) {
            $price = (float) $result->price_variance;
            $efficiency = (float) $result->efficiency_variance;
            $volume = (float) $result->volume_absorption_variance;
            $total = round($price + $efficiency + $volume, 4);

            foreach (['price' => $price, 'efficiency' => $efficiency, 'volume' => $volume, 'total' => $total] as $key => $value) {
                $totals[$key] = round($totals[$key] + $value, 4);
            }

            $centers[] = [
                'cost_center_id' => $result->cost_center_id,
                'code' => $result->costCenter?->code,
                'name' => $result->costCenter?->name,
                'actual_hours' => (float) $result->actual_hours,
                'standard_hours_allowed' => (float) $result->standard_hours_allowed,
                'capacity_normal_hours' => (float) $result->capacity_normal_hours,
                'actual_hourly_rate' => (float) $result->actual_hourly_rate,
                'standard_hourly_rate' => (float) $result->standard_hourly_rate,
                'price_variance' => $price,
                'efficiency_variance' => $efficiency,
                'volume_absorption_variance' => $volume,
                'total_variance' => $total,
                'favorable' => $total <= 0,
            ];
        }

        return [
            'run_id' => $run->id,
            'period_year' => (int) $run->period_year,
            'period_month' => (int) $run->period_month,
            'accounting_standard' => $run->accounting_standard->value,
            'totals' => $totals,
            'centers' => $centers,
        ];
    }
}
