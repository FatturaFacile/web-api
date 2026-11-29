<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveOrder;

/**
 * A picking wave in full: orders with their tote or cart compartment, tasks with their routed lines, and the floor
 * positions of the bins for the route map.
 */
final class PickingWaveDetailResource extends JsonResource
{
    /**
     * @param  array<string, array<string, mixed>>  $locations  floor positions by bin id
     */
    public function __construct(PickingWave $resource, private readonly array $locations = [])
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var PickingWave $wave */
        $wave = $this->resource;

        return [
            ...(new PickingWaveResource($wave))->toArray($request),
            'orders' => $wave->relationLoaded('orders') ? $wave->orders->map(static fn (PickingWaveOrder $order): array => [
                'id' => $order->id,
                'sales_order_id' => $order->sales_order_id,
                'order_number' => $order->salesOrder?->order_number,
                'customer' => $order->salesOrder?->contact !== null ? (string) ($order->salesOrder->contact->company_name ?: trim($order->salesOrder->contact->first_name.' '.$order->salesOrder->contact->last_name)) : null,
                'sequence_no' => $order->sequence_no,
                'tote_barcode' => $order->tote_barcode,
                'cart_slot_code' => $order->cart_slot_code,
                'picking_cart_slot_id' => $order->picking_cart_slot_id,
                'status' => $order->status,
            ])->all() : [],
            'tasks' => $wave->relationLoaded('tasks') ? $wave->tasks->map(fn (PickingTask $task): array => (new PickingTaskResource($task, $this->locations))->toArray($request))->all() : [],
            'locations' => array_values($this->locations),
        ];
    }
}
