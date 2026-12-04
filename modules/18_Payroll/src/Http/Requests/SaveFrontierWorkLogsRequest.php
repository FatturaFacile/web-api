<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Payroll\Services\Frontier\WorkLocation;

final class SaveFrontierWorkLogsRequest extends FormRequest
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
            'year' => ['required', 'integer', 'between:2024,2100'],
            'logs' => ['required', 'array', 'min:1', 'max:366'],
            'logs.*.work_date' => ['required', 'date_format:Y-m-d', 'distinct', 'after_or_equal:'.$this->integer('year').'-01-01', 'before_or_equal:'.$this->integer('year').'-12-31'],
            'logs.*.location' => ['required', Rule::in(WorkLocation::values())],
            'logs.*.day_fraction' => ['sometimes', 'nullable', 'numeric', 'between:0.25,1'],
            'logs.*.note' => ['sometimes', 'nullable', 'string', 'max:255'],
        ];
    }
}
