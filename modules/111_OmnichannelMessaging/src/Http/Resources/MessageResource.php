<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * @mixin MessageDeliveryLog
 */
final class MessageResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'thread_id' => $this->thread_id,
            'account_id' => $this->account_id,
            'template_id' => $this->template_id,
            'channel_type' => $this->channel_type->value,
            'direction' => $this->direction->value,
            'external_message_id' => $this->external_message_id,
            'sender_identifier' => $this->sender_identifier,
            'recipient_identifier' => $this->recipient_identifier,
            'message_body' => $this->message_body,
            'attachment_document_type' => $this->attachment_document_type,
            'has_attachment' => $this->attachment_storage_path !== null,
            'payment_link_url' => $this->payment_link_url,
            'interactive_payload' => $this->interactive_payload,
            'delivery_status' => $this->delivery_status->value,
            'failure_reason' => $this->failure_reason,
            'is_fallback_attempt' => $this->is_fallback_attempt,
            'is_system' => $this->is_system,
            'parent_message_id' => $this->parent_message_id,
            'cost_credits_used' => $this->cost_credits_used,
            'queued_at' => $this->queued_at?->toIso8601String(),
            'sent_at' => $this->sent_at?->toIso8601String(),
            'delivered_at' => $this->delivered_at?->toIso8601String(),
            'read_at' => $this->read_at?->toIso8601String(),
            'replied_at' => $this->replied_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
