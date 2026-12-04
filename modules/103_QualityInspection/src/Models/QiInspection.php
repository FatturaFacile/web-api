<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * An execution of a control plan on a lot, a receipt, an operation or a shipment. While it is pending or failed it blocks the release
 * of what it covers; a conditional pass records the concession that allows the release.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $number
 * @property string $control_plan_id
 * @property int $plan_version
 * @property string $trigger_stage
 * @property string|null $source_type
 * @property string|null $source_id
 * @property string|null $source_reference
 * @property string|null $product_id
 * @property string|null $lot_id
 * @property string|null $lot_code
 * @property string|null $serial_number
 * @property string|null $supplier_id
 * @property string|null $customer_id
 * @property string|null $inspector_id
 * @property string $lot_quantity
 * @property int $sample_size
 * @property int|null $accept_number
 * @property int|null $reject_number
 * @property Carbon|null $inspected_at
 * @property string $status
 * @property string $result
 * @property string|null $concession_notes
 * @property string|null $conceded_by
 * @property bool $blocks_release
 * @property string|null $ncr_id
 * @property Carbon|null $completed_at
 */
final class QiInspection extends BaseEnterpriseModel
{
    protected $table = 'qi_inspections';

    protected function casts(): array
    {
        return [
            'plan_version' => 'integer',
            'sample_size' => 'integer',
            'accept_number' => 'integer',
            'reject_number' => 'integer',
            'inspected_at' => 'datetime',
            'completed_at' => 'datetime',
            'blocks_release' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<QiControlPlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(QiControlPlan::class, 'control_plan_id');
    }

    /**
     * @return HasMany<QiInspectionMeasurement, $this>
     */
    public function measurements(): HasMany
    {
        return $this->hasMany(QiInspectionMeasurement::class, 'inspection_id')->orderBy('sample_index');
    }

    /**
     * @return BelongsTo<QiNcr, $this>
     */
    public function ncr(): BelongsTo
    {
        return $this->belongsTo(QiNcr::class, 'ncr_id');
    }
}
