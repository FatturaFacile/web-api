<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Commands;

use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;

/**
 * Generates the valuation schedule of the WIP and finished goods of a period under the OIC 13 or the CO / Swiss GAAP FER rules.
 */
final readonly class GenerateWipInventoryValuationCommand
{
    /**
     * @param  list<array<string, mixed>>  $lines  item_type, quantity, completion_percentage, direct_cost_unit, fixed_overhead_unit, variable_overhead_unit, capacity_utilization, admin_commercial_unit, product_id, product_label, warehouse_id
     */
    public function __construct(
        public int $year,
        public int $month,
        public AccountingStandard $standard,
        public array $lines,
        public ?string $createdBy = null,
    ) {}
}
