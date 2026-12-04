<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Strategies;

use Modules\IndustrialCostAccounting\Domain\Contracts\CostAccountingMethodologyStrategyInterface;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;

/**
 * Switzerland — BAB / BEBU with Swiss GAAP FER: the operational accounting separates the financial expense (Aufwand) from the imputed costs
 * (Kalkulatorische Kosten: replacement value depreciation and interest on the invested operating capital). The Herstellkosten
 * (Materialeinzel- + Materialgemeinkosten + Fertigungseinzel- + Fertigungsgemeinkosten) value the inventory; adding the Verwaltungs- und
 * Vertriebsgemeinkosten gives the Selbstkosten (full cost to sell).
 */
final class ChBebBabKaeferFullCostingStrategy implements CostAccountingMethodologyStrategyInterface
{
    public function standard(): AccountingStandard
    {
        return AccountingStandard::CH_BAB_FER;
    }

    public function imputedCosts(float $depreciationDelta, float $investedCapital, float $annualInterestRate): array
    {
        $interest = round($investedCapital * $annualInterestRate / 12, 4);
        $depreciation = round($depreciationDelta, 4);

        return ['depreciation' => $depreciation, 'interest' => $interest, 'total' => round($depreciation + $interest, 4)];
    }

    public function absorbFixedOverhead(float $fixedOverhead, float $normalHours, float $actualHours): array
    {
        // The Swiss cost rate is the full Gemeinkosten rate: every fixed franc is absorbed (the volume variance still reports the idle capacity).
        return ['absorbed_fixed' => round($fixedOverhead, 4), 'sub_activity' => 0.0];
    }

    public function costStructure(float $directCost, float $industrialOverhead, float $subActivityCost, float $adminCommercialOverhead): array
    {
        $herstellkosten = round($directCost + $industrialOverhead + $subActivityCost, 4);

        return [
            'inventory_cost' => $herstellkosten,
            'capitalized_overhead' => round($industrialOverhead + $subActivityCost, 4),
            'excluded_sub_activity' => 0.0,
            'excluded_admin_commercial' => round($adminCommercialOverhead, 4),
            'full_cost' => round($herstellkosten + $adminCommercialOverhead, 4),
        ];
    }
}
