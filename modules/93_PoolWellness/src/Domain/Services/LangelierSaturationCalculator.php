<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Services;

use InvalidArgumentException;
use Modules\PoolWellness\Domain\Enums\WaterBalanceState;
use Modules\PoolWellness\Domain\ValueObjects\LangelierResult;

/**
 * Langelier Saturation Index of pool water:
 *
 *   pHs = (9.3 + A + B) - (C + D)
 *   A = (log10(TDS) - 1) / 10            TDS in mg/L
 *   B = -13.12 * log10(T + 273) + 34.55  T in degrees Celsius
 *   C = log10(calcium hardness) - 0.4    mg/L as CaCO3
 *   D = log10(total alkalinity)          mg/L as CaCO3
 *   LSI = pH - pHs
 *
 * The state is read on the value rounded to two decimals: CORROSIVE below -0.3, SCALE_FORMING above +0.3, BALANCED in between (limits included).
 */
final class LangelierSaturationCalculator
{
    public function __construct(
        private readonly float $corrosiveBelow = -0.3,
        private readonly float $scaleFormingAbove = 0.3,
    ) {}

    /**
     * @throws InvalidArgumentException when TDS, calcium hardness or alkalinity is not positive
     */
    public function calculate(float $ph, float $temperatureCelsius, float $tdsMgL, float $calciumHardnessMgL, float $alkalinityMgL): LangelierResult
    {
        if ($tdsMgL <= 0 || $calciumHardnessMgL <= 0 || $alkalinityMgL <= 0) {
            throw new InvalidArgumentException('TDS, calcium hardness and alkalinity must be positive.');
        }

        $a = (log10($tdsMgL) - 1) / 10;
        $b = -13.12 * log10($temperatureCelsius + 273) + 34.55;
        $c = log10($calciumHardnessMgL) - 0.4;
        $d = log10($alkalinityMgL);
        $saturation = (9.3 + $a + $b) - ($c + $d);
        $value = round($ph - $saturation, 2);

        return new LangelierResult(
            $value,
            round($saturation, 2),
            $this->classify($value),
            ['a' => round($a, 4), 'b' => round($b, 4), 'c' => round($c, 4), 'd' => round($d, 4)],
        );
    }

    public function classify(float $lsi): WaterBalanceState
    {
        $lsi = round($lsi, 2);

        return match (true) {
            $lsi < $this->corrosiveBelow => WaterBalanceState::CORROSIVE,
            $lsi > $this->scaleFormingAbove => WaterBalanceState::SCALE_FORMING,
            default => WaterBalanceState::BALANCED,
        };
    }
}
