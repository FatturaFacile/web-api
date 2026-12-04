<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Validate a selection of courses without saving it.
 */
final class PreviewStudyPlanRequest extends FormRequest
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
            'course_ids' => ['present', 'array', 'max:200'],
            'course_ids.*' => ['uuid'],
        ];
    }
}
