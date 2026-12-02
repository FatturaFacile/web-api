<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Transcript of records received from the host institution.
 */
final class TranscriptOfRecordsRequest extends FormRequest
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
            'issued_at' => ['nullable', 'date'],
            'courses' => ['required', 'array', 'min:1', 'max:60'],
            'courses.*.host_code' => ['required', 'string', 'max:40'],
            'courses.*.name' => ['nullable', 'string', 'max:190'],
            'courses.*.ects' => ['required', 'numeric', 'between:0.5,60'],
            'courses.*.ects_grade' => ['required', 'in:A,B,C,D,E,F'],
        ];
    }
}
