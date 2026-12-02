<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\StudyPlan;

/**
 * An individual study plan with its validation diagnostics.
 *
 * @mixin StudyPlan
 */
final class StudyPlanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'student_career_id' => $this->student_career_id,
            'academic_year' => $this->academic_year,
            'status' => $this->status->value,
            'curriculum' => $this->curriculum,
            'selected_course_ids' => $this->selected_course_ids,
            'total_credits' => $this->total_credits,
            'validation_diagnostics' => $this->validation_diagnostics,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'decided_at' => $this->decided_at?->toIso8601String(),
            'rejection_reason' => $this->rejection_reason,
        ];
    }
}
