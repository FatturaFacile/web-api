<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Regenerates the weekly shopping list without the foods the patient already has at home.
 */
final class PantryRequest extends FormRequest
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
            'pantry_exclusions' => ['present', 'array', 'max:200'],
            'pantry_exclusions.*' => ['string', 'max:160'],
        ];
    }
}
