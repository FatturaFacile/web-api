<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Request the assignment of a thesis.
 */
final class RequestThesisRequest extends FormRequest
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
            'thesis_title' => ['required', 'string', 'max:255'],
            'supervisor_teacher_id' => ['nullable', 'uuid'],
            'co_supervisor_name' => ['nullable', 'string', 'max:160'],
        ];
    }
}
