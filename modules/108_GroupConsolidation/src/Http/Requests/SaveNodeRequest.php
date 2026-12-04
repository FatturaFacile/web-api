<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;

/**
 * Create or change a node of the ownership tree.
 */
final class SaveNodeRequest extends FormRequest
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
        $presence = $this->isMethod('PUT') || $this->isMethod('PATCH') ? 'sometimes' : 'required';

        return [
            'parent_node_id' => ['nullable', 'uuid'],
            'code' => [$presence, 'string', 'max:40'],
            'name' => [$presence, 'string', 'max:160'],
            'company_tenant_id' => ['nullable', 'uuid'],
            'country' => [$presence, 'string', 'size:2'],
            'functional_currency' => [$presence, Rule::in(['CHF', 'EUR', 'USD', 'GBP'])],
            'direct_ownership_pct' => ['nullable', 'numeric', 'gt:0', 'max:100'],
            'consolidation_method' => ['nullable', Rule::in(ConsolidationMethod::values())],
            'acquisition_date' => ['nullable', 'date_format:Y-m-d'],
            'acquisition_cost' => ['sometimes', 'numeric', 'min:0'],
            'net_equity_at_acquisition' => ['sometimes', 'numeric'],
            'fair_value_stepup' => ['sometimes', 'numeric', 'min:0'],
            'goodwill_policy' => ['sometimes', Rule::in(GoodwillPolicy::values())],
            'goodwill_amortization_years' => ['nullable', 'integer', 'between:5,10'],
            'tax_rate_pct' => ['sometimes', 'numeric', 'between:0,100'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function nodeData(): array
    {
        $data = $this->validated();

        if (isset($data['country'])) {
            $data['country'] = strtoupper((string) $data['country']);
        }

        foreach (['direct_ownership_pct', 'consolidation_method'] as $optional) {
            if (array_key_exists($optional, $data) && $data[$optional] === null) {
                unset($data[$optional]);
            }
        }

        return $data;
    }
}
