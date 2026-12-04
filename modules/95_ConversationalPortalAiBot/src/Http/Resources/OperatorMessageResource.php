<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;

/**
 * @mixin ChatbotMessage
 */
final class OperatorMessageResource extends JsonResource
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
            'sender_user_id' => $this->sender_user_id,
            'content' => $this->sanitized_content,
            'raw_content' => $this->content,
            'locale' => $this->locale,
            'cards' => $this->cards ?? [],
            'citations' => $this->citations ?? [],
            'guardrail_status' => $this->guardrail_status,
            'guardrail_notes' => $this->guardrail_notes ?? [],
            'sentiment_score' => $this->sentiment_score,
            'tokens_in' => $this->tokens_in,
            'tokens_out' => $this->tokens_out,
            'latency_ms' => $this->latency_ms,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
