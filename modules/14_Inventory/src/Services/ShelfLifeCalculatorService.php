<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\Inventory\DTOs\ShelfLifeAssessment;
use Modules\Inventory\DTOs\ShelfLifeRequirement;
use Modules\Inventory\Enums\ExpiryBasis;
use Modules\Inventory\Enums\ShelfLifeTrafficLight;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;

/**
 * Pure shelf-life arithmetic: the governing date of a lot, remaining days, residual percentage, the traffic-light
 * class and the compliance of a lot against a minimum residual requirement.
 */
final class ShelfLifeCalculatorService
{
    /**
     * The date that governs a lot: the best-before date for items kept by TMC / MHD, the expiry date otherwise. Each
     * falls back to the other when the preferred one is missing.
     */
    public function governingDate(StockLot $lot, ?StockItem $item = null): ?CarbonImmutable
    {
        $basis = ExpiryBasis::tryFrom((string) ($item === null ? ExpiryBasis::ExpiryDate->value : $item->expiry_basis)) ?? ExpiryBasis::ExpiryDate;

        $preferred = $basis === ExpiryBasis::BestBeforeDate ? $lot->best_before_date : $lot->expiration_date;
        $fallback = $basis === ExpiryBasis::BestBeforeDate ? $lot->expiration_date : $lot->best_before_date;
        $date = $preferred ?? $fallback;

        return $date === null ? null : CarbonImmutable::parse($date->toDateString())->startOfDay();
    }

    public function assessLot(StockLot $lot, ?StockItem $item, CarbonInterface $referenceDate): ShelfLifeAssessment
    {
        $production = $lot->production_date ?? $lot->manufacturing_date;

        return $this->assess(
            $this->governingDate($lot, $item),
            $production === null ? null : CarbonImmutable::parse($production->toDateString()),
            $item?->shelf_life_days,
            $referenceDate,
        );
    }

    public function assess(?CarbonInterface $governingDate, ?CarbonInterface $productionDate, ?int $fallbackTotalDays, CarbonInterface $referenceDate): ShelfLifeAssessment
    {
        if ($governingDate === null) {
            return new ShelfLifeAssessment(null, null, null, null, null);
        }

        $governing = CarbonImmutable::parse($governingDate->toDateString())->startOfDay();
        $reference = CarbonImmutable::parse($referenceDate->toDateString())->startOfDay();
        $remaining = (int) $reference->diffInDays($governing, false);

        $total = null;
        if ($productionDate !== null) {
            $total = (int) CarbonImmutable::parse($productionDate->toDateString())->startOfDay()->diffInDays($governing, false);
        }
        if (($total === null || $total <= 0) && $fallbackTotalDays !== null && $fallbackTotalDays > 0) {
            $total = $fallbackTotalDays;
        }

        $percent = null;
        if ($total !== null && $total > 0) {
            $percent = round($remaining / $total * 100, 2);
        }

        return new ShelfLifeAssessment(
            governingDate: $governing->toDateString(),
            remainingDays: $remaining,
            totalDays: $total !== null && $total > 0 ? $total : null,
            residualPercent: $percent,
            trafficLight: ShelfLifeTrafficLight::fromRemainingDays($remaining),
        );
    }

    /**
     * Whether a lot meets the requirement. A lot without a governing date, or whose total life is unknown for a
     * percentage rule, cannot be measured on that criterion and is not failed on it.
     *
     * @return array{compliant: bool, failed_on: ?string}
     */
    public function compliance(ShelfLifeAssessment $assessment, ShelfLifeRequirement $requirement): array
    {
        if ($assessment->remainingDays === null || ! $requirement->isDefined()) {
            return ['compliant' => true, 'failed_on' => null];
        }

        if ($requirement->minResidualDays !== null && $assessment->remainingDays < $requirement->minResidualDays) {
            return ['compliant' => false, 'failed_on' => 'days'];
        }

        if ($requirement->minResidualPercent !== null && $assessment->residualPercent !== null && $assessment->residualPercent < $requirement->minResidualPercent) {
            return ['compliant' => false, 'failed_on' => 'percent'];
        }

        return ['compliant' => true, 'failed_on' => null];
    }
}
