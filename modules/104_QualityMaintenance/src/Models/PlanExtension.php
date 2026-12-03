<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AssetManagement\Models\MaintenancePlan;

/**
 * Extension of a maintenance plan of the asset module: calendar recurrence, safety instructions, lockout/tagout, required skills and strategy.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $plan_id
 * @property string $recurrence_unit
 * @property int $recurrence_interval
 * @property string|null $safety_instructions
 * @property bool $loto_required
 * @property array<int, string>|null $required_skills
 * @property string $strategy
 */
final class PlanExtension extends BaseEnterpriseModel
{
    public const array RecurrenceUnits = ['daily', 'weekly', 'monthly', 'quarterly', 'yearly', 'custom'];

    public const array Strategies = ['preventive', 'predictive'];

    protected $table = 'qmc_plan_extensions';

    protected function casts(): array
    {
        return [
            'recurrence_interval' => 'integer',
            'loto_required' => 'boolean',
            'required_skills' => 'array',
        ];
    }

    /**
     * @return BelongsTo<MaintenancePlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(MaintenancePlan::class, 'plan_id');
    }
}
