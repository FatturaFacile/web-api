<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AiGovernance\Models\AiAuditLog;

/**
 * A record of the transparency register: counts per kind of personal data and redacted previews only.
 *
 * @mixin AiAuditLog
 */
final class AuditLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'chain_sequence' => $this->chain_sequence,
            'previous_hash' => $this->previous_hash,
            'payload_hash' => $this->payload_hash,
            'user_id' => $this->user_id,
            'correlation_id' => $this->correlation_id,
            'feature_code' => $this->feature_code,
            'data_sensitivity_class' => $this->data_sensitivity_class->value,
            'action_category' => $this->action_category->value,
            'provider_used' => $this->provider_used,
            'model_used' => $this->model_used,
            'region_code' => $this->region_code,
            'is_sovereign_route' => $this->is_sovereign_route,
            'pii_entities_detected_count' => $this->pii_entities_detected_count,
            'pii_entity_types_summary' => (object) ($this->pii_entity_types_summary ?? []),
            'prompt_sanitized_preview' => $this->prompt_sanitized_preview,
            'response_sanitized_preview' => $this->response_sanitized_preview,
            'status' => $this->status->value,
            'requires_hitl' => $this->requires_hitl,
            'hitl_status' => $this->hitl_status->value,
            'hitl_reviewed_by' => $this->hitl_reviewed_by,
            'hitl_reviewed_at' => $this->hitl_reviewed_at?->toIso8601String(),
            'hitl_notes' => $this->hitl_notes,
            'latency_ms' => $this->latency_ms,
            'created_at' => $this->created_at?->toIso8601String(),
            'content_intact' => $this->expectedHash() === $this->payload_hash,
        ];
    }
}
