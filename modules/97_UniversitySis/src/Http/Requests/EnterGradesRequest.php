<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Enter the grades of an exam session (a null grade records an absent student).
 */
final class EnterGradesRequest extends FormRequest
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
            'grades' => ['required', 'array', 'min:1', 'max:500'],
            'grades.*.booking_id' => ['required', 'uuid'],
            'grades.*.grade' => ['present', 'nullable', 'numeric', 'min:0', 'max:110'],
            'grades.*.cum_laude' => ['sometimes', 'boolean'],
        ];
    }
}
