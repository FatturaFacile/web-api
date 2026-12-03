<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;

/**
 * One row of the voice command audit viewer, with the derived status (success, blocked_pin_required, failed).
 *
 * @mixin VoiceCommandExecutionLog
 */
final class ExecutionLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'created_at' => $this->created_at?->toIso8601String(),
            'user_id' => $this->user_id,
            'user' => $this->whenLoaded('user', fn (): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name]),
            'voice_assistant_account_linking_id' => $this->voice_assistant_account_linking_id,
            'voice_platform' => $this->voice_platform->value,
            'session_id' => $this->session_id,
            'correlation_id' => $this->correlation_id,
            'transcribed_utterance' => $this->transcribed_utterance,
            'resolved_intent_name' => $this->resolved_intent_name,
            'slot_parameters_json' => $this->slot_parameters_json ?? [],
            'executed_command_or_query' => $this->executed_command_or_query,
            'spoken_response_text' => $this->spoken_response_text,
            'requires_pin_verification' => $this->requires_pin_verification,
            'pin_verified' => $this->pin_verified,
            'success' => $this->success,
            'error_code' => $this->error_code,
            'status' => $this->status(),
            'execution_duration_ms' => $this->execution_duration_ms,
        ];
    }
}
