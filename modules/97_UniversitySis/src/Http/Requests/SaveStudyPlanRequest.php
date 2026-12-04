<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Create (POST) or change (PUT) the draft of an individual study plan.
 */
final class SaveStudyPlanRequest extends FormRequest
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
            'academic_year' => [$required, 'string', 'regex:/^\d{4}\/\d{4}$/'],
            'curriculum' => ['nullable', 'string', 'max:120'],
            'course_ids' => ['required', 'array', 'max:200'],
            'course_ids.*' => ['uuid'],
        ];
    }
}
