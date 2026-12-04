<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Commands;

/**
 * Removes an item schedule and its buckets from a horizon; a schedule already released to MRP cannot be removed.
 */
final readonly class DeleteMpsItemScheduleCommand
{
    public function __construct(public string $tenantId, public string $scheduleId) {}
}
