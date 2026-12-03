<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\ThesisGraduation;

/**
 * A thesis and graduation workflow.
 *
 * @mixin ThesisGraduation
 */
final class ThesisResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'student_career_id' => $this->student_career_id,
            'thesis_title' => $this->thesis_title,
            'supervisor_teacher_id' => $this->supervisor_teacher_id,
            'co_supervisor_name' => $this->co_supervisor_name,
            'status' => $this->status->value,
            'plagiarism_similarity_score' => $this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score,
            'plagiarism_checked_at' => $this->plagiarism_checked_at?->toIso8601String(),
            'pdfa_sha256' => $this->pdfa_sha256,
            'has_pdfa' => $this->pdfa_file_path !== null,
            'supervisor_approved_at' => $this->supervisor_approved_at?->toIso8601String(),
            'graduation_session_date' => $this->graduation_session_date?->toDateString(),
            'starting_weighted_base_110' => $this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110,
            'commission_bonus_points' => $this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points,
            'commission_laude' => $this->commission_laude,
            'final_grade_display' => $this->final_grade_display,
            'final_grade_numeric' => $this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric,
            'virtual_stamp_duty_auth' => $this->virtual_stamp_duty_auth,
            'minutes_closed_at' => $this->minutes_closed_at?->toIso8601String(),
        ];
    }
}
