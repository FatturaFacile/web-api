<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\CourseModule;

/**
 * A course of the catalog.
 *
 * @mixin CourseModule
 */
final class CourseResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'degree_program_id' => $this->degree_program_id,
            'code' => $this->code,
            'name' => $this->name,
            'ssd' => $this->ssd,
            'cfu_ects' => $this->cfu_ects,
            'workload_hours' => $this->workload_hours,
            'academic_year' => $this->academic_year,
            'semester' => $this->semester,
            'taf_or_category' => $this->taf_or_category->value,
            'is_mandatory' => $this->is_mandatory,
            'teacher_id' => $this->teacher_id,
            'teacher_name' => $this->teacher_name,
            'is_active' => $this->is_active,
        ];
    }
}
