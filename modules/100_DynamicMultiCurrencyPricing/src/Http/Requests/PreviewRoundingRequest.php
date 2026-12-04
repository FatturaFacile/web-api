<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns\FxPricingRules;

/**
 * Live rounding test: an amount against a stored profile (`rounding_profile_id`) or against the rules typed in the form.
 */
final class PreviewRoundingRequest extends FormRequest
{
    use FxPricingRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $definition = $this->roundingDefinitionRules();
        $definition['strategy'] = ['required_without:rounding_profile_id', 'nullable', $definition['strategy'][1]];

        return [
            'amount' => ['required', 'numeric', 'min:0', 'max:999999999'],
            'rounding_profile_id' => ['nullable', 'uuid', $this->roundingProfile()],
        ] + $definition;
    }
}
