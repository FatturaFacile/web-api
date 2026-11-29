<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NutritionPractice\Domain\Enums\AdherenceStatus;
use Modules\NutritionPractice\Domain\Enums\MealSlot;

/**
 * Meal logged by the patient (adherence, water, hunger and satiety, photos) and the feedback of the practitioner.
 *
 * @property string $nutrition_record_id
 * @property string|null $meal_plan_id
 * @property CarbonInterface $logged_at
 * @property MealSlot $meal_slot
 * @property AdherenceStatus $adherence_status
 * @property list<array<string, mixed>>|null $actual_foods
 * @property int|null $estimated_kcal
 * @property int $water_intake_ml
 * @property int|null $hunger_level_1_5
 * @property int|null $satiety_level_1_5
 * @property string|null $mood_energy_tag
 * @property list<string>|null $photo_storage_paths
 * @property string|null $patient_comment
 * @property string|null $practitioner_feedback
 * @property CarbonInterface|null $reviewed_at
 */
final class FoodDiaryEntry extends BaseEnterpriseModel
{
    protected $table = 'patient_food_diaries';

    protected function casts(): array
    {
        return [
            'meal_slot' => MealSlot::class,
            'adherence_status' => AdherenceStatus::class,
            'logged_at' => 'datetime',
            'reviewed_at' => 'datetime',
            'actual_foods' => 'array',
            'photo_storage_paths' => 'array',
        ];
    }

    /** @return BelongsTo<NutritionRecord, $this> */
    public function record(): BelongsTo
    {
        return $this->belongsTo(NutritionRecord::class, 'nutrition_record_id');
    }

    /** @return BelongsTo<MealPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(MealPlan::class, 'meal_plan_id');
    }
}
