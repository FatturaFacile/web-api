<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Services\Sdd\SddSequenceResolver;

/**
 * @mixin SddMandate
 */
final class SddMandateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'bank_account_id' => $this->bank_account_id,
            'mandate_reference' => $this->mandate_reference,
            'scheme' => $this->scheme,
            'sequence_mode' => $this->sequence_mode,
            'next_sequence_type' => (new SddSequenceResolver)->resolve($this->resource),
            'status' => $this->status,
            'signature_date' => $this->signature_date->toDateString(),
            'valid_until' => $this->valid_until?->toDateString(),
            'debtor_name' => $this->debtor_name,
            'debtor_iban' => $this->debtor_iban,
            'debtor_bic' => $this->debtor_bic,
            'creditor_identifier' => $this->creditor_identifier,
            'notice_days' => $this->notice_days,
            'collections_count' => $this->collections_count,
            'first_submitted_at' => $this->first_submitted_at?->toIso8601String(),
            'last_collection_date' => $this->last_collection_date?->toDateString(),
            'previous_mandate_reference' => $this->previous_mandate_reference,
            'previous_debtor_iban' => $this->previous_debtor_iban,
            'amendment_count' => $this->amendment_count,
            'seda_status' => $this->seda_status,
            'document_name' => $this->document_name,
            'has_document' => $this->document_path !== null,
            'suspended_at' => $this->suspended_at?->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'revocation_reason' => $this->revocation_reason,
            'events' => $this->whenLoaded('events', fn () => $this->events->map(static fn ($event): array => [
                'id' => $event->id,
                'event' => $event->event,
                'payload' => $event->payload,
                'actor_id' => $event->actor_id,
                'occurred_at' => $event->occurred_at->toIso8601String(),
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
