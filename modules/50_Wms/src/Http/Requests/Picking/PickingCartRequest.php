<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\CartStatus;

/**
 * Payload to create or change a picking cart.
 */
final class PickingCartRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('picking_carts', 'code')],
            'barcode' => ['nullable', 'string', 'max:80', $this->uniqueIn('picking_carts', 'barcode')],
            'slot_count' => ['required', 'integer', 'min:1', 'max:60'],
            'status' => ['string', Rule::enum(CartStatus::class)],
            'notes' => ['nullable', 'string', 'max:5000'],
        ]);

        return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;
    }
}
