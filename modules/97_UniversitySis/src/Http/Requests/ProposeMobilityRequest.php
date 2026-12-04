<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversitySis\Domain\Enums\MobilityProgramme;

/**
 * Propose an Erasmus+ / SEMP learning agreement (OLA).
 */
final class ProposeMobilityRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'programme' => ['required', Rule::enum(MobilityProgramme::class)],
            'host_institution_name' => ['required', 'string', 'max:190'],
            'host_country' => ['required', 'string', 'size:2'],
            'academic_year' => ['required', 'string', 'regex:/^\d{4}\/\d{4}$/'],
            'semester' => ['sometimes', 'integer', 'between:1,2'],
            'ola' => ['required', 'array'],
            'ola.start_date' => ['nullable', 'date'],
            'ola.end_date' => ['nullable', 'date', 'after_or_equal:ola.start_date'],
            'ola.host_courses' => ['required', 'array', 'min:1', 'max:40'],
            'ola.host_courses.*.code' => ['required', 'string', 'max:40'],
            'ola.host_courses.*.name' => ['required', 'string', 'max:190'],
            'ola.host_courses.*.ects' => ['required', 'numeric', 'between:0.5,60'],
            'ola.mappings' => ['required', 'array', 'min:1', 'max:40'],
            'ola.mappings.*.host_code' => ['required', 'string', 'max:40'],
            'ola.mappings.*.home_course_id' => ['required', 'uuid'],
            'ects_grade_conversion_table' => ['nullable', 'array'],
            'ects_grade_conversion_table.*' => ['numeric', 'between:0,30'],
        ];
    }
}
