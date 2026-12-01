<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Services;

use Modules\DangerousGoods\Domain\Enums\QuantityBasis;

/**
 * Units of measure of the document lines that are themselves a mass or a volume: they convert straight to kilograms or litres. Any other unit (pieces,
 * packs, drums) takes the net content declared on the product profile.
 */
final class QuantityUnits
{
    /** @var array<string, array{factor: float, basis: QuantityBasis}> */
    private const array MAP = [
        'KG' => ['factor' => 1.0, 'basis' => QuantityBasis::Kilograms],
        'KGM' => ['factor' => 1.0, 'basis' => QuantityBasis::Kilograms],
        'G' => ['factor' => 0.001, 'basis' => QuantityBasis::Kilograms],
        'GR' => ['factor' => 0.001, 'basis' => QuantityBasis::Kilograms],
        'GRM' => ['factor' => 0.001, 'basis' => QuantityBasis::Kilograms],
        'T' => ['factor' => 1000.0, 'basis' => QuantityBasis::Kilograms],
        'TON' => ['factor' => 1000.0, 'basis' => QuantityBasis::Kilograms],
        'TNE' => ['factor' => 1000.0, 'basis' => QuantityBasis::Kilograms],
        'L' => ['factor' => 1.0, 'basis' => QuantityBasis::Litres],
        'LT' => ['factor' => 1.0, 'basis' => QuantityBasis::Litres],
        'LTR' => ['factor' => 1.0, 'basis' => QuantityBasis::Litres],
        'DL' => ['factor' => 0.1, 'basis' => QuantityBasis::Litres],
        'CL' => ['factor' => 0.01, 'basis' => QuantityBasis::Litres],
        'ML' => ['factor' => 0.001, 'basis' => QuantityBasis::Litres],
        'MLT' => ['factor' => 0.001, 'basis' => QuantityBasis::Litres],
    ];

    /**
     * @return array{factor: float, basis: QuantityBasis}|null null when the unit is a count of pieces or packages
     */
    public function resolve(?string $unit): ?array
    {
        if ($unit === null) {
            return null;
        }

        return self::MAP[strtoupper(trim($unit))] ?? null;
    }
}
