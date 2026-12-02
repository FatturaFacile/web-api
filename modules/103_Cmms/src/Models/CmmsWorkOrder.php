<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Cmms\Domain\Enums\WorkOrderPriority;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Domain\Enums\WorkOrderType;

/**
 * Maintenance work order: preventive (from a plan), predictive or corrective (breakdown) with the failure and restoration stamps behind MTBF / MTTR.
 *
 * @property WorkOrderType $type
 * @property WorkOrderStatus $status
 * @property WorkOrderPriority $priority
 * @property CarbonInterface|null $failed_at
 * @property CarbonInterface|null $scheduled_for
 * @property CarbonInterface|null $due_date
 * @property CarbonInterface|null $started_at
 * @property CarbonInterface|null $completed_at
 * @property CarbonInterface|null $restored_at
 * @property CarbonInterface|null $closed_at
 * @property int $downtime_minutes
 * @property int $labor_minutes
 * @property float $labor_cost
 * @property float $parts_cost
 * @property float $total_cost
 */
final class CmmsWorkOrder extends BaseEnterpriseModel
{
    protected $table = 'cmms_work_orders';

    protected function casts(): array
    {
        return [
            'type' => WorkOrderType::class,
            'status' => WorkOrderStatus::class,
            'priority' => WorkOrderPriority::class,
            'failed_at' => 'datetime',
            'scheduled_for' => 'datetime',
            'due_date' => 'date',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
            'restored_at' => 'datetime',
            'closed_at' => 'datetime',
            'downtime_minutes' => 'integer',
            'labor_minutes' => 'integer',
            'labor_cost' => 'float',
            'parts_cost' => 'float',
            'total_cost' => 'float',
        ];
    }

    /**
     * @return BelongsTo<CmmsAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(CmmsAsset::class, 'asset_id');
    }

    /**
     * @return BelongsTo<CmmsMaintenancePlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(CmmsMaintenancePlan::class, 'plan_id');
    }

    /**
     * @return HasMany<CmmsWorkOrderTask, $this>
     */
    public function tasks(): HasMany
    {
        return $this->hasMany(CmmsWorkOrderTask::class, 'work_order_id')->orderBy('sequence');
    }

    /**
     * @return HasMany<CmmsWorkOrderTimeLog, $this>
     */
    public function timeLogs(): HasMany
    {
        return $this->hasMany(CmmsWorkOrderTimeLog::class, 'work_order_id')->orderBy('started_at');
    }

    /**
     * @return HasMany<CmmsWorkOrderPart, $this>
     */
    public function parts(): HasMany
    {
        return $this->hasMany(CmmsWorkOrderPart::class, 'work_order_id');
    }
}
