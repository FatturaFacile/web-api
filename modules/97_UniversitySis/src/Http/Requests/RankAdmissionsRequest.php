<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Rank the applicants of a cohort and admit them within the free seats.
 */
final class RankAdmissionsRequest extends FormRequest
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
            'cohort_year' => ['required', 'integer', 'between:1990,2100'],
            'seats' => ['required', 'integer', 'min:0', 'max:100000'],
        ];
    }
}
