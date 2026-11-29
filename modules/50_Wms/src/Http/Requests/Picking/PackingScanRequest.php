<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * The universal workbench scan: a cart compartment, tote, wave number or sales order number at a station.
 */
final class PackingScanRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'station_id' => ['required', 'uuid', $this->ownRow('packing_stations')],
            'barcode' => ['required', 'string', 'max:255'],
        ];
    }
}
