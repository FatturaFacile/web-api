<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ManufacturingCosting\Domain\Enums\AllocationMethod;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;

/**
 * Update the joint cost allocation rule of one output of a BOM (the BOM and the item of a rule do not change).
 */
final class UpdateCoProductRuleRequest extends FormRequest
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
            'product_type' => ['required', Rule::enum(ProductType::class)],
            'allocation_method' => ['required', Rule::enum(AllocationMethod::class)],
            'output_ratio_qty' => ['required', 'numeric', 'gt:0', 'max:1000000'],
            'unit_sales_price' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'further_processing_cost_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'selling_cost_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'physical_basis_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'fixed_percentage' => ['nullable', 'numeric', 'min:0', 'max:100', 'required_if:allocation_method,fixed_percentage'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
