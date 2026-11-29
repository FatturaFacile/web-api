<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Services;

use Modules\StatisticalSurveys\Domain\Enums\RoundingRule;

/**
 * Official rounding of a computed value. Half values round away from zero. The thousands rules round to the nearest 1000 currency units and keep the
 * figure in currency units (the exporters divide by RoundingRule::scale() for the official "in 1000" columns), so that totals reconcile exactly.
 */
final class RoundingPolicy
{
    public function round(float $value, RoundingRule $rule): float
    {
        return match ($rule) {
            RoundingRule::EXACT_2_DECIMALS => round($value, 2),
            RoundingRule::NEAREST_INTEGER => round($value, 0),
            RoundingRule::THOUSANDS_CHF, RoundingRule::THOUSANDS_EUR => round($value / 1000, 0) * 1000.0,
            RoundingRule::PERCENTAGE_1_DECIMAL => round($value, 1),
        };
    }
}
