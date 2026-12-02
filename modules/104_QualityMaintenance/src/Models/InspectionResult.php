<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Result of one characteristic of an inspection: snapshot of the plan item, the measured value or verdict, and the computed outcome (pass, warning_near_limit, fail).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $inspection_id
 * @property string|null $plan_item_id
 * @property string $characteristic_code
 * @property string $name
 * @property string $inspection_type
 * @property string|null $unit
 * @property string|null $nominal
 * @property string|null $lsl
 * @property string|null $usl
 * @property string $warning_margin_pct
 * @property string $severity
 * @property bool $is_mandatory
 * @property int|null $max_defects
 * @property int $sort_order
 * @property string|null $measured_value
 * @property int|null $defect_count
 * @property string|null $qualitative_result
 * @property string|null $outcome
 * @property string|null $instrument_id
 * @property Carbon|null $measured_at
 * @property string|null $notes
 */
final class InspectionResult extends BaseEnterpriseModel
{
    public const array Outcomes = ['pass', 'warning_near_limit', 'fail'];

    public const array QualitativeResults = ['pass', 'fail'];

    protected $table = 'qmc_inspection_results';

    protected function casts(): array
    {
        return [
            'nominal' => 'decimal:6',
            'lsl' => 'decimal:6',
            'usl' => 'decimal:6',
            'warning_margin_pct' => 'decimal:2',
            'is_mandatory' => 'boolean',
            'max_defects' => 'integer',
            'sort_order' => 'integer',
            'measured_value' => 'decimal:6',
            'defect_count' => 'integer',
            'measured_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Inspection, $this>
     */
    public function inspection(): BelongsTo
    {
        return $this->belongsTo(Inspection::class, 'inspection_id');
    }
}
