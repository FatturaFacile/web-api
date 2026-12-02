<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\TranscriptRecord;

/**
 * An entry of the electronic booklet.
 *
 * @mixin TranscriptRecord
 */
final class TranscriptRecordResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'student_career_id' => $this->student_career_id,
            'course_module_id' => $this->course_module_id,
            'exam_session_id' => $this->exam_session_id,
            'credits_cfu_ects' => $this->credits_cfu_ects,
            'grade_numeric' => (float) $this->grade_numeric,
            'grade_display' => $this->grade_display,
            'cum_laude' => $this->cum_laude,
            'recorded_date' => $this->recorded_date->toDateString(),
            'origin' => $this->origin->value,
            'feq_verification_hash' => $this->feq_verification_hash,
            'course' => $this->whenLoaded('course', fn (): CourseResource => new CourseResource($this->course)),
        ];
    }
}
