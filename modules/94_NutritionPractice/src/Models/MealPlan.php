<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\NutritionPractice\Domain\Enums\PlanStatus;

/**
 * Weekly structured diet plan; publishing it to the patient app bumps the sync version.
 *
 * @property string $nutrition_record_id
 * @property string $title
 * @property CarbonInterface $start_date
 * @property CarbonInterface|null $end_date
 * @property int|null $daily_kcal_target
 * @property array<string, float>|null $macros_target
 * @property int|null $hydration_target_ml
 * @property int|null $daily_water_reminder_interval_min
 * @property CarbonInterface|null $published_to_app_at
 * @property int $app_sync_version
 * @property PlanStatus $status
 */
final class MealPlan extends BaseEnterpriseModel
{
    protected $table = 'meal_plans';

    protected function casts(): array
    {
        return [
            'status' => PlanStatus::class,
            'start_date' => 'date',
            'end_date' => 'date',
            'published_to_app_at' => 'datetime',
            'macros_target' => 'array',
        ];
    }

    /** @return BelongsTo<NutritionRecord, $this> */
    public function record(): BelongsTo
    {
        return $this->belongsTo(NutritionRecord::class, 'nutrition_record_id');
    }

    /** @return HasMany<MealPlanItem, $this> */
    public function items(): HasMany
    {
        return $this->hasMany(MealPlanItem::class, 'meal_plan_id')->orderBy('day_of_week')->orderBy('sort_order');
    }

    /** @return HasOne<ShoppingList, $this> */
    public function shoppingList(): HasOne
    {
        return $this->hasOne(ShoppingList::class, 'meal_plan_id');
    }
}
