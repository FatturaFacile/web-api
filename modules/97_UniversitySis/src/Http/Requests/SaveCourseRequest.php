<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversitySis\Domain\Enums\CourseCategory;

/**
 * Create (POST) or change (PUT) a course of the catalog.
 */
final class SaveCourseRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'degree_program_id' => [$required, 'uuid'],
            'code' => [$required, 'string', 'max:40'],
            'name' => [$required, 'string', 'max:160'],
            'ssd' => ['nullable', 'string', 'max:20'],
            'cfu_ects' => [$required, 'integer', 'between:1,60'],
            'workload_hours' => ['nullable', 'integer', 'between:1,1800'],
            'academic_year' => ['sometimes', 'integer', 'between:1,8'],
            'semester' => ['sometimes', 'integer', 'between:1,2'],
            'taf_or_category' => [$required, Rule::enum(CourseCategory::class)],
            'is_mandatory' => ['sometimes', 'boolean'],
            'teacher_id' => ['nullable', 'uuid'],
            'teacher_name' => ['nullable', 'string', 'max:160'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
