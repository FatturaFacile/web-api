<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Illuminate\Validation\Rule;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to split content off a load unit into a new one.
 */
final class LoadUnitSplitRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'container_type' => ['nullable', 'string', Rule::enum(ContainerType::class)],
            'lines' => ['required', 'array', 'min:1', 'max:200'],
            'lines.*.stock_item_id' => ['required', 'uuid', $this->ownRow('stock_items')],
            'lines.*.lot_id' => ['nullable', 'uuid', $this->ownRow('stock_lots')],
            'lines.*.quantity' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
