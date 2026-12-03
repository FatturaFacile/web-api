<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Enums\CheckType;
use Modules\QualityInspection\Domain\Enums\SamplingMethod;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Domain\Services\AqlSamplingPlan;

/**
 * Creates or changes a control plan with its parameters. A PUT only validates the fields it sends.
 */
final class SaveControlPlanRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        $required = $this->isMethod('PUT') ? 'sometimes' : 'required';

        return [
            'code' => [$this->isMethod('PUT') ? 'prohibited' : 'required', 'string', 'max:40'],
            'name' => [$required, 'string', 'max:190'],
            'product_id' => ['nullable', 'uuid', $this->ownRow('products')],
            'product_category_id' => ['nullable', 'uuid', 'exists:product_categories,id'],
            'trigger_stage' => [$required, Rule::in(TriggerStage::values())],
            'sampling_method' => [$required, Rule::in(SamplingMethod::values())],
            'sampling_every_n' => ['nullable', 'integer', 'min:1', 'max:100000'],
            'aql' => ['nullable', 'numeric', Rule::in(AqlSamplingPlan::AqlSeries)],
            'inspection_level' => ['sometimes', Rule::in(['I', 'II', 'III'])],
            'is_active' => ['sometimes', 'boolean'],
            'is_mandatory' => ['sometimes', 'boolean'],
            'instructions' => ['nullable', 'string', 'max:4000'],
            'parameters' => ['sometimes', 'array', 'max:200'],
            'parameters.*.name' => ['required', 'string', 'max:190'],
            'parameters.*.check_type' => ['required', Rule::in(CheckType::values())],
            'parameters.*.nominal_value' => ['nullable', 'numeric'],
            'parameters.*.lower_limit' => ['nullable', 'numeric'],
            'parameters.*.upper_limit' => ['nullable', 'numeric'],
            'parameters.*.unit' => ['nullable', 'string', 'max:20'],
            'parameters.*.is_critical' => ['sometimes', 'boolean'],
            'parameters.*.instrument_type' => ['nullable', 'string', 'max:80'],
            'parameters.*.sequence' => ['sometimes', 'integer', 'min:1'],
        ];
    }
}
