<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Services;

use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;

/** Inventory by difference: Consumed = RemainingOpenQty - CountedRemainingQty. */
final class ShelfDifferenceCalculator
{
    public function consumed(float $remainingOpenQty, float $countedRemainingQty): float
    {
        if ($countedRemainingQty < 0.0) {
            throw ConsignmentRuleViolation::because('COUNT_NEGATIVE');
        }

        if ($countedRemainingQty - $remainingOpenQty > 0.00005) {
            throw ConsignmentRuleViolation::because('COUNT_EXCEEDS_OPEN_QUANTITY', ['counted' => $countedRemainingQty, 'open' => $remainingOpenQty]);
        }

        return round(max(0.0, $remainingOpenQty - $countedRemainingQty), 4);
    }
}
