<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Audited manual override of a questionnaire figure: a value needs a reason, a null value clears the override.
 */
final class OverrideFieldRequest extends FormRequest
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
            'manual_override_value' => ['present', 'nullable', 'numeric', 'between:-999999999999,999999999999'],
            'override_reason' => ['nullable', 'required_with:manual_override_value', 'string', 'max:2000'],
        ];
    }
}
