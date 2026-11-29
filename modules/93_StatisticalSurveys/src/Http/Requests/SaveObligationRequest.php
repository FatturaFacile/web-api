<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\Periodicity;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;

/**
 * Create (POST) or change (PUT) a survey obligation and its statutory deadline.
 */
final class SaveObligationRequest extends FormRequest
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
        $required = $this->isMethod('PUT') ? 'sometimes' : 'required';

        return [
            'legal_entity_id' => ['nullable', 'uuid'],
            'authority' => [$required, Rule::enum(Authority::class)],
            'survey_code' => [$required, Rule::enum(SurveyCode::class)],
            'periodicity' => [$required, Rule::enum(Periodicity::class)],
            'reference_year' => [$required, 'integer', 'between:2000,2100'],
            'reference_period' => [$required, 'string', 'max:20', 'regex:/^\d{4}(-Q[1-4]|-(0[1-9]|1[0-2]))?$/'],
            'mandatory_deadline' => [$required, 'date_format:Y-m-d'],
            'is_sanctionable' => ['sometimes', 'boolean'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
