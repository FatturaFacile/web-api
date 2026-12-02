<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\QualityInspection\Models\QiEightD;
use Modules\QualityInspection\Models\QiEightDAction;
use Modules\QualityInspection\Models\QiNcr;
use stdClass;

/**
 * An 8D / CAPA investigation: disciplines D1-D8 with the tasks of D3, D5 and D7.
 *
 * @mixin QiEightD
 */
final class EightDResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'number' => $this->number,
            'title' => $this->title,
            'status' => $this->status,
            'current_discipline' => $this->current_discipline,
            'lead_owner_id' => $this->lead_owner_id,
            'team_member_ids' => $this->team_member_ids ?? [],
            'problem_description' => $this->problem_description ?? new stdClass,
            'five_whys' => $this->five_whys ?? [],
            'ishikawa' => $this->ishikawa ?? new stdClass,
            'root_cause_summary' => $this->root_cause_summary,
            'implementation_notes' => $this->implementation_notes,
            'validation_notes' => $this->validation_notes,
            'systemic_notes' => $this->systemic_notes,
            'effectiveness_check_date' => $this->effectiveness_check_date?->toDateString(),
            'verification_outcome' => $this->verification_outcome,
            'verification_notes' => $this->verification_notes,
            'signed_off_by' => $this->signed_off_by,
            'signed_off_at' => $this->signed_off_at?->toIso8601String(),
            'closed_at' => $this->closed_at?->toIso8601String(),
            'ncrs' => $this->whenLoaded('ncrs', fn (): array => $this->ncrs->map(static fn (QiNcr $ncr): array => [
                'id' => $ncr->id,
                'number' => $ncr->number,
                'title' => $ncr->title,
                'severity' => $ncr->severity,
                'status' => $ncr->status,
            ])->all()),
            'actions' => $this->whenLoaded('actions', fn (): array => $this->actions->map(static fn (QiEightDAction $action): array => [
                'id' => $action->id,
                'kind' => $action->kind,
                'description' => $action->description,
                'assignee_id' => $action->assignee_id,
                'due_date' => $action->due_date?->toDateString(),
                'status' => $action->status,
                'completed_at' => $action->completed_at?->toIso8601String(),
                'is_overdue' => $action->due_date !== null && in_array($action->status, ['open', 'in_progress'], true) && $action->due_date->endOfDay()->isPast(),
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
