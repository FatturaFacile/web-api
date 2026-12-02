<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\AssetManagement\Models\FixedAsset;

/**
 * A reading of a condition monitoring parameter with its evaluated status.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $asset_id
 * @property string $rule_id
 * @property string $value
 * @property Carbon $read_at
 * @property string $status
 * @property string|null $work_order_id
 * @property string $source
 */
final class ConditionReading extends BaseEnterpriseModel
{
    public const array Statuses = ['normal', 'warning', 'critical'];

    protected $table = 'qmc_condition_readings';

    protected function casts(): array
    {
        return [
            'value' => 'decimal:6',
            'read_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<ConditionRule, $this>
     */
    public function rule(): BelongsTo
    {
        return $this->belongsTo(ConditionRule::class, 'rule_id');
    }

    /**
     * @return BelongsTo<FixedAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(FixedAsset::class, 'asset_id');
    }
}
