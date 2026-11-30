<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;

/**
 * @mixin ChatbotMessage
 */
final class MessageResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'sequence' => $this->sequence,
            'sender_type' => $this->sender_type,
            'content' => $this->sanitized_content,
            'locale' => $this->locale,
            'cards' => $this->cards ?? [],
            'citations' => $this->citations ?? [],
            'guardrail_status' => $this->guardrail_status,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
