<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;

/**
 * New debt or leasing facility of the plan.
 *
 * @property string $plan_id
 * @property string $name
 * @property string $principal
 * @property int $start_month
 * @property int $duration_months
 * @property AmortizationType $amortization
 * @property RateBenchmark $benchmark
 * @property string $fixed_rate_pct
 * @property string $spread_bps
 */
final class PlanDebtFacility extends BaseEnterpriseModel
{
    protected $table = 'plan_debt_facilities';

    protected function casts(): array
    {
        return [
            'principal' => 'decimal:2', 'start_month' => 'integer', 'duration_months' => 'integer', 'amortization' => AmortizationType::class,
            'benchmark' => RateBenchmark::class, 'fixed_rate_pct' => 'decimal:4', 'spread_bps' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<FinancialPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(FinancialPlan::class, 'plan_id');
    }
}
