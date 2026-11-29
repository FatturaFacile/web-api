<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NutritionPractice\Http\Requests\Concerns\NutritionRules;

/**
 * Preview of the isocaloric substitution of a planned item with a food of the reference table (nothing is saved). The planned item is described by its
 * quantity and nutrients, or by its own reference food.
 */
final class SubstitutionPreviewRequest extends FormRequest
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
        return [
            'candidate_food_reference_id' => ['required', 'uuid', $this->foodReference()],
            'basis' => ['nullable', Rule::in(['kcal', 'macro'])],
            'food_reference_id' => ['nullable', 'uuid', $this->foodReference()],
            'quantity_grams' => ['required', 'numeric', 'min:0.1', 'max:5000'],
            'kcal' => ['required_without:food_reference_id', 'nullable', 'numeric', 'min:0', 'max:5000'],
            'proteins_g' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'carbs_g' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'fats_g' => ['nullable', 'numeric', 'min:0', 'max:1000'],
        ];
    }
}
