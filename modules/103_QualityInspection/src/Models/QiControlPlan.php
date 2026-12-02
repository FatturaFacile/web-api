<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A versioned quality control plan: which product (or product category) is checked at which stage of the flow, how many units are
 * sampled and which parameters are verified.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $code
 * @property string $name
 * @property int $version
 * @property string|null $product_id
 * @property string|null $product_category_id
 * @property string $trigger_stage
 * @property string $sampling_method
 * @property int|null $sampling_every_n
 * @property string|null $aql
 * @property string $inspection_level
 * @property bool $is_active
 * @property bool $is_mandatory
 * @property string|null $instructions
 * @property Carbon|null $created_at
 */
final class QiControlPlan extends BaseEnterpriseModel
{
    protected $table = 'qi_control_plans';

    protected function casts(): array
    {
        return ['version' => 'integer', 'sampling_every_n' => 'integer', 'is_active' => 'boolean', 'is_mandatory' => 'boolean'];
    }

    /**
     * @return HasMany<QiCheckParameter, $this>
     */
    public function parameters(): HasMany
    {
        return $this->hasMany(QiCheckParameter::class, 'control_plan_id')->orderBy('sequence');
    }
}
