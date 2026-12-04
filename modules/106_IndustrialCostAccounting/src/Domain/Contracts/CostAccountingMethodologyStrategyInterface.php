<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Contracts;

use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;

/**
 * Valuation methodology of the industrial cost accounting: what is imputed in the BAB, how the fixed overhead is absorbed against the normal capacity
 * and which cost tiers the inventory (WIP, finished goods) may carry.
 */
interface CostAccountingMethodologyStrategyInterface
{
    public function standard(): AccountingStandard;

    /**
     * Imputed (calculatory) costs of a cost center for one month.
     *
     * @return array{depreciation: float, interest: float, total: float}
     */
    public function imputedCosts(float $depreciationDelta, float $investedCapital, float $annualInterestRate): array;

    /**
     * Fixed overhead absorbed by the production, and the part left unabsorbed by the idle capacity (actual below normal hours).
     *
     * @return array{absorbed_fixed: float, sub_activity: float}
     */
    public function absorbFixedOverhead(float $fixedOverhead, float $normalHours, float $actualHours): array;

    /**
     * Cost tiers of a product or inventory item.
     *
     * @return array{inventory_cost: float, capitalized_overhead: float, excluded_sub_activity: float, excluded_admin_commercial: float, full_cost: float}
     */
    public function costStructure(float $directCost, float $industrialOverhead, float $subActivityCost, float $adminCommercialOverhead): array;
}
