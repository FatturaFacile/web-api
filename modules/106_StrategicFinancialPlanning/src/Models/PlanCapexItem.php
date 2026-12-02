<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Scheduled capital expenditure with its straight line depreciation.
 *
 * @property string $plan_id
 * @property string $category
 * @property string $amount
 * @property int $month
 * @property int $useful_life_months
 * @property int $depreciation_start_month
 */
final class PlanCapexItem extends BaseEnterpriseModel
{
    protected $table = 'plan_capex_items';

    protected function casts(): array
    {
        return ['amount' => 'decimal:2', 'month' => 'integer', 'useful_life_months' => 'integer', 'depreciation_start_month' => 'integer'];
    }

    /** @return BelongsTo<FinancialPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(FinancialPlan::class, 'plan_id');
    }
}
