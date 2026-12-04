<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Spare part issued from the stock to a work order.
 */
final class ConsumePartRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'product_id' => ['required', 'uuid', $this->ownRecord('products')],
            'quantity' => ['required', 'numeric', 'gt:0', 'max:999999999'],
            'warehouse_id' => ['sometimes', 'nullable', 'uuid', $this->ownRecord('warehouses')],
        ];
    }
}
