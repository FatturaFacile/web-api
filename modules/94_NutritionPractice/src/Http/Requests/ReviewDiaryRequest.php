<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The practitioner reviews a diary entry and may answer with feedback.
 */
final class ReviewDiaryRequest extends FormRequest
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
        return ['practitioner_feedback' => ['nullable', 'string', 'max:2000']];
    }
}
