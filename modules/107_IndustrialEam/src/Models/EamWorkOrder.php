<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderPriority;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;

/**
 * Maintenance work order: preventive, predictive, corrective after a breakdown or safety inspection, with the LOTO permit, the downtime stamps, the costs
 * and the signatures of the operator and the technician.
 *
 * @property string $work_order_number
 * @property string $asset_id
 * @property string|null $plan_id
 * @property MaintenanceType $maintenance_type
 * @property WorkOrderPriority $priority
 * @property WorkOrderStatus $status
 * @property string|null $failure_code_iso14224
 * @property string|null $failure_description
 * @property string|null $root_cause_analysis
 * @property string|null $resolution_notes
 * @property string|null $reported_by_operator_id
 * @property string|null $assigned_technician_id
 * @property string|null $external_vendor_id
 * @property float $external_vendor_cost
 * @property float $internal_labor_hours
 * @property float $internal_labor_cost
 * @property float $spare_parts_total_cost
 * @property CarbonInterface|null $machine_stopped_at
 * @property CarbonInterface|null $machine_restarted_at
 * @property int $actual_downtime_minutes
 * @property bool $requires_loto
 * @property array{template_code?: string|null, steps?: list<array{step: int, text: string}>, notes?: string|null}|null $loto_instructions_json
 * @property bool $safety_permit_signed
 * @property array{completed_steps: list<int>, signed_at: string, signed_by: string|null, padlock_reference: string|null, photo_references: list<string>}|null $loto_checklist_completed_json
 * @property string|null $operator_signature_hash
 * @property string|null $technician_signature_hash
 * @property string|null $reported_via
 * @property CarbonInterface|null $scheduled_for
 * @property CarbonInterface|null $started_at
 * @property CarbonInterface|null $completed_at
 * @property CarbonInterface|null $verified_at
 * @property CarbonInterface|null $cancelled_at
 * @property string|null $cancel_reason
 */
final class EamWorkOrder extends BaseEnterpriseModel
{
    protected $table = 'ieam_work_orders';

    protected function casts(): array
    {
        return [
            'maintenance_type' => MaintenanceType::class,
            'priority' => WorkOrderPriority::class,
            'status' => WorkOrderStatus::class,
            'external_vendor_cost' => 'float',
            'internal_labor_hours' => 'float',
            'internal_labor_cost' => 'float',
            'spare_parts_total_cost' => 'float',
            'machine_stopped_at' => 'datetime',
            'machine_restarted_at' => 'datetime',
            'actual_downtime_minutes' => 'integer',
            'requires_loto' => 'boolean',
            'loto_instructions_json' => 'array',
            'safety_permit_signed' => 'boolean',
            'loto_checklist_completed_json' => 'array',
            'scheduled_for' => 'datetime',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
            'verified_at' => 'datetime',
            'cancelled_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<EamAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(EamAsset::class, 'asset_id');
    }

    /**
     * @return BelongsTo<EamPreventivePlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(EamPreventivePlan::class, 'plan_id');
    }

    /**
     * @return HasMany<EamWorkOrderPart, $this>
     */
    public function parts(): HasMany
    {
        return $this->hasMany(EamWorkOrderPart::class, 'work_order_id');
    }

    public function totalCost(): float
    {
        return round($this->spare_parts_total_cost + $this->internal_labor_cost + $this->external_vendor_cost, 2);
    }
}
