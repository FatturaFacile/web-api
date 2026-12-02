<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Rough-cut capacity load of one work centre in one bucket of a horizon, rebuilt by every recalculation.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $mps_planning_horizon_id
 * @property string $work_center_id
 * @property string $work_center_name
 * @property Carbon $period_start
 * @property Carbon $period_end
 * @property string $available_hours
 * @property string $required_hours
 * @property string $load_pct
 * @property bool $is_overloaded
 */
final class MpsRccpLoad extends BaseEnterpriseModel
{
    protected $table = 'mps_rccp_loads';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'available_hours' => 'decimal:4',
            'required_hours' => 'decimal:4',
            'load_pct' => 'decimal:2',
            'is_overloaded' => 'boolean',
        ];
    }
}
