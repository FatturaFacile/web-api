<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NutritionPractice\Domain\Enums\FoodCategory;
use Modules\NutritionPractice\Domain\Enums\MealSlot;
use Modules\NutritionPractice\Http\Requests\Concerns\NutritionRules;

/**
 * Create or change a weekly meal plan with its items (day 1 = Monday ... 7 = Sunday). A food of the reference table fills the name, the category and the
 * nutrients; without it the name, the category and the energy are required.
 */
final class SaveMealPlanRequest extends FormRequest
{
    use NutritionRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'title' => [$required, 'string', 'max:160'],
            'start_date' => [$required, 'date'],
            'end_date' => ['nullable', 'date', 'after_or_equal:start_date'],
            'daily_kcal_target' => ['nullable', 'integer', 'min:500', 'max:8000'],
            'macros_target' => ['nullable', 'array'],
            'macros_target.proteins_pct' => ['required_with:macros_target', 'numeric', 'min:0', 'max:100'],
            'macros_target.carbs_pct' => ['required_with:macros_target', 'numeric', 'min:0', 'max:100'],
            'macros_target.fats_pct' => ['required_with:macros_target', 'numeric', 'min:0', 'max:100'],
            'hydration_target_ml' => ['nullable', 'integer', 'min:0', 'max:10000'],
            'daily_water_reminder_interval_min' => ['nullable', 'integer', 'min:15', 'max:480'],
            'items' => ['sometimes', 'array', 'max:400'],
            'items.*.day_of_week' => ['required', 'integer', 'min:1', 'max:7'],
            'items.*.meal_slot' => ['required', Rule::enum(MealSlot::class)],
            'items.*.food_reference_id' => ['nullable', 'uuid', $this->foodReference()],
            'items.*.food_name' => ['required_without:items.*.food_reference_id', 'nullable', 'string', 'max:160'],
            'items.*.food_category' => ['required_without:items.*.food_reference_id', 'nullable', Rule::enum(FoodCategory::class)],
            'items.*.quantity_grams' => ['required', 'numeric', 'min:0.1', 'max:5000'],
            'items.*.kcal' => ['required_without:items.*.food_reference_id', 'nullable', 'numeric', 'min:0', 'max:5000'],
            'items.*.proteins_g' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'items.*.carbs_g' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'items.*.fats_g' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'items.*.fiber_g' => ['nullable', 'numeric', 'min:0', 'max:500'],
            'items.*.preparation_notes' => ['nullable', 'string', 'max:2000'],
            'items.*.allowed_substitutions' => ['nullable', 'array', 'max:10'],
            'items.*.allowed_substitutions.*.food_reference_id' => ['nullable', 'uuid', $this->foodReference()],
            'items.*.allowed_substitutions.*.food_name' => ['required_without:items.*.allowed_substitutions.*.food_reference_id', 'nullable', 'string', 'max:160'],
            'items.*.allowed_substitutions.*.basis' => ['nullable', Rule::in(['kcal', 'macro'])],
            'items.*.allowed_substitutions.*.grams' => ['required_without:items.*.allowed_substitutions.*.food_reference_id', 'nullable', 'numeric', 'min:0.1', 'max:5000'],
            'items.*.allowed_substitutions.*.factor' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
