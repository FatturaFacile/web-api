<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Strategies;

use Modules\IndustrialCostAccounting\Domain\Contracts\CostAccountingMethodologyStrategyInterface;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;

/**
 * Italy — art. 2426 n. 1 c.c. and OIC 13: the cost of production of semi-finished and finished goods is the direct cost plus the industrial overhead
 * reasonably attributable to the product, computed on the normal production capacity. The fixed overhead left unabsorbed by an actual activity below
 * the normal capacity (oneri di sub-attività) and the general administrative, commercial and R&D expenses stay out of the inventory value. Imputed
 * costs are not statutory costs: the BAB carries only the costs of the financial accounting.
 */
final class ItDirectFullCostingValutazioneRimanenzeOic13Strategy implements CostAccountingMethodologyStrategyInterface
{
    public function standard(): AccountingStandard
    {
        return AccountingStandard::IT_OIC13;
    }

    public function imputedCosts(float $depreciationDelta, float $investedCapital, float $annualInterestRate): array
    {
        return ['depreciation' => 0.0, 'interest' => 0.0, 'total' => 0.0];
    }

    public function absorbFixedOverhead(float $fixedOverhead, float $normalHours, float $actualHours): array
    {
        if ($normalHours <= 0.0 || $actualHours >= $normalHours) {
            return ['absorbed_fixed' => round($fixedOverhead, 4), 'sub_activity' => 0.0];
        }

        $absorbed = round($fixedOverhead * max(0.0, $actualHours) / $normalHours, 4);

        return ['absorbed_fixed' => $absorbed, 'sub_activity' => round($fixedOverhead - $absorbed, 4)];
    }

    public function costStructure(float $directCost, float $industrialOverhead, float $subActivityCost, float $adminCommercialOverhead): array
    {
        $inventory = round($directCost + $industrialOverhead, 4);

        return [
            'inventory_cost' => $inventory,
            'capitalized_overhead' => round($industrialOverhead, 4),
            'excluded_sub_activity' => round($subActivityCost, 4),
            'excluded_admin_commercial' => round($adminCommercialOverhead, 4),
            'full_cost' => round($inventory + $subActivityCost + $adminCommercialOverhead, 4),
        ];
    }
}
