<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Domain\Enums\PassportAuthority;
use Modules\EquineVertical\Domain\Enums\Sex;

/**
 * Equine dossier: identification (UELN, microchip, passport), DPA / NON-DPA status, FEI silhouette, compliance deadlines and feeding plan.
 *
 * @property string|null $owner_customer_id
 * @property string $name
 * @property Sex $sex
 * @property Carbon|null $birth_date
 * @property string|null $breed
 * @property string|null $coat_color
 * @property string $jurisdiction
 * @property string|null $ueln_code
 * @property string|null $microchip_code
 * @property string|null $passport_number
 * @property PassportAuthority|null $passport_authority
 * @property FoodChainStatus $food_chain_status
 * @property Carbon|null $food_chain_locked_at
 * @property array<string, mixed>|null $fei_silhouette_markings
 * @property list<array<string, mixed>>|null $passport_endorsements
 * @property Carbon|null $last_fei_flu_vaccination_date
 * @property Carbon|null $next_fei_flu_due_date
 * @property Carbon|null $last_ehv_vaccination_date
 * @property Carbon|null $next_ehv_due_date
 * @property Carbon|null $last_coggins_test_date
 * @property Carbon|null $next_coggins_due_date
 * @property Carbon|null $next_deworming_due_date
 * @property Carbon|null $next_dentistry_due_date
 * @property Carbon|null $next_farrier_due_date
 * @property string|null $stall_box_id
 * @property string|null $paddock_id
 * @property array<string, mixed>|null $feeding_plan
 * @property Carbon|null $antidoping_clearance_at
 * @property string|null $notes
 */
final class PatientDossier extends BaseEnterpriseModel
{
    protected $table = 'equine_patient_dossiers';

    protected function casts(): array
    {
        return [
            'sex' => Sex::class,
            'birth_date' => 'date:Y-m-d',
            'passport_authority' => PassportAuthority::class,
            'food_chain_status' => FoodChainStatus::class,
            'food_chain_locked_at' => 'datetime',
            'fei_silhouette_markings' => 'array',
            'passport_endorsements' => 'array',
            'last_fei_flu_vaccination_date' => 'date:Y-m-d',
            'next_fei_flu_due_date' => 'date:Y-m-d',
            'last_ehv_vaccination_date' => 'date:Y-m-d',
            'next_ehv_due_date' => 'date:Y-m-d',
            'last_coggins_test_date' => 'date:Y-m-d',
            'next_coggins_due_date' => 'date:Y-m-d',
            'next_deworming_due_date' => 'date:Y-m-d',
            'next_dentistry_due_date' => 'date:Y-m-d',
            'next_farrier_due_date' => 'date:Y-m-d',
            'feeding_plan' => 'array',
            'antidoping_clearance_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<CoOwnershipShare, $this>
     */
    public function shares(): HasMany
    {
        return $this->hasMany(CoOwnershipShare::class, 'equine_patient_dossier_id');
    }

    /**
     * @return HasMany<ClinicalVisit, $this>
     */
    public function visits(): HasMany
    {
        return $this->hasMany(ClinicalVisit::class, 'dossier_id');
    }

    /**
     * @return HasMany<MedicationAdministration, $this>
     */
    public function medications(): HasMany
    {
        return $this->hasMany(MedicationAdministration::class, 'dossier_id');
    }

    /**
     * @return HasMany<FarrierLog, $this>
     */
    public function farrierLogs(): HasMany
    {
        return $this->hasMany(FarrierLog::class, 'dossier_id');
    }

    /**
     * @return HasMany<ReproductionCycle, $this>
     */
    public function reproductionCycles(): HasMany
    {
        return $this->hasMany(ReproductionCycle::class, 'mare_dossier_id');
    }

    /**
     * @return HasMany<BillableExpense, $this>
     */
    public function expenses(): HasMany
    {
        return $this->hasMany(BillableExpense::class, 'dossier_id');
    }

    /**
     * @return BelongsTo<StableBox, $this>
     */
    public function box(): BelongsTo
    {
        return $this->belongsTo(StableBox::class, 'stall_box_id');
    }
}
