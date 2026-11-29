<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to close the end-of-day manifest of a carrier.
 */
final class ManifestCloseRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')],
            'shipping_carrier_id' => ['required', 'uuid', $this->ownRow('shipping_carriers')],
            'manifest_date' => ['nullable', 'date'],
        ];
    }
}
