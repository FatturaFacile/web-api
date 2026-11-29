<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NutritionPractice\Domain\Enums\AdherenceStatus;
use Modules\NutritionPractice\Domain\Enums\MealSlot;

/**
 * The patient app logs a meal: adherence, foods, water, hunger and satiety, mood and up to a few photos (multipart).
 */
final class LogDiaryRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'logged_at' => ['nullable', 'date', 'before_or_equal:now'],
            'meal_slot' => ['required', Rule::enum(MealSlot::class)],
            'adherence_status' => ['nullable', Rule::enum(AdherenceStatus::class)],
            'actual_foods' => ['nullable', 'array', 'max:40'],
            'actual_foods.*.name' => ['required', 'string', 'max:160'],
            'actual_foods.*.grams' => ['nullable', 'numeric', 'min:0', 'max:5000'],
            'actual_foods.*.kcal' => ['nullable', 'numeric', 'min:0', 'max:5000'],
            'estimated_kcal' => ['nullable', 'integer', 'min:0', 'max:10000'],
            'water_intake_ml' => ['nullable', 'integer', 'min:0', 'max:10000'],
            'hunger_level_1_5' => ['nullable', 'integer', 'min:1', 'max:5'],
            'satiety_level_1_5' => ['nullable', 'integer', 'min:1', 'max:5'],
            'mood_energy_tag' => ['nullable', 'string', 'max:40'],
            'patient_comment' => ['nullable', 'string', 'max:2000'],
            'photos' => ['nullable', 'array', 'max:'.(int) config('nutrition_practice.diary.max_photos')],
            'photos.*' => ['image', 'max:'.(int) config('nutrition_practice.diary.max_photo_kb')],
        ];
    }
}
