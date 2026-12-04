<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Validator;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to create or change a carton type of the packing catalogue.
 */
final class CartonTypeRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->forMethod([
            'code' => ['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_carton_types', 'code')],
            'name' => ['required', 'string', 'max:120'],
            'length_cm' => ['required', 'numeric', 'gt:0', 'max:9999'],
            'width_cm' => ['required', 'numeric', 'gt:0', 'max:9999'],
            'height_cm' => ['required', 'numeric', 'gt:0', 'max:9999'],
            'tare_weight_kg' => ['required', 'numeric', 'min:0', 'max:99999'],
            'max_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:99999'],
            'unit_cost' => ['nullable', 'numeric', 'min:0', 'max:999999'],
            'is_active' => ['boolean'],
        ]);
    }

    /**
     * A carton cannot carry less than its own weight.
     */
    public function after(): array
    {
        return [
            function (Validator $validator): void {
                $max = $this->valueOf('max_weight_kg', 'wms_carton_types');
                $tare = $this->valueOf('tare_weight_kg', 'wms_carton_types');

                if ($max !== null && $tare !== null && (float) $max <= (float) $tare) {
                    $validator->errors()->add('max_weight_kg', __('wms_picking.errors.carton_max_below_tare'));
                }
            },
        ];
    }
}
