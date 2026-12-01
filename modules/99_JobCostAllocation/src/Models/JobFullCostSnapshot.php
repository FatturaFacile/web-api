<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Monthly record of the three level margins of a job order, standard against actual, written when a run is consolidated. Columns std_* and act_* hold revenue,
 * direct materials, direct labor, subcontracting, indirect labor, industrial overhead and general admin, and the first, second and third margin.
 * Only the reversal stamp changes after the snapshot is written.
 *
 * @property string $run_id
 * @property string $project_id
 * @property string|null $project_number
 * @property string|null $project_name
 * @property string|null $customer_id
 * @property string|null $project_manager_id
 * @property string|null $project_status
 * @property int $period_year
 * @property int $period_month
 * @property CarbonInterface $period_end
 * @property bool $wip_eligible
 * @property string|null $wip_framework
 * @property string $wip_valuation
 * @property CarbonInterface|null $reversed_at
 */
final class JobFullCostSnapshot extends BaseEnterpriseModel
{
    protected $table = 'job_full_cost_snapshots';

    public const array Lines = ['revenue', 'direct_materials', 'direct_labor', 'subcontracting', 'indirect_labor', 'industrial_overhead', 'general_admin', 'first_margin', 'second_margin', 'third_margin'];

    /** @return BelongsTo<JobCostAllocationRun, $this> */
    public function run(): BelongsTo
    {
        return $this->belongsTo(JobCostAllocationRun::class, 'run_id');
    }

    protected function casts(): array
    {
        $casts = [
            'period_year' => 'integer',
            'period_month' => 'integer',
            'period_end' => 'date',
            'progress_percentage' => 'decimal:4',
            'wip_eligible' => 'boolean',
            'wip_valuation' => 'decimal:2',
            'reversed_at' => 'datetime',
        ];

        foreach (['std', 'act'] as $basis) {
            foreach (self::Lines as $line) {
                $casts[$basis.'_'.$line] = 'decimal:2';
            }
        }

        return $casts;
    }
}
