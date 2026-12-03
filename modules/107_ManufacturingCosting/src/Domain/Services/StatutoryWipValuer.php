<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Services;

use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;

/**
 * Values the work in progress of an order for the statutory accounts. Both the Italian standard (OIC 13, art. 92 TUIR) and the Swiss one (art. 960c CO,
 * Swiss GAAP FER 17) value inventory at production cost: direct costs (material, labor, machine, subcontracting) plus the industrial overhead absorbed
 * on them, never the general, administrative and commercial expenses (tracked apart as the excluded non-production cost). The Swiss standard and the
 * OIC 13 also cap the value at the net realizable value when it is lower than the cost (a write-down). Pure arithmetic, no persistence.
 */
final class StatutoryWipValuer
{
    /**
     * @param  array{material: string, labor: string, machine: string, subcontracting: string, overhead: string}  $costs  actual cost charged to the order
     * @param  array{legal_basis: string, include_indirect_overhead: bool}  $policy
     * @return array{standard: string, legal_basis: string, direct_production_cost: string, absorbed_industrial_overhead: string, excluded_non_production_cost: string, production_cost: string, write_down: string, valuation: string}
     */
    public function value(array $costs, ValuationStandard $standard, array $policy, string $excludedRate, ?string $netRealizableValue = null): array
    {
        $direct = Money::add(Money::add($costs['material'], $costs['labor']), Money::add($costs['machine'], $costs['subcontracting']));
        $overhead = $policy['include_indirect_overhead'] ? $costs['overhead'] : '0';
        $productionCost = Money::add($direct, $overhead);
        $excluded = Money::mul($productionCost, $excludedRate);

        $valuation = $productionCost;
        $writeDown = '0';
        if ($netRealizableValue !== null && Money::compare($netRealizableValue, $productionCost) < 0) {
            $valuation = Money::max($netRealizableValue, '0');
            $writeDown = Money::sub($productionCost, $valuation);
        }

        return [
            'standard' => $standard->value,
            'legal_basis' => $policy['legal_basis'],
            'direct_production_cost' => Money::round($direct, 4),
            'absorbed_industrial_overhead' => Money::round($overhead, 4),
            'excluded_non_production_cost' => Money::round($excluded, 4),
            'production_cost' => Money::round($productionCost, 4),
            'write_down' => Money::round($writeDown, 4),
            'valuation' => Money::round($valuation, 4),
        ];
    }
}
