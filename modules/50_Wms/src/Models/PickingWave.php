<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;

/**
 * A picking wave: a set of sales orders picked together with one strategy (wave, batch, cluster or zone), with the
 * routed pick tasks, the walking distance of the optimized route against the order-by-order baseline and the
 * hand-off to packing.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string $wave_number
 * @property string|null $rule_id
 * @property string $strategy
 * @property string $status
 * @property string|null $carrier_id
 * @property string|null $cart_id
 * @property string|null $staging_bin_id
 * @property Carbon|null $cutoff_at
 * @property Carbon|null $planned_start_at
 * @property Carbon|null $released_at
 * @property Carbon|null $started_at
 * @property Carbon|null $completed_at
 * @property int $total_orders
 * @property int $total_lines
 * @property string $total_units
 * @property string $total_weight_kg
 * @property string $estimated_walk_distance_meters
 * @property string $baseline_walk_distance_meters
 * @property string $distance_saved_percent
 * @property string|null $assigned_user_id
 * @property string|null $created_by
 * @property string|null $notes
 */
final class PickingWave extends BaseEnterpriseModel
{
    protected $table = 'picking_waves';

    protected function casts(): array
    {
        return [
            'cutoff_at' => 'datetime',
            'planned_start_at' => 'datetime',
            'released_at' => 'datetime',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
            'total_orders' => 'integer',
            'total_lines' => 'integer',
            'total_units' => 'decimal:4',
            'total_weight_kg' => 'decimal:3',
            'estimated_walk_distance_meters' => 'decimal:2',
            'baseline_walk_distance_meters' => 'decimal:2',
            'distance_saved_percent' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }

    /**
     * @return BelongsTo<PickingWaveRule, $this>
     */
    public function rule(): BelongsTo
    {
        return $this->belongsTo(PickingWaveRule::class, 'rule_id');
    }

    /**
     * @return BelongsTo<PickingCart, $this>
     */
    public function cart(): BelongsTo
    {
        return $this->belongsTo(PickingCart::class, 'cart_id');
    }

    /**
     * @return HasMany<PickingWaveOrder, $this>
     */
    public function orders(): HasMany
    {
        return $this->hasMany(PickingWaveOrder::class, 'picking_wave_id')->orderBy('sequence_no');
    }

    /**
     * @return HasMany<PickingTask, $this>
     */
    public function tasks(): HasMany
    {
        return $this->hasMany(PickingTask::class, 'picking_wave_id')->orderBy('handoff_sequence');
    }

    /**
     * @return HasMany<PickingTaskLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(PickingTaskLine::class, 'picking_wave_id');
    }
}
