<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to pack stock into, or unpack stock from, a load unit.
 */
final class LoadUnitContentRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'stock_item_id' => ['required', 'uuid', $this->ownRow('stock_items')],
            'lot_id' => ['nullable', 'uuid', $this->ownRow('stock_lots')],
            'quantity' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
