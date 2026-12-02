<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Hypothetical upcoming exams of the what-if simulator.
 */
final class SimulateGpaRequest extends FormRequest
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
            'exams' => ['present', 'array', 'max:40'],
            'exams.*.cfu_ects' => ['required', 'integer', 'between:1,60'],
            'exams.*.expected_grade' => ['required', 'numeric', 'between:0,30'],
            'exams.*.cum_laude' => ['sometimes', 'boolean'],
        ];
    }
}
