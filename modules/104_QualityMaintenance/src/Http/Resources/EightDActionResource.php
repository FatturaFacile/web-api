<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\EightDAction;

/**
 * @mixin EightDAction
 */
final class EightDActionResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'eight_d_id' => $this->eight_d_id,
            'discipline' => $this->discipline,
            'type' => $this->type,
            'title' => $this->title,
            'description' => $this->description,
            'assignee_id' => $this->assignee_id,
            'target_date' => $this->day($this->target_date),
            'is_overdue' => in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast(),
            'completed_at' => $this->stamp($this->completed_at),
            'evidence_document_id' => $this->evidence_document_id,
            'evidence_notes' => $this->evidence_notes,
            'status' => $this->status,
            'capa_action_id' => $this->capa_action_id,
        ];
    }
}
