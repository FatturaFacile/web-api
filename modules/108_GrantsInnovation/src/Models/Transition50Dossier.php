<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\GrantsInnovation\Domain\Enums\DossierStatus;
use Modules\GrantsInnovation\Domain\Enums\EnergyTier;
use Modules\GrantsInnovation\Domain\Enums\GseStatus;
use Modules\GrantsInnovation\Domain\Enums\PvTier;

/**
 * Transizione 5.0 dossier of one asset: energy class, ENEA photovoltaic bonus, credit, GSE ex-ante / ex-post, interconnection, auditor certification.
 *
 * @property string $project_id
 * @property string|null $fixed_asset_id
 * @property string|null $iot_device_id
 * @property string $investment_amount
 * @property string $pv_investment_amount
 * @property string|null $energy_reduction_facility_pct
 * @property string|null $energy_reduction_process_pct
 * @property string|null $energy_savings_tep
 * @property EnergyTier $energy_reduction_tier
 * @property PvTier $pv_module_enea_registry_tier
 * @property string $pv_bonus_amount
 * @property string $calculated_tax_credit_rate
 * @property string $calculated_tax_credit_amount
 * @property string|null $gse_ex_ante_protocol
 * @property CarbonInterface|null $gse_ex_ante_date
 * @property GseStatus $gse_ex_ante_status
 * @property CarbonInterface|null $interconnection_date
 * @property bool $interconnection_verified
 * @property string|null $gse_ex_post_protocol
 * @property CarbonInterface|null $gse_ex_post_date
 * @property GseStatus $gse_ex_post_status
 * @property string|null $auditor_certification_ref
 * @property CarbonInterface|null $auditor_certification_date
 * @property bool $auditor_certified
 * @property array<string, mixed>|null $compliance_pillars_state
 * @property DossierStatus $status
 * @property CarbonInterface|null $closed_at
 */
final class Transition50Dossier extends BaseEnterpriseModel
{
    protected $table = 'grants_transition50_dossiers';

    protected function casts(): array
    {
        return [
            'energy_reduction_tier' => EnergyTier::class,
            'pv_module_enea_registry_tier' => PvTier::class,
            'gse_ex_ante_status' => GseStatus::class,
            'gse_ex_post_status' => GseStatus::class,
            'status' => DossierStatus::class,
            'investment_amount' => 'decimal:2',
            'pv_investment_amount' => 'decimal:2',
            'pv_bonus_amount' => 'decimal:2',
            'calculated_tax_credit_rate' => 'decimal:4',
            'calculated_tax_credit_amount' => 'decimal:2',
            'energy_reduction_facility_pct' => 'decimal:2',
            'energy_reduction_process_pct' => 'decimal:2',
            'energy_savings_tep' => 'decimal:3',
            'gse_ex_ante_date' => 'date',
            'gse_ex_post_date' => 'date',
            'interconnection_date' => 'date',
            'auditor_certification_date' => 'date',
            'interconnection_verified' => 'boolean',
            'auditor_certified' => 'boolean',
            'compliance_pillars_state' => 'array',
            'closed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<InnovationProject, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(InnovationProject::class, 'project_id');
    }

    /** @return HasMany<DeferredIncomeSchedule, $this> */
    public function deferredSchedules(): HasMany
    {
        return $this->hasMany(DeferredIncomeSchedule::class, 'dossier_id');
    }

    /** @return HasMany<F24CreditCeiling, $this> */
    public function ceilings(): HasMany
    {
        return $this->hasMany(F24CreditCeiling::class, 'dossier_id');
    }
}
