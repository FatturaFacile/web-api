<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\AssetManagement\Models\FixedAsset;

/**
 * Condition monitoring rule of an asset: a parameter with a warning and a critical threshold; a critical reading can open a predictive work order.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $asset_id
 * @property string $name
 * @property string $parameter_code
 * @property string|null $unit
 * @property string $direction
 * @property string $warning_threshold
 * @property string $critical_threshold
 * @property string|null $plan_id
 * @property bool $auto_work_order
 * @property int $cooldown_hours
 * @property bool $is_active
 * @property Carbon|null $last_triggered_at
 */
final class ConditionRule extends BaseEnterpriseModel
{
    public const array Directions = ['above', 'below'];

    protected $table = 'qmc_condition_rules';

    protected function casts(): array
    {
        return [
            'warning_threshold' => 'decimal:6',
            'critical_threshold' => 'decimal:6',
            'auto_work_order' => 'boolean',
            'cooldown_hours' => 'integer',
            'is_active' => 'boolean',
            'last_triggered_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<FixedAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(FixedAsset::class, 'asset_id');
    }

    /**
     * @return HasMany<ConditionReading, $this>
     */
    public function readings(): HasMany
    {
        return $this->hasMany(ConditionReading::class, 'rule_id')->orderByDesc('read_at');
    }
}
