<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Resources\PublicApi;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Invoicing\Models\SalesInvoice;

/**
 * A sales document as the public API lists it.
 *
 * @mixin SalesInvoice
 */
class PublicInvoiceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'number' => $this->invoice_number,
            'type' => $this->invoice_type,
            'status' => $this->status,
            'payment_status' => $this->payment_status,
            'client_id' => $this->contact_id,
            'date' => $this->date?->toDateString(),
            'due_date' => $this->due_date?->toDateString(),
            'currency' => $this->currency,
            'total_net' => (string) $this->total_net,
            'total_tax' => (string) $this->total_tax,
            'total_gross' => (string) $this->total_gross,
            'total_paid' => (string) $this->total_paid,
        ];
    }
}
