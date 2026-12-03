<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Models\MspBillingLine;

/**
 * A line staged for the customer invoice.
 *
 * @mixin MspBillingLine
 */
final class BillingLineResource extends JsonResource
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
            'cloud_subscription_id' => $this->cloud_subscription_id,
            'msp_contract_id' => $this->msp_contract_id,
            'kind' => $this->kind->value,
            'status' => $this->status->value,
            'description' => $this->description,
            'quantity' => (float) $this->getRawOriginal('quantity'),
            'unit_price' => (float) $this->getRawOriginal('unit_price'),
            'tax_rate' => (float) $this->getRawOriginal('tax_rate'),
            'net_amount' => (float) $this->getRawOriginal('net_amount'),
            'currency' => $this->currency,
            'period_start' => $this->period_start?->toDateString(),
            'period_end' => $this->period_end?->toDateString(),
            'invoice_id' => $this->invoice_id,
            'invoiced_at' => $this->invoiced_at?->toIso8601String(),
        ];
    }
}
