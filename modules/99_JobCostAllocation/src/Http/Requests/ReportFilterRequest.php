<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\JobCostAllocation\Domain\Enums\AllocationRunStatus;

/** Filters of the three level income statement, of the WIP valuation export and of the run list. */
final class ReportFilterRequest extends FormRequest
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
            'period_from' => ['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'period_to' => ['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'project_id' => ['nullable', 'uuid'],
            'customer_id' => ['nullable', 'uuid'],
            'project_manager_id' => ['nullable', 'uuid'],
            'status' => ['nullable', 'string', 'max:40'],
            'run_status' => ['nullable', Rule::in(AllocationRunStatus::values())],
            'year' => ['nullable', 'integer', 'min:2000', 'max:2100'],
            'month' => ['nullable', 'integer', 'min:1', 'max:12'],
            'format' => ['nullable', Rule::in(['json', 'csv', 'xlsx'])],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
