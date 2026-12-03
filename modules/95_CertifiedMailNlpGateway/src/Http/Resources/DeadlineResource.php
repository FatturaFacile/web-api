<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CertifiedMailNlpGateway\Application\Services\DeadlineService;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;

/**
 * @mixin ExtractedLegalDeadline
 */
final class DeadlineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $service = app(DeadlineService::class);

        return [
            'id' => (string) $this->getKey(),
            'message_id' => $this->certified_message_id,
            'message_subject' => $this->relationLoaded('message') ? $this->message?->subject : null,
            'clause_excerpt' => $this->clause_excerpt,
            'rule_code' => $this->rule_code,
            'offset_value' => $this->offset_value,
            'offset_unit' => $this->offset_unit->value,
            'start_date' => $this->start_date->toDateString(),
            'raw_due_date' => $this->raw_due_date?->toDateString(),
            'due_at' => $this->due_at->toIso8601String(),
            'calendar_adjusted' => $this->calendar_adjusted,
            'calendar_jurisdiction' => $this->calendar_jurisdiction,
            'urgency_level' => $this->urgency_level->value,
            'days_remaining' => $service->daysRemaining($this->resource),
            'is_immediate' => $this->is_immediate,
            'status' => $this->status,
            'acknowledged_at' => $this->acknowledged_at?->toIso8601String(),
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'resolution_note' => $this->resolution_note,
            'task_id' => $this->task_id,
            'escalation_level' => $this->escalation_level,
            'escalated_at' => $this->escalated_at?->toIso8601String(),
        ];
    }
}
