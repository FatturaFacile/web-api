<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Configurable bank covenant of a plan (DSCR, PFN / EBITDA, PFN / equity, minimum liquidity).
 *
 * @property string $plan_id
 * @property string $code
 * @property string $comparator
 * @property string $threshold
 * @property string $warning_margin
 * @property bool $is_active
 */
final class CovenantThreshold extends BaseEnterpriseModel
{
    protected $table = 'covenant_thresholds';

    protected function casts(): array
    {
        return ['threshold' => 'decimal:4', 'warning_margin' => 'decimal:4', 'is_active' => 'boolean'];
    }

    /** @return BelongsTo<FinancialPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(FinancialPlan::class, 'plan_id');
    }
}
