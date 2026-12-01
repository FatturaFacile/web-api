<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;

/**
 * @mixin HumanAgentHandoff
 */
final class HandoffResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'session_id' => $this->session_id,
            'trigger_reason' => $this->trigger_reason,
            'status' => $this->status,
            'priority' => $this->priority,
            'queue' => $this->queue,
            'assigned_user_id' => $this->assigned_user_id,
            'helpdesk_ticket_id' => $this->helpdesk_ticket_id,
            'sentiment_score' => $this->sentiment_score,
            'summary' => $this->summary ?? [],
            'sla_due_at' => $this->sla_due_at?->toIso8601String(),
            'claimed_at' => $this->claimed_at?->toIso8601String(),
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'resolution_note' => $this->resolution_note,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
