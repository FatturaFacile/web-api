<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One characteristic of an inspection plan (quantitative with tolerance limits, qualitative pass/fail or attribute with a defect allowance).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $plan_id
 * @property string $characteristic_code
 * @property string $name
 * @property string $inspection_type
 * @property string|null $unit
 * @property string|null $nominal
 * @property string|null $lsl
 * @property string|null $usl
 * @property string $warning_margin_pct
 * @property string $severity
 * @property string|null $instrument_type
 * @property bool $is_mandatory
 * @property int $sort_order
 * @property int|null $max_defects
 * @property string|null $notes
 */
final class InspectionPlanItem extends BaseEnterpriseModel
{
    public const array Types = ['quantitative', 'qualitative', 'attribute'];

    public const array Severities = ['minor', 'major', 'critical'];

    protected $table = 'qmc_inspection_plan_items';

    protected function casts(): array
    {
        return [
            'nominal' => 'decimal:6',
            'lsl' => 'decimal:6',
            'usl' => 'decimal:6',
            'warning_margin_pct' => 'decimal:2',
            'is_mandatory' => 'boolean',
            'sort_order' => 'integer',
            'max_defects' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<InspectionPlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(InspectionPlan::class, 'plan_id');
    }
}
