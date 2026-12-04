<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\SalesOrderAutoReservation;

/**
 * @mixin SalesOrderAutoReservation
 */
final class SalesOrderAutoReservationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var SalesOrderAutoReservation $record */
        $record = $this->resource;

        return [
            'id' => $record->id,
            'sales_order_id' => $record->sales_order_id,
            'warehouse_id' => $record->warehouse_id,
            'status' => $record->status,
            'reserved_lines' => $record->reserved_lines,
            'short_lines' => $record->short_lines,
            'short_quantity' => (string) $record->short_quantity,
            'lines' => $record->lines ?? [],
            'failure_reason' => $record->failure_reason,
            'attempts' => $record->attempts,
            'processed_at' => $record->processed_at?->toIso8601String(),
        ];
    }
}
