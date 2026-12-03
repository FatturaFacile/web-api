<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Domain\Enums\JurisdictionAxis;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;
use Modules\TransferPricing\Domain\Enums\ServiceCategory;
use Modules\TransferPricing\Domain\Enums\TpMethod;

/**
 * Create or change a benchmark study: min <= Q1 <= median <= Q3 <= max.
 */
final class SaveBenchmarkRequest extends FormRequest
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
            'service_category' => [$required, Rule::enum(ServiceCategory::class)],
            'tp_method' => [$required, Rule::enum(TpMethod::class)],
            'profit_level_indicator' => [$required, Rule::enum(ProfitLevelIndicator::class)],
            'fiscal_year' => [$required, 'integer', 'min:2000', 'max:2100'],
            'jurisdiction_axis' => [$required, Rule::enum(JurisdictionAxis::class)],
            'study_reference' => [$required, 'string', 'max:255'],
            'sample_size' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'min_value' => [$required, 'numeric', 'min:-1000', 'max:100000'],
            'q1_value' => [$required, 'numeric', 'gte:min_value', 'max:100000'],
            'median_value' => [$required, 'numeric', 'gte:q1_value', 'max:100000'],
            'q3_value' => [$required, 'numeric', 'gte:median_value', 'max:100000'],
            'max_value' => [$required, 'numeric', 'gte:q3_value', 'max:100000'],
            'notes' => ['nullable', 'string', 'max:5000'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
