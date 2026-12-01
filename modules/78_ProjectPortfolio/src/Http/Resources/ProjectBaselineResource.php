<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ProjectPortfolio\Models\ProjectBaseline;

/** @mixin ProjectBaseline */
final class ProjectBaselineResource extends JsonResource
{
    /** @return array<string, mixed> */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'project_id' => $this->project_id,
            'baseline_number' => $this->baseline_number,
            'name' => $this->name,
            'captured_at' => $this->captured_at->toIso8601String(),
            'captured_by' => $this->captured_by,
            'snapshot_json' => $this->snapshot_json,
        ];
    }
}
