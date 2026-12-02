<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;

/**
 * Compute the activity based cost of one or more batches.
 */
final class ComputeAbcCostingRequest extends FormRequest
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
            'accounting_standard' => ['required', Rule::enum(AccountingStandard::class)],
            'run_id' => ['nullable', 'uuid', Rule::exists('cost_allocation_cascade_runs', 'id')],
            'persist' => ['nullable', 'boolean'],
            'items' => ['required', 'array', 'min:1', 'max:500'],
            'items.*.quantity' => ['required', 'numeric', 'gt:0', 'max:1000000000'],
            'items.*.selling_price' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'items.*.direct_material' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'items.*.direct_labor' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'items.*.direct_machine' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'items.*.sub_activity_cost' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'items.*.product_id' => ['nullable', 'uuid'],
            'items.*.product_family' => ['nullable', 'string', 'max:80'],
            'items.*.customer_id' => ['nullable', 'uuid'],
            'items.*.lot_number' => ['nullable', 'string', 'max:60'],
            'items.*.production_order_id' => ['nullable', 'uuid'],
            'items.*.consumption' => ['nullable', 'array', 'max:50'],
            'items.*.consumption.*.pool_code' => ['required', 'string', 'max:40'],
            'items.*.consumption.*.driver_volume' => ['required', 'numeric', 'min:0', 'max:1000000000000'],
        ];
    }
}
