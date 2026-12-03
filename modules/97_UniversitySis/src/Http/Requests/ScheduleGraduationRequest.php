<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Fix the date of the graduation session.
 */
final class ScheduleGraduationRequest extends FormRequest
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
            'graduation_session_date' => ['required', 'date_format:Y-m-d', 'after_or_equal:today'],
        ];
    }
}
