<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;

/**
 * Quality-maintenance details of a maintenance work order of the asset module (the base work order stays the master record): kind, failure analysis, extended status, link to an NCR or a condition rule.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $work_order_id
 * @property string|null $title
 * @property string $kind
 * @property string $extended_status
 * @property string|null $failure_code
 * @property string|null $symptom
 * @property string|null $cause
 * @property string|null $remedy
 * @property string|null $ncr_id
 * @property string|null $condition_rule_id
 * @property bool $stops_asset
 * @property int $manual_downtime_minutes
 * @property Carbon|null $waiting_parts_since
 * @property string|null $verified_by
 * @property Carbon|null $verified_at
 */
final class WorkOrderDetail extends BaseEnterpriseModel
{
    public const array Kinds = ['preventive', 'predictive', 'corrective', 'breakdown', 'calibration', 'safety_compliance'];

    public const array ExtendedStatuses = ['draft', 'scheduled', 'in_progress', 'waiting_parts', 'completed', 'verified', 'cancelled'];

    protected $table = 'qmc_work_order_details';

    protected function casts(): array
    {
        return [
            'stops_asset' => 'boolean',
            'manual_downtime_minutes' => 'integer',
            'waiting_parts_since' => 'datetime',
            'verified_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<MaintenanceWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(MaintenanceWorkOrder::class, 'work_order_id');
    }

    /**
     * @return HasMany<WorkOrderTask, $this>
     */
    public function tasks(): HasMany
    {
        return $this->hasMany(WorkOrderTask::class, 'work_order_id')->orderBy('sort_order');
    }

    /**
     * @return HasMany<WorkOrderTechnician, $this>
     */
    public function technicians(): HasMany
    {
        return $this->hasMany(WorkOrderTechnician::class, 'work_order_id');
    }
}
