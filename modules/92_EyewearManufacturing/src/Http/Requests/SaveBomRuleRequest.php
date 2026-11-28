<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Domain\Enums\BomComponentType;
use Modules\EyewearManufacturing\Domain\Enums\GalvanicFinish;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Create or change a rule of the parametric bill of materials.
 */
final class SaveBomRuleRequest extends FormRequest
{
    use EyewearRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'colorway_id' => ['nullable', 'uuid', $this->inTenant('eyewear_colorways')],
            'caliber_id' => ['nullable', 'uuid', $this->inTenant('eyewear_caliber_sizes')],
            'component_type' => ['required', Rule::in(BomComponentType::values())],
            'component_code' => ['required', 'string', 'max:80'],
            'description' => ['nullable', 'string', 'max:200'],
            'product_id' => ['nullable', 'uuid', $this->inTenant('products')],
            'thickness_mm' => ['nullable', 'numeric', 'min:0.1', 'max:30'],
            'quantity_per_unit' => ['required', 'numeric', 'gt:0', 'max:100000'],
            'yield_factor' => ['nullable', 'numeric', 'gt:0', 'max:1'],
            'unit' => ['nullable', 'string', 'max:12'],
            'galvanic_finish' => ['nullable', Rule::in(GalvanicFinish::values())],
            'surface_treatment_ref' => ['nullable', 'uuid'],
            'stock_on_hand' => ['nullable', 'integer', 'min:0', 'max:100000000'],
        ];
    }
}
