<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\ExamSession;

/**
 * An exam session with its commission and the FEQ seal.
 *
 * @mixin ExamSession
 */
final class ExamSessionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'course_module_id' => $this->course_module_id,
            'academic_year' => $this->academic_year,
            'session_name' => $this->session_name,
            'exam_date' => $this->exam_date->toIso8601String(),
            'room' => $this->room,
            'commission_president_id' => $this->commission_president_id,
            'commission_members_json' => $this->commission_members_json,
            'status' => $this->status->value,
            'decision_window_days' => $this->decision_window_days,
            'grades_published_at' => $this->grades_published_at?->toIso8601String(),
            'feq_signature_hash' => $this->feq_signature_hash,
            'feq_signed_at' => $this->feq_signed_at?->toIso8601String(),
            'feq_signer_certificate_meta' => $this->feq_signer_certificate_meta,
            'course' => $this->whenLoaded('course', fn (): CourseResource => new CourseResource($this->course)),
        ];
    }
}
