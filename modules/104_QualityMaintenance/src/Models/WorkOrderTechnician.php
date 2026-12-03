<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;

/**
 * A technician assigned to a maintenance work order.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $work_order_id
 * @property string $user_id
 */
final class WorkOrderTechnician extends BaseEnterpriseModel
{
    protected $table = 'qmc_work_order_technicians';

    /**
     * @return BelongsTo<MaintenanceWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(MaintenanceWorkOrder::class, 'work_order_id');
    }
}
