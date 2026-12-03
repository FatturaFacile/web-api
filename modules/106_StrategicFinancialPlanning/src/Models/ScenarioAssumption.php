<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Value of a driver for a scenario: global (no month range) or an override for a range of plan months.
 *
 * @property string $scenario_id
 * @property string $driver_key
 * @property string $value
 * @property int|null $month_from
 * @property int|null $month_to
 */
final class ScenarioAssumption extends BaseEnterpriseModel
{
    protected $table = 'scenario_assumptions';

    protected function casts(): array
    {
        return ['value' => 'decimal:4', 'month_from' => 'integer', 'month_to' => 'integer'];
    }

    /** @return BelongsTo<FinancialScenario, $this> */
    public function scenario(): BelongsTo
    {
        return $this->belongsTo(FinancialScenario::class, 'scenario_id');
    }
}
