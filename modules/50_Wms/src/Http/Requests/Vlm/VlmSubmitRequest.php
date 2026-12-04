<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Vlm;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Vlm\Enums\VlmRequestType;

/**
 * Payload of a pick, put-away or inventory request to a vertical lift module.
 */
final class VlmSubmitRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'request_type' => ['required', Rule::in(VlmRequestType::values())],
            'tray_code' => ['required', 'string', 'max:60'],
            'bay' => ['sometimes', 'integer', 'min:1', 'max:99'],
            'position_code' => ['nullable', 'string', 'max:60'],
            'stock_item_id' => ['nullable', 'uuid', $this->ownRow('stock_items')],
            'lot_id' => ['nullable', 'uuid', $this->ownRow('stock_lots')],
            'quantity' => ['nullable', 'numeric', 'gt:0', 'required_if:request_type,pick,put_away', 'required_with:stock_item_id'],
        ];
    }
}
