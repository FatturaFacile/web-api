<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class SaveFrontierProfileRequest extends FormRequest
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
            'year' => ['sometimes', 'integer', 'between:2024,2100'],
            'regime' => ['sometimes', 'nullable', Rule::in(['old', 'new', 'not_covered'])],
            'status_valid_from' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
            'continuous_employment_since' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
            'employment_interrupted' => ['sometimes', 'boolean'],
            'residence_municipality_istat' => ['sometimes', 'nullable', 'string', 'size:6', 'regex:/^\d{6}$/'],
            'returns_daily' => ['sometimes', 'boolean'],
            'work_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'alpha'],
            'swiss_permit_type' => ['sometimes', 'nullable', 'string', 'max:10'],
            'apply_80_percent_basis' => ['sometimes', 'boolean'],
        ];
    }

    protected function prepareForValidation(): void
    {
        if (is_string($this->input('work_canton'))) {
            $this->merge(['work_canton' => strtoupper($this->input('work_canton'))]);
        }
    }
}
