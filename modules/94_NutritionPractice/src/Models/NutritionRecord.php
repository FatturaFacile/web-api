<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\NutritionPractice\Domain\Enums\BiologicalSex;
use Modules\NutritionPractice\Domain\Enums\PackageStatus;
use Modules\NutritionPractice\Domain\Enums\PhysiologicalState;
use Modules\NutritionPractice\Domain\Enums\PractitionerCategory;
use Modules\NutritionPractice\Domain\Enums\RecordStatus;

/**
 * Clinical and nutritional profile of a patient. The clinical notes are encrypted at rest.
 *
 * @property string|null $patient_user_id
 * @property string $record_code
 * @property string $patient_name
 * @property string|null $customer_id
 * @property BiologicalSex $biological_sex
 * @property CarbonInterface $birth_date
 * @property string $height_cm
 * @property string $activity_level_pal
 * @property string|null $clinical_notes
 * @property list<string>|null $allergies_intolerances
 * @property list<string>|null $pathological_conditions
 * @property PhysiologicalState $physiological_state
 * @property string|null $target_weight_kg
 * @property int|null $target_kcal
 * @property array<string, float>|null $macro_split_target
 * @property PractitionerCategory $practitioner_category
 * @property string|null $professional_register_number
 * @property CarbonInterface|null $informed_consent_at
 * @property string|null $privacy_policy_version
 * @property bool $sistema_ts_opt_out
 * @property RecordStatus $status
 */
final class NutritionRecord extends BaseEnterpriseModel
{
    protected $table = 'nutrition_records';

    protected function casts(): array
    {
        return [
            'biological_sex' => BiologicalSex::class,
            'physiological_state' => PhysiologicalState::class,
            'practitioner_category' => PractitionerCategory::class,
            'status' => RecordStatus::class,
            'birth_date' => 'date',
            'informed_consent_at' => 'datetime',
            'sistema_ts_opt_out' => 'boolean',
            'clinical_notes' => 'encrypted',
            'allergies_intolerances' => 'array',
            'pathological_conditions' => 'array',
            'macro_split_target' => 'array',
            'height_cm' => 'decimal:1',
            'activity_level_pal' => 'decimal:2',
            'target_weight_kg' => 'decimal:1',
            'target_kcal' => 'integer',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return HasOne<CarePackage, $this> */
    public function activePackage(): HasOne
    {
        return $this->hasOne(CarePackage::class, 'nutrition_record_id')->ofMany(['created_at' => 'max'], static fn ($query) => $query->where('status', PackageStatus::ACTIVE->value));
    }

    /** @return HasOne<BiaMeasurement, $this> */
    public function latestMeasurement(): HasOne
    {
        return $this->hasOne(BiaMeasurement::class, 'nutrition_record_id')->ofMany(['measured_at' => 'max']);
    }

    /** @return HasMany<CarePackage, $this> */
    public function carePackages(): HasMany
    {
        return $this->hasMany(CarePackage::class, 'nutrition_record_id');
    }

    /** @return HasMany<BiaMeasurement, $this> */
    public function measurements(): HasMany
    {
        return $this->hasMany(BiaMeasurement::class, 'nutrition_record_id');
    }

    /** @return HasMany<MealPlan, $this> */
    public function mealPlans(): HasMany
    {
        return $this->hasMany(MealPlan::class, 'nutrition_record_id');
    }

    /** @return HasMany<FoodDiaryEntry, $this> */
    public function diaryEntries(): HasMany
    {
        return $this->hasMany(FoodDiaryEntry::class, 'nutrition_record_id');
    }

    /** @return HasMany<BillingDocument, $this> */
    public function billingDocuments(): HasMany
    {
        return $this->hasMany(BillingDocument::class, 'nutrition_record_id');
    }
}
