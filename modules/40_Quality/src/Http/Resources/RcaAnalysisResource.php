<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Quality\Models\QmsRcaAnalysis;

/**
 * A root cause analysis (5 Whys, Ishikawa or 8D) with its structured content.
 *
 * @mixin QmsRcaAnalysis
 */
final class RcaAnalysisResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'nonconformity_id' => $this->nonconformity_id,
            'method' => $this->method,
            'problem_statement' => $this->problem_statement,
            'root_cause' => $this->root_cause,
            'verification_notes' => $this->verification_notes,
            'content' => $this->content,
            'status' => $this->status,
            'created_by' => $this->created_by,
            'concluded_at' => $this->concluded_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
