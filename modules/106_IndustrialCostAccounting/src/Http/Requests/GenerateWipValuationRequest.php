<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Enums\WipItemType;

/**
 * Generate the WIP and finished goods valuation of a period.
 */
final class GenerateWipValuationRequest extends FormRequest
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
            'lines' => ['required', 'array', 'min:1', 'max:5000'],
            'lines.*.item_type' => ['required', Rule::enum(WipItemType::class)],
            'lines.*.quantity' => ['required', 'numeric', 'min:0', 'max:1000000000'],
            'lines.*.completion_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'lines.*.direct_cost_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'lines.*.fixed_overhead_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'lines.*.variable_overhead_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'lines.*.capacity_utilization' => ['nullable', 'numeric', 'min:0', 'max:10'],
            'lines.*.admin_commercial_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'lines.*.product_id' => ['nullable', 'uuid'],
            'lines.*.product_label' => ['nullable', 'string', 'max:160'],
            'lines.*.warehouse_id' => ['nullable', 'uuid'],
        ];
    }
}
