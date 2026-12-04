<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;

/**
 * @mixin CustomerChatSession
 */
final class SessionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'channel' => $this->channel,
            'party_role' => $this->party_role,
            'locale' => $this->locale,
            'status' => $this->status,
            'sentiment_score' => $this->sentiment_score,
            'started_at' => $this->started_at?->toIso8601String(),
            'last_activity_at' => $this->last_activity_at?->toIso8601String(),
            'rating' => $this->rating,
        ];
    }
}
