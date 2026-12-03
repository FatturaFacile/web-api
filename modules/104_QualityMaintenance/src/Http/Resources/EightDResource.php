<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityMaintenance\Models\EightDReport;

/**
 * @mixin EightDReport
 */
final class EightDResource extends QmcResource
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
            'origin' => $this->origin,
            'kind' => $this->kind,
            'current_discipline' => $this->current_discipline,
            'status' => $this->status,
            'leader_id' => $this->leader_id,
            'target_date' => $this->day($this->target_date),
            'is_overdue' => in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast(),
            'd1_team' => $this->d1_team,
            'd2_problem' => $this->d2_problem,
            'd3_containment' => $this->d3_containment,
            'd4_root_cause' => $this->d4_root_cause,
            'd5_notes' => $this->d5_notes,
            'd6_notes' => $this->d6_notes,
            'd7_prevention' => $this->d7_prevention,
            'd8_closure' => $this->d8_closure,
            'effectiveness_verified_at' => $this->stamp($this->effectiveness_verified_at),
            'effectiveness_result' => $this->effectiveness_result,
            'effectiveness_notes' => $this->effectiveness_notes,
            'opened_by' => $this->opened_by,
            'closed_at' => $this->stamp($this->closed_at),
            'cancelled_at' => $this->stamp($this->cancelled_at),
            'cancel_reason' => $this->cancel_reason,
            'created_at' => $this->stamp($this->created_at),
            'actions_count' => $this->relationLoaded('actions') ? $this->actions->count() : ($this->actions_count ?? null),
            'actions' => $this->when($this->relationLoaded('actions'), fn () => EightDActionResource::collection($this->actions)),
            'ncrs' => $this->when($this->relationLoaded('ncrs'), fn (): array => $this->ncrs->map(static fn (QmsNonconformity $ncr): array => [
                'id' => $ncr->id,
                'number' => $ncr->number,
                'title' => $ncr->title,
                'severity' => $ncr->severity,
                'status' => $ncr->status,
            ])->values()->all()),
        ];
    }
}
