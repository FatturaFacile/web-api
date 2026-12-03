<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;

/**
 * @mixin AuthenticatedBotToolCall
 */
final class ToolAuditResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'session_id' => $this->session_id,
            'message_id' => $this->message_id,
            'tool_name' => $this->tool_name,
            'arguments' => $this->arguments ?? [],
            'stripped_arguments' => $this->stripped_arguments ?? [],
            'party_role' => $this->party_role,
            'context_account_id' => $this->context_account_id,
            'outcome' => $this->outcome,
            'latency_ms' => $this->latency_ms,
            'result_hash' => $this->result_hash,
            'error' => $this->error,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
