<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\Shipment;

/**
 * @mixin Shipment
 */
final class ShipmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $template = $this->carrier?->tracking_url_template;

        return [
            'id' => $this->id,
            'shipment_number' => $this->shipment_number,
            'shipping_carrier_id' => $this->shipping_carrier_id,
            'stock_packing_list_id' => $this->stock_packing_list_id,
            'delivery_note_id' => $this->delivery_note_id,
            'status' => $this->status,
            'tracking_number' => $this->tracking_number,
            'tracking_url' => $template !== null ? str_replace('{tracking_number}', rawurlencode((string) $this->tracking_number), $template) : null,
            'recipient' => $this->recipient,
            'packages_count' => $this->packages_count,
            'gross_weight_kg' => $this->gross_weight_kg,
            'label_format' => $this->label_format,
            'delivered_at' => $this->delivered_at?->toIso8601String(),
            'tracking_events' => $this->trackingEvents->map(static fn ($event): array => [
                'status' => $event->status,
                'description' => $event->description,
                'location' => $event->location,
                'occurred_at' => $event->occurred_at?->toIso8601String(),
                'source' => $event->source,
            ])->all(),
        ];
    }
}
