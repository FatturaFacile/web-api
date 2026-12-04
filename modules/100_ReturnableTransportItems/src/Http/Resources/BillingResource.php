<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBilling;

/**
 * @mixin RtiDemurrageBilling
 */
final class BillingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'billing_number' => $this->billing_number,
            'counterparty_id' => $this->counterparty_id,
            'counterparty_name' => $this->getAttribute('counterparty_name'),
            'tax_rate' => $this->tax_rate,
            'total_amount' => $this->total_amount,
            'currency' => $this->currency,
            'generated_invoice_id' => $this->generated_invoice_id,
            'generated_invoice_number' => $this->generated_invoice_number,
            'approved_by_user_id' => $this->approved_by_user_id,
            'notes' => $this->notes,
            'billing_type' => $this->billing_type->value,
            'counterparty_type' => $this->counterparty_type->value,
            'status' => $this->status->value,
            'period_start' => $this->period_start->toDateString(),
            'period_end' => $this->period_end->toDateString(),
            'approved_at' => $this->approved_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'lines_count' => $this->lines_count ?? ($this->relationLoaded('lines') ? $this->lines->count() : null),
            'lines' => $this->relationLoaded('lines') ? BillingLineResource::collection($this->lines) : null,
        ];
    }
}
