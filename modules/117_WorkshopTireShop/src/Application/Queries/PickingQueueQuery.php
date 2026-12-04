<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Queries;

/**
 * The picking queue of the warehouse: the sets whose picking is requested or prepared, linked to their upcoming appointment, by appointment time.
 */
final readonly class PickingQueueQuery
{
    public function __construct(public ?string $status = null)
    {
    }
}
