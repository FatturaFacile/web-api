<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;

/**
 * A task (checklist step) of a maintenance work order.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $work_order_id
 * @property string $title
 * @property bool $is_required
 * @property bool $is_done
 * @property string|null $done_by
 * @property Carbon|null $done_at
 * @property string|null $notes
 * @property int $sort_order
 */
final class WorkOrderTask extends BaseEnterpriseModel
{
    protected $table = 'qmc_work_order_tasks';

    protected function casts(): array
    {
        return [
            'is_required' => 'boolean',
            'is_done' => 'boolean',
            'done_at' => 'datetime',
            'sort_order' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<MaintenanceWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(MaintenanceWorkOrder::class, 'work_order_id');
    }
}
