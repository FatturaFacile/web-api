<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\OpeningSource;
use Modules\StrategicFinancialPlanning\Domain\Enums\PlanStatus;

/**
 * Rolling multi-year financial plan (12 to 60 months) of a company, in one accounting regime (IT OIC or CH Swiss GAAP FER).
 *
 * @property string $name
 * @property string|null $description
 * @property Jurisdiction $jurisdiction
 * @property string $currency
 * @property string|null $fx_chf_eur
 * @property int $horizon_months
 * @property CarbonInterface $start_month
 * @property PlanStatus $status
 * @property OpeningSource $opening_source
 * @property CarbonInterface|null $opening_as_of
 * @property array<string, float|int|string|null>|null $opening_snapshot
 */
final class FinancialPlan extends BaseEnterpriseModel
{
    protected $table = 'financial_plans';

    protected function casts(): array
    {
        return [
            'jurisdiction' => Jurisdiction::class,
            'status' => PlanStatus::class,
            'opening_source' => OpeningSource::class,
            'start_month' => 'date',
            'opening_as_of' => 'date',
            'opening_snapshot' => 'array',
            'horizon_months' => 'integer',
            'fx_chf_eur' => 'decimal:6',
        ];
    }

    /** @return HasMany<FinancialScenario, $this> */
    public function scenarios(): HasMany
    {
        return $this->hasMany(FinancialScenario::class, 'plan_id')->orderBy('sort_order');
    }

    /** @return HasMany<PlanHeadcountLine, $this> */
    public function headcountLines(): HasMany
    {
        return $this->hasMany(PlanHeadcountLine::class, 'plan_id')->orderBy('start_month');
    }

    /** @return HasMany<PlanCapexItem, $this> */
    public function capexItems(): HasMany
    {
        return $this->hasMany(PlanCapexItem::class, 'plan_id')->orderBy('month');
    }

    /** @return HasMany<PlanDebtFacility, $this> */
    public function debtFacilities(): HasMany
    {
        return $this->hasMany(PlanDebtFacility::class, 'plan_id')->orderBy('start_month');
    }

    /** @return HasMany<CovenantThreshold, $this> */
    public function covenantThresholds(): HasMany
    {
        return $this->hasMany(CovenantThreshold::class, 'plan_id')->orderBy('code');
    }
}
