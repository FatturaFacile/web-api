<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Assess the fees of a career for an academic year.
 */
final class AssessTuitionRequest extends FormRequest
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
            'academic_year' => ['required', 'string', 'regex:/^\d{4}\/\d{4}$/'],
            'study_year' => ['nullable', 'integer', 'between:1,10'],
            'merit_cfu_by_aug10' => ['nullable', 'integer', 'between:0,300'],
            'dsu_scholarship_exempt' => ['sometimes', 'boolean'],
            'installments' => ['nullable', 'integer', 'between:1,6'],
            'isee_u_value' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'isee_u_protocol_inps' => ['nullable', 'string', 'max:40'],
        ];
    }
}
