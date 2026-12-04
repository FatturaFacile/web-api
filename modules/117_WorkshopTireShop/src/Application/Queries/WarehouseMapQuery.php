<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Queries;

/**
 * The visual warehouse map: zones, aisles, racks and bins with their occupancy, the deposits in each bin and the ones that match the filters.
 */
final readonly class WarehouseMapQuery
{
    public function __construct(public ?string $search = null, public ?string $customerId = null, public ?string $seasonType = null)
    {
    }
}
