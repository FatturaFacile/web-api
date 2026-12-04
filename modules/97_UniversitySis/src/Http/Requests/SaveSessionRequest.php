<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Create (POST) or change (PUT) an exam session.
 */
final class SaveSessionRequest extends FormRequest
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
            'course_module_id' => [$required, 'uuid'],
            'academic_year' => [$required, 'string', 'regex:/^\d{4}\/\d{4}$/'],
            'session_name' => [$required, 'string', 'max:120'],
            'exam_date' => [$required, 'date'],
            'room' => ['nullable', 'string', 'max:60'],
            'commission_president_id' => ['nullable', 'uuid'],
            'commission_members' => ['nullable', 'array', 'max:12'],
            'commission_members.*.name' => ['required', 'string', 'max:160'],
            'commission_members.*.role' => ['nullable', 'string', 'max:40'],
            'commission_members.*.user_id' => ['nullable', 'uuid'],
            'decision_window_days' => ['nullable', 'integer', 'between:1,60'],
        ];
    }
}
