<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\ValueObjects;

use InvalidArgumentException;

final readonly class WeightMeasurement
{
    public float $netKg;

    public float $payableNetKg;

    public function __construct(
        public float $grossKg,
        public float $tareKg = 0.0,
        public float $impurityDeductionPct = 0.0,
        public float $yieldPct = 100.0,
    ) {
        if ($grossKg < 0 || $tareKg < 0) {
            throw new InvalidArgumentException('Gross and tare weights must be non-negative.');
        }
        if ($tareKg > $grossKg && $tareKg > 0) {
            throw new InvalidArgumentException('Tare weight cannot exceed gross weight.');
        }
        if ($impurityDeductionPct < 0 || $impurityDeductionPct > 100) {
            throw new InvalidArgumentException('Impurity deduction percentage must be between 0 and 100.');
        }
        if ($yieldPct < 0 || $yieldPct > 100) {
            throw new InvalidArgumentException('Yield percentage must be between 0 and 100.');
        }

        $this->netKg = round(max(0.0, $grossKg - $tareKg), 3);
        $afterImpurity = $this->netKg * (1.0 - ($impurityDeductionPct / 100.0));
        $this->payableNetKg = round($afterImpurity * ($yieldPct / 100.0), 3);
    }
}
