<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services\Views;

use Illuminate\Support\Collection;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Models\WorkOrderPart;
use Modules\QualityMaintenance\Models\WorkOrderDetail;
use Modules\QualityMaintenance\Models\WorkOrderTask;

/**
 * A maintenance work order of the asset module merged with its quality-maintenance details, tasks, parts and technicians.
 */
final readonly class WorkOrderView
{
    /**
     * @param  Collection<int, WorkOrderTask>  $tasks
     * @param  Collection<int, WorkOrderPart>  $parts
     * @param  list<array{user_id: string, name: string|null}>  $technicians
     */
    public function __construct(
        public MaintenanceWorkOrder $workOrder,
        public ?WorkOrderDetail $detail,
        public string $effectiveStatus,
        public ?FixedAsset $asset,
        public Collection $tasks,
        public Collection $parts,
        public array $technicians,
        public bool $full = false,
    ) {}
}
