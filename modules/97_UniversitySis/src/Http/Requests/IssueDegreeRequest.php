<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Commission result of a graduation session.
 */
final class IssueDegreeRequest extends FormRequest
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
            'graduation_date' => ['required', 'date_format:Y-m-d'],
            'commission_bonus_points' => ['sometimes', 'numeric', 'between:0,20'],
            'commission_laude' => ['sometimes', 'boolean'],
            'primary_language' => ['required', 'in:it,de,fr'],
            'virtual_stamp_duty_auth' => ['nullable', 'string', 'max:60'],
            'thesis_grade' => ['nullable', 'numeric', 'between:1,6'],
        ];
    }
}
