<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Complete the anonymous ANVUR teaching evaluation of a course.
 */
final class CompleteSurveyRequest extends FormRequest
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
            'course_module_id' => ['required', 'uuid'],
            'academic_year' => ['required', 'string', 'regex:/^\d{4}\/\d{4}$/'],
            'answers' => ['required', 'array', 'min:1', 'max:40'],
            'answers.*' => ['nullable', 'max:1000'],
        ];
    }
}
