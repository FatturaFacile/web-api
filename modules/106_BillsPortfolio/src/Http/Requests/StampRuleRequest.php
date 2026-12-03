<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BillsPortfolio\Domain\Enums\EffectType;

/**
 * A stamp duty rule of the company (it overrides the global default of the country and instrument).
 */
final class StampRuleRequest extends FormRequest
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
            'country' => [$required, 'string', 'size:2', 'alpha'],
            'effect_type' => [$required, Rule::in([EffectType::PAGHERO->value, EffectType::TRATTA_ACCETTATA->value, EffectType::CAMBIALE_PASSIVA->value])],
            'rate_per_mille' => [$required, 'numeric', 'min:0', 'max:100'],
            'rounding_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'min_amount' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'valid_from' => ['nullable', 'date_format:Y-m-d'],
            'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'],
            'is_active' => ['nullable', 'boolean'],
            'legal_reference' => ['nullable', 'string', 'max:160'],
        ];
    }

    protected function prepareForValidation(): void
    {
        if (is_string($this->input('country'))) {
            $this->merge(['country' => strtoupper((string) $this->input('country'))]);
        }
    }
}
