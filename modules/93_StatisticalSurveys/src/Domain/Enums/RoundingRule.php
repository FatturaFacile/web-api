<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Official rounding of a computed value.
 */
enum RoundingRule: string
{
    use HasValues;

    public const string LABEL_GROUP = 'ROUNDING';

    case EXACT_2_DECIMALS = 'EXACT_2_DECIMALS';
    case NEAREST_INTEGER = 'NEAREST_INTEGER';
    case THOUSANDS_CHF = 'THOUSANDS_CHF';
    case THOUSANDS_EUR = 'THOUSANDS_EUR';
    case PERCENTAGE_1_DECIMAL = 'PERCENTAGE_1_DECIMAL';

    /**
     * Unit of the official figure in currency units: the thousands rules report in 1000 CHF / 1000 EUR.
     */
    public function scale(): int
    {
        return match ($this) {
            self::THOUSANDS_CHF, self::THOUSANDS_EUR => 1000,
            default => 1,
        };
    }

    /**
     * Smallest step the rounded figure moves in, used as the reconciliation tolerance of the plausibility checks.
     */
    public function step(): float
    {
        return match ($this) {
            self::EXACT_2_DECIMALS => 0.01,
            self::NEAREST_INTEGER => 1.0,
            self::THOUSANDS_CHF, self::THOUSANDS_EUR => 1000.0,
            self::PERCENTAGE_1_DECIMAL => 0.1,
        };
    }
}
