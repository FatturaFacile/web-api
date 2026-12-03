<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Models\MspDistributorInvoiceLine;

/**
 * A line of a distributor bill.
 *
 * @mixin MspDistributorInvoiceLine
 */
final class DistributorLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'customer_name' => ContactName::of($this->customer),
            'customer_ref' => $this->customer_ref,
            'cloud_subscription_id' => $this->cloud_subscription_id,
            'sku' => $this->sku,
            'description' => $this->description,
            'quantity' => (float) $this->getRawOriginal('quantity'),
            'unit_cost' => (float) $this->getRawOriginal('unit_cost'),
            'total_cost' => (float) $this->getRawOriginal('total_cost'),
        ];
    }
}
