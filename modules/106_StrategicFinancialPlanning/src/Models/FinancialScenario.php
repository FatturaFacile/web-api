<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;

/**
 * Scenario of a plan: a preset (base, optimistic, stress) or a custom CFO scenario, with its drivers and revenue mix.
 *
 * @property string $plan_id
 * @property ScenarioKind $kind
 * @property string|null $name
 * @property int $sort_order
 * @property list<array<string, mixed>>|null $revenue_mix
 */
final class FinancialScenario extends BaseEnterpriseModel
{
    protected $table = 'financial_scenarios';

    protected function casts(): array
    {
        return ['kind' => ScenarioKind::class, 'revenue_mix' => 'array', 'sort_order' => 'integer'];
    }

    /** @return BelongsTo<FinancialPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(FinancialPlan::class, 'plan_id');
    }

    /** @return HasMany<ScenarioAssumption, $this> */
    public function assumptions(): HasMany
    {
        return $this->hasMany(ScenarioAssumption::class, 'scenario_id')->orderBy('driver_key')->orderBy('month_from');
    }

    /** @return HasMany<ProjectedStatementMonthly, $this> */
    public function statements(): HasMany
    {
        return $this->hasMany(ProjectedStatementMonthly::class, 'scenario_id')->orderBy('month_index');
    }

    /** @return HasMany<SolvencyAssessment, $this> */
    public function assessments(): HasMany
    {
        return $this->hasMany(SolvencyAssessment::class, 'scenario_id')->orderBy('code');
    }
}
