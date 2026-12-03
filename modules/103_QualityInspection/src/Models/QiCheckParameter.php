<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One verified characteristic of a control plan. Quantitative parameters carry nominal value, lower (LSL) and upper (USL) limit.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $control_plan_id
 * @property int $sequence
 * @property string $name
 * @property string $check_type
 * @property string|null $nominal_value
 * @property string|null $lower_limit
 * @property string|null $upper_limit
 * @property string|null $unit
 * @property bool $is_critical
 * @property string|null $instrument_type
 */
final class QiCheckParameter extends BaseEnterpriseModel
{
    protected $table = 'qi_check_parameters';

    protected function casts(): array
    {
        return ['sequence' => 'integer', 'is_critical' => 'boolean'];
    }

    /**
     * @return BelongsTo<QiControlPlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(QiControlPlan::class, 'control_plan_id');
    }

    public function lowerLimit(): ?float
    {
        return $this->lower_limit === null ? null : (float) $this->lower_limit;
    }

    public function upperLimit(): ?float
    {
        return $this->upper_limit === null ? null : (float) $this->upper_limit;
    }
}
