<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\Services\SequencePatternRenderer;
use Modules\MultiBranch\Models\SectionalDocumentSequence;

/**
 * @mixin SectionalDocumentSequence
 */
final class SequenceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $branch = $this->relationLoaded('branch') ? $this->branch : null;
        $activity = $this->relationLoaded('vatActivity') ? $this->vatActivity : null;

        return [
            'id' => $this->id,
            'branch_id' => $this->branch_id,
            'branch_code' => $branch?->branch_code,
            'separate_vat_activity_art36_id' => $this->separate_vat_activity_art36_id,
            'activity_code' => $activity?->activity_code,
            'document_type' => $this->document_type->value,
            'fiscal_year' => $this->fiscal_year,
            'prefix_pattern' => $this->prefix_pattern,
            'padding_length' => $this->padding_length,
            'current_last_number' => $this->current_last_number,
            'last_issued_document_date' => $this->last_issued_document_date?->format('Y-m-d'),
            'strict_chronological_lock' => $this->strict_chronological_lock,
            'sdi_series_code' => $this->sdi_series_code,
            'last_formatted_number' => $this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number),
            'next_formatted_number' => $this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number + 1),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }

    private function render(?string $branchCode, ?string $activityCode, int $number): ?string
    {
        if ($branchCode === null || $number < 1) {
            return null;
        }

        try {
            return SequencePatternRenderer::render($this->prefix_pattern, $this->fiscal_year, $branchCode, $activityCode, $number, $this->padding_length);
        } catch (MultiBranchRuleViolation) {
            return null;
        }
    }
}
