<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Switch a career to another degree program, recognizing the passed exams.
 */
final class SwitchProgramRequest extends FormRequest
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
            'degree_program_id' => ['required', 'uuid'],
            'recognitions' => ['sometimes', 'array', 'max:200'],
            'recognitions.*.from_course_id' => ['required', 'uuid'],
            'recognitions.*.to_course_id' => ['required', 'uuid'],
        ];
    }
}
