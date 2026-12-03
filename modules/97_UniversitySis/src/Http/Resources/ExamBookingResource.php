<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\ExamBooking;

/**
 * A booking of a student to an exam session.
 *
 * @mixin ExamBooking
 */
final class ExamBookingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'exam_session_id' => $this->exam_session_id,
            'student_career_id' => $this->student_career_id,
            'anvur_survey_completed' => $this->anvur_survey_completed,
            'booking_status' => $this->booking_status->value,
            'raw_grade' => $this->raw_grade === null ? null : (float) $this->raw_grade,
            'grade_label' => $this->grade_label,
            'cum_laude' => $this->cum_laude,
            'is_passed' => $this->is_passed,
            'student_decision' => $this->student_decision->value,
            'decision_deadline_at' => $this->decision_deadline_at?->toIso8601String(),
            'decided_at' => $this->decided_at?->toIso8601String(),
            'student' => $this->whenLoaded('career', fn (): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name]),
            'session' => $this->whenLoaded('session', fn (): ExamSessionResource => new ExamSessionResource($this->session)),
        ];
    }
}
