<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Models\MspDistributorInvoice;

/**
 * A distributor bill.
 *
 * @mixin MspDistributorInvoice
 */
final class DistributorInvoiceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'vendor' => $this->vendor->value,
            'distributor_name' => $this->distributor_name,
            'invoice_number' => $this->invoice_number,
            'period_start' => $this->period_start?->toDateString(),
            'period_end' => $this->period_end?->toDateString(),
            'currency' => $this->currency,
            'total_cost' => (float) $this->getRawOriginal('total_cost'),
            'status' => $this->status,
            'lines_count' => (int) ($this->resource->getAttribute('lines_count') ?? 0),
            'lines' => $this->whenLoaded('lines', fn (): array => DistributorLineResource::collection($this->lines)->resolve()),
        ];
    }
}
