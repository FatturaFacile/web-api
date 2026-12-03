<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * An inspection executed from a plan revision on a lot, serial or production order. The result rows hold a snapshot of the plan characteristics.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $number
 * @property string $plan_id
 * @property int $plan_revision
 * @property string $type
 * @property string $status
 * @property string|null $computed_status
 * @property string|null $lot_number
 * @property string|null $serial_number
 * @property string|null $reference_type
 * @property string|null $reference_id
 * @property string|null $reference_label
 * @property string|null $inspector_id
 * @property string|null $instrument_id
 * @property Carbon|null $inspected_at
 * @property string|null $quantity_inspected
 * @property string $quantity_rejected
 * @property string|null $disposition_notes
 * @property string|null $overridden_by
 * @property bool $auto_ncr
 * @property string|null $ncr_id
 * @property Carbon|null $completed_at
 * @property string|null $completed_by
 */
final class Inspection extends BaseEnterpriseModel
{
    public const array Statuses = ['pending', 'in_progress', 'passed', 'conditionally_approved', 'rejected'];

    public const array FinalStatuses = ['passed', 'conditionally_approved', 'rejected'];

    public const array ReferenceTypes = ['supplier', 'customer', 'production_order', 'purchase_receipt', 'other'];

    protected $table = 'qmc_inspections';

    protected function casts(): array
    {
        return [
            'plan_revision' => 'integer',
            'quantity_inspected' => 'decimal:6',
            'quantity_rejected' => 'decimal:6',
            'inspected_at' => 'datetime',
            'completed_at' => 'datetime',
            'auto_ncr' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<InspectionPlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(InspectionPlan::class, 'plan_id');
    }

    /**
     * @return HasMany<InspectionResult, $this>
     */
    public function results(): HasMany
    {
        return $this->hasMany(InspectionResult::class, 'inspection_id')->orderBy('sort_order')->orderBy('characteristic_code');
    }
}
