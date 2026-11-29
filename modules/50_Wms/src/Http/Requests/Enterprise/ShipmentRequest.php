<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to assemble a shipment from staged load units.
 */
final class ShipmentRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')],
            'carrier_service_id' => ['required', 'uuid', $this->ownRow('wms_carrier_services')],
            'dock_door_id' => ['nullable', 'uuid', $this->ownRow('wms_dock_doors')],
            'load_unit_ids' => ['required', 'array', 'min:1', 'max:200'],
            'load_unit_ids.*' => ['uuid', $this->ownRow('wms_load_units')],
            'recipient' => ['required', 'array'],
            'recipient.name' => ['required', 'string', 'max:150'],
            'recipient.address' => ['required', 'string', 'max:255'],
            'recipient.postal_code' => ['required', 'string', 'max:20'],
            'recipient.city' => ['required', 'string', 'max:100'],
            'recipient.phone' => ['nullable', 'string', 'max:40'],
            'destination_country' => ['required', 'string', 'size:2'],
            'rate_zone' => ['nullable', 'string', 'max:40'],
            'planned_at' => ['nullable', 'date'],
        ];
    }
}
