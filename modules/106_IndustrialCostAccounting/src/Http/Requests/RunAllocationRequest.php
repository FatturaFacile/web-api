<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Enums\AllocationMethod;

/**
 * Simulate or close the BAB allocation of a period.
 */
final class RunAllocationRequest extends FormRequest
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
            'period_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'period_month' => ['required', 'integer', 'min:1', 'max:12'],
            'accounting_standard' => ['required', Rule::enum(AccountingStandard::class)],
            'allocation_method' => ['required', Rule::enum(AllocationMethod::class)],
            'collect_from_erp' => ['nullable', 'boolean'],
            'hours' => ['nullable', 'array', 'max:500'],
            'hours.*.cost_center_id' => ['required', 'uuid'],
            'hours.*.actual_hours' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'hours.*.standard_hours_allowed' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
        ];
    }
}
