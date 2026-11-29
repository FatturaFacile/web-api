<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\RoundingRule;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;

/**
 * Create (POST) or change (PUT) a mapping rule of the company: how a questionnaire field is extracted from the ledgers, payroll, assets and sales.
 */
final class SaveMappingRuleRequest extends FormRequest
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
            'authority' => [$required, Rule::enum(Authority::class)],
            'survey_code' => [$required, Rule::enum(SurveyCode::class)],
            'field_code' => [$required, 'string', 'max:80'],
            'source_domain' => [$required, Rule::enum(SourceDomain::class)],
            'source_filter_criteria' => ['nullable', 'array'],
            'aggregation_method' => [$required, Rule::enum(AggregationMethod::class)],
            'rounding_rule' => [$required, Rule::enum(RoundingRule::class)],
            'sign_multiplier' => [$required, 'integer', Rule::in([1, -1])],
        ];
    }
}
