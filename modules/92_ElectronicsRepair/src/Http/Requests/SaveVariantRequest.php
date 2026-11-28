<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\QualityTier;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Create or change a spare part variant of a device model.
 */
final class SaveVariantRequest extends FormRequest
{
    use RepairRules;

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
            'product_id' => ['nullable', 'uuid', $this->inTenant('products')],
            'sku' => ['required', 'string', 'max:60', $this->uniqueInTenant('erepair_part_quality_variants', 'sku', $this->route('id'))],
            'barcode' => ['nullable', 'string', 'max:64'],
            'part_name' => ['required', 'string', 'max:160'],
            'brand' => ['nullable', 'string', 'max:60'],
            'device_model' => ['required', 'string', 'max:120'],
            'quality_tier' => ['required', Rule::in(QualityTier::values())],
            'drawer_bin' => ['nullable', 'string', 'max:30'],
            'stock_quantity' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'reorder_level' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'retail_price' => ['required', 'numeric', 'min:0', 'max:1000000'],
            'b2b_price' => ['required', 'numeric', 'min:0', 'max:1000000'],
            'unit_cost' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'supplier_warranty_months' => ['nullable', 'integer', 'between:0,120'],
            'supplier_name' => ['nullable', 'string', 'max:160'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
