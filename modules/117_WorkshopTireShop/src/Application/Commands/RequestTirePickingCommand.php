<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Commands;

use Carbon\CarbonImmutable;

/**
 * Asks the warehouse to bring a stored tire set to the bay: optionally for a work order and a due time (the appointment).
 */
final readonly class RequestTirePickingCommand
{
    public function __construct(
        public string $depositId,
        public ?string $workOrderId = null,
        public ?CarbonImmutable $dueAt = null,
        public ?string $userId = null,
    ) {
    }
}
