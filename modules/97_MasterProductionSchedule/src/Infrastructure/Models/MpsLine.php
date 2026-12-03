<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A released MPS receipt: the independent demand of one item that MRP I and II (Mod 063) reads through its master schedule
 * gateway (`mps_lines`: id, tenant_id, mfg_item_id, due_date, quantity).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $mfg_item_id
 * @property Carbon $due_date
 * @property string $quantity
 * @property string $mps_planning_horizon_id
 * @property string $mps_item_schedule_id
 * @property string $mps_time_bucket_id
 * @property Carbon $released_at
 * @property string|null $released_by
 */
final class MpsLine extends BaseEnterpriseModel
{
    protected $table = 'mps_lines';

    protected function casts(): array
    {
        return ['due_date' => 'date', 'quantity' => 'decimal:4', 'released_at' => 'datetime'];
    }
}
