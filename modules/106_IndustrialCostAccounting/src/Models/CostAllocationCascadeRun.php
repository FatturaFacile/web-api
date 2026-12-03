<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Enums\AllocationMethod;
use Modules\IndustrialCostAccounting\Domain\Enums\RunStatus;

/**
 * Monthly allocation run of the secondary costs with its full audit trail (waterfall or reciprocal matrix) and analytical postings.
 *
 * @property string|null $executed_by
 * @property AccountingStandard $accounting_standard
 * @property AllocationMethod $allocation_method
 * @property RunStatus $status
 * @property int $period_year
 * @property int $period_month
 * @property array<mixed>|null $step_down_allocations_json
 * @property array<mixed>|null $kalkulatorische_adjustments_json
 * @property array<mixed>|null $analytical_journal_entries_json
 * @property array<mixed>|null $hours_input_json
 * @property CarbonInterface|null $closed_at
 * @property Collection<int, CostCenterPeriodResult> $results
 */
final class CostAllocationCascadeRun extends BaseEnterpriseModel
{
    protected $table = 'cost_allocation_cascade_runs';

    protected function casts(): array
    {
        return [
            'accounting_standard' => AccountingStandard::class,
            'allocation_method' => AllocationMethod::class,
            'status' => RunStatus::class,
            'period_year' => 'integer',
            'period_month' => 'integer',
            'step_down_allocations_json' => 'array',
            'kalkulatorische_adjustments_json' => 'array',
            'analytical_journal_entries_json' => 'array',
            'hours_input_json' => 'array',
            'closed_at' => 'datetime',
        ];
    }

    /** @return HasMany<CostCenterPeriodResult, $this> */
    public function results(): HasMany
    {
        return $this->hasMany(CostCenterPeriodResult::class, 'run_id');
    }
}
