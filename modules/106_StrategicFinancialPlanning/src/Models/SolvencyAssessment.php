<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Persisted result of a covenant or statutory early warning check of a scenario.
 *
 * @property string $scenario_id
 * @property string $code
 * @property string $assessment_group
 * @property string $status
 * @property string|null $worst_value
 * @property string|null $threshold
 * @property int|null $first_warning_month
 * @property int|null $first_breach_month
 * @property array<string, mixed>|null $details
 * @property CarbonInterface|null $evaluated_at
 */
final class SolvencyAssessment extends BaseEnterpriseModel
{
    protected $table = 'solvency_assessments';

    protected function casts(): array
    {
        return [
            'worst_value' => 'decimal:4', 'threshold' => 'decimal:4', 'first_warning_month' => 'integer', 'first_breach_month' => 'integer',
            'details' => 'array', 'evaluated_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<FinancialScenario, $this> */
    public function scenario(): BelongsTo
    {
        return $this->belongsTo(FinancialScenario::class, 'scenario_id');
    }
}
