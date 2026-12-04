<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OmnichannelMessaging\Models\ConversationThread;

/**
 * @mixin ConversationThread
 */
final class ThreadResource extends JsonResource
{
    public function __construct(mixed $resource, private readonly ?string $label = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $contact = $this->relationLoaded('contact') ? $this->contact : null;
        $last = $this->relationLoaded('latestMessage') ? $this->latestMessage : null;

        return [
            'id' => $this->id,
            'contact_id' => $this->contact_id,
            'contact_name' => $contact === null ? null : (trim((string) ($contact->company_name ?: $contact->first_name.' '.$contact->last_name)) ?: null),
            'recipient_phone_e164' => $this->recipient_phone_e164,
            'recipient_telegram_chat_id' => $this->recipient_telegram_chat_id,
            'linked_entity_type' => $this->linked_entity_type?->value,
            'linked_entity_id' => $this->linked_entity_id,
            'linked_entity_label' => $this->label,
            'preferred_channel' => $this->preferred_channel->value,
            'assigned_user_id' => $this->assigned_user_id,
            'assigned_user_name' => $this->relationLoaded('assignedUser') ? $this->assignedUser?->name : null,
            'status' => $this->status->value,
            'unread_count' => $this->unread_count,
            'last_message_at' => $this->last_message_at?->toIso8601String(),
            'last_message_preview' => $last === null ? null : mb_substr($last->message_body, 0, 140),
            'last_message_status' => $last?->delivery_status->value,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
