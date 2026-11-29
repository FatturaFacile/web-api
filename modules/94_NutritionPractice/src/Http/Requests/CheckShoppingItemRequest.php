<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The patient app checks (or unchecks) a line of the shopping list.
 */
final class CheckShoppingItemRequest extends FormRequest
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
            'food_name' => ['required', 'string', 'max:160'],
            'checked' => ['required', 'boolean'],
        ];
    }
}
