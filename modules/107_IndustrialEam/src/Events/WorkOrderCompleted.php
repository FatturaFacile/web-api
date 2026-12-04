<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Events;

final readonly class WorkOrderCompleted
{
    public function __construct(public string $workOrderId, public string $assetId, public string $maintenanceType, public int $downtimeMinutes) {}
}
