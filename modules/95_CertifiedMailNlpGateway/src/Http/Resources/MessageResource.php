<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CertifiedMailNlpGateway\Application\Services\EntityDirectory;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;

/**
 * Row of the certified inbox.
 *
 * @mixin CertifiedMessage
 */
final class MessageResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $directory = app(EntityDirectory::class);

        return [
            'id' => (string) $this->getKey(),
            'account_id' => $this->certified_mail_account_id,
            'account_name' => $this->account?->name,
            'direction' => $this->direction->value,
            'provider_type' => $this->provider_type->value,
            'subject' => $this->subject,
            'from_address' => $this->from_address,
            'to_addresses' => $this->to_addresses ?? [],
            'received_at' => $this->received_at?->toIso8601String(),
            'sent_at' => $this->sent_at?->toIso8601String(),
            'act_category' => $this->act_category->value,
            'confidence' => (float) $this->confidence,
            'language' => $this->language,
            'issuing_authority' => $this->issuing_authority,
            'amount' => $this->amount,
            'currency' => $this->currency,
            'signature_status' => $this->signature_status->value,
            'receipt_status' => $this->receipt_status,
            'triage_status' => $this->triage_status->value,
            'assigned_user' => $this->assigned_user_id === null ? null : ['id' => $this->assigned_user_id, 'name' => $directory->userName($this->assigned_user_id)],
            'assigned_role' => $this->assigned_role,
            'linked_entity' => $directory->linked($this->resource),
            'urgency_level' => $this->urgency_level?->value,
            'next_due_at' => $this->next_due_at?->toIso8601String(),
            'escalation_level' => $this->escalation_level,
            'is_escalated' => $this->escalation_level > 0 && ! $this->isAcknowledged(),
            'preservation_state' => $this->preservation_state->value,
            'has_attachments' => ($this->attachments_count ?? $this->attachments()->count()) > 0,
        ];
    }
}
