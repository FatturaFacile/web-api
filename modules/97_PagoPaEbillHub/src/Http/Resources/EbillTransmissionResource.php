<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PagoPaEbillHub\Domain\Services\HubStatusMapper;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * An eBill transmission as the hub monitor shows it (the lifecycle badge is derived from the state machine and the fallback data).
 *
 * @mixin EbillTransmission
 */
final class EbillTransmissionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $contact = $this->relationLoaded('contact') ? $this->contact : null;

        return [
            'id' => $this->id,
            'biller_profile_id' => $this->biller_profile_id,
            'biller_name' => $this->whenLoaded('billerProfile', fn () => $this->resource->getRelation('billerProfile')?->biller_name),
            'invoice_id' => $this->invoice_id,
            'invoice_number' => $this->whenLoaded('invoice', fn () => $this->invoice?->invoice_number),
            'customer_id' => $this->contact_id,
            'customer_name' => $contact === null ? null : trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name))),
            'transaction_id' => $this->six_transaction_id,
            'ebill_account_id' => $this->recipient_id === 'none' ? null : $this->recipient_id,
            'status' => HubStatusMapper::of($this->resource)->value,
            'rejection_reason_code' => $this->rejection_code,
            'rejection_reason_text' => $this->rejection_reason,
            'fallback_method' => $this->fallback_method,
            'fallback_executed_at' => $this->fallback_executed_at?->toIso8601String(),
            'delivered_at' => $this->delivered_at?->toIso8601String(),
            'approved_at' => $this->approved_at?->toIso8601String(),
            'paid_at' => $this->paid_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'events' => $this->whenLoaded('events', fn () => $this->events->map(static fn ($event): array => [
                'event_type' => $event->event_type,
                'occurred_at' => $event->occurred_at->toIso8601String(),
                'payload' => $event->details,
            ])->all()),
        ];
    }
}
