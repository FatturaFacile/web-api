<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A pick list of a wave: the whole wave, one cluster or batch list, or the share of one zone (with its hand-off order).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $picking_wave_id
 * @property string $warehouse_id
 * @property string|null $zone_id
 * @property int $handoff_sequence
 * @property string|null $assigned_user_id
 * @property string $status
 * @property int $total_lines
 * @property string $estimated_walk_distance_meters
 * @property Carbon|null $started_at
 * @property Carbon|null $completed_at
 */
final class PickingTask extends BaseEnterpriseModel
{
    public const string Pending = 'pending';

    public const string InProgress = 'in_progress';

    public const string Completed = 'completed';

    public const string Cancelled = 'cancelled';

    protected $table = 'picking_tasks';

    protected function casts(): array
    {
        return [
            'handoff_sequence' => 'integer',
            'total_lines' => 'integer',
            'estimated_walk_distance_meters' => 'decimal:2',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<PickingWave, $this>
     */
    public function wave(): BelongsTo
    {
        return $this->belongsTo(PickingWave::class, 'picking_wave_id');
    }

    /**
     * @return HasMany<PickingTaskLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(PickingTaskLine::class, 'picking_task_id')->orderBy('route_sequence');
    }
}
