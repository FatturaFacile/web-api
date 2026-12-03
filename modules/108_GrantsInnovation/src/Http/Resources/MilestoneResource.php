<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\Milestone;

/**
 * @mixin Milestone
 */
final class MilestoneResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'project_id' => filled($this->project_id) ? (string) $this->project_id : null,
            'code' => $this->code,
            'title' => $this->title,
            'due_date' => $this->due_date?->toDateString(),
            'cash_budget' => is_numeric($this->cash_budget) ? (float) $this->cash_budget : null,
            'in_kind_budget' => is_numeric($this->in_kind_budget) ? (float) $this->in_kind_budget : null,
            'status' => $this->status,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
