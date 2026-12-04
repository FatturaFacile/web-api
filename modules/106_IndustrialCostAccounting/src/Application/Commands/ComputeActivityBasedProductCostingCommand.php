<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Commands;

use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;

/**
 * Activity based cost of one or more batches (products, lots or production orders). Without `persist` the calculation is an on-demand simulation.
 */
final readonly class ComputeActivityBasedProductCostingCommand
{
    /**
     * @param  list<array<string, mixed>>  $items  quantity, selling_price, direct_material, direct_labor, direct_machine, sub_activity_cost, consumption {pool code: volume}, product_id, product_family, customer_id, lot_number, production_order_id
     */
    public function __construct(
        public AccountingStandard $standard,
        public array $items,
        public ?string $runId = null,
        public bool $persist = true,
        public ?string $createdBy = null,
    ) {}
}
