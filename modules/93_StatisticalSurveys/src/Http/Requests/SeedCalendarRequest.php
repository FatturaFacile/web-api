<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StatisticalSurveys\Domain\Enums\Authority;

/**
 * Generate the statutory obligations of a year for the Swiss and/or Italian surveys.
 */
final class SeedCalendarRequest extends FormRequest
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
            'year' => ['required', 'integer', 'between:2000,2100'],
            'authorities' => ['sometimes', 'array', 'min:1'],
            'authorities.*' => ['string', Rule::enum(Authority::class)],
            'legal_entity_id' => ['nullable', 'uuid'],
            'include_all' => ['sometimes', 'boolean'],
        ];
    }
}
