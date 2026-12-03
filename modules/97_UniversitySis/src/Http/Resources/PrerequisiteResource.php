<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\ExamPrerequisite;

/**
 * An edge of the prerequisite matrix.
 *
 * @mixin ExamPrerequisite
 */
final class PrerequisiteResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'degree_program_id' => $this->degree_program_id,
            'course_module_id' => $this->course_module_id,
            'prerequisite_course_module_id' => $this->prerequisite_course_module_id,
            'rule_type' => $this->rule_type->value,
        ];
    }
}
