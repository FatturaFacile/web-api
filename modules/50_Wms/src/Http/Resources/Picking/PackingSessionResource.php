<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PackingSession;
use Modules\Wms\Models\ShipmentParcel;

/**
 * A packing session as the workbench shows it: the order, what is left to pack by line, the parcels and the next order
 * of the wave. The context is the snapshot of PackingWorkbenchService.
 */
final class PackingSessionResource extends JsonResource
{
    /**
     * @param  array<string, mixed>  $context
     */
    public function __construct(PackingSession $resource, private readonly array $context = [])
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var PackingSession $session */
        $session = $this->resource;

        return [
            'id' => $session->id,
            'picking_wave_id' => $session->picking_wave_id,
            'sales_order_id' => $session->sales_order_id,
            'packing_station_id' => $session->packing_station_id,
            'operator_user_id' => $session->operator_user_id,
            'status' => $session->status,
            'delivery_note_id' => $session->delivery_note_id,
            'delivery_note_number' => $session->delivery_note_number,
            'started_at' => $session->started_at?->toIso8601String(),
            'closed_at' => $session->closed_at?->toIso8601String(),
            'order' => $this->context['order'] ?? null,
            'wave_order' => isset($this->context['wave_order']) ? [
                'id' => $this->context['wave_order']->id,
                'tote_barcode' => $this->context['wave_order']->tote_barcode,
                'cart_slot_code' => $this->context['wave_order']->cart_slot_code,
                'status' => $this->context['wave_order']->status,
            ] : null,
            'lines' => $this->context['lines'] ?? [],
            'packaging_types' => $this->context['packaging_types'] ?? [],
            'next_order' => $this->context['next_order'] ?? null,
            'parcels' => $session->relationLoaded('parcels') ? $session->parcels->map(fn (ShipmentParcel $parcel): array => (new ShipmentParcelResource($parcel))->toArray($request))->all() : [],
        ];
    }
}
