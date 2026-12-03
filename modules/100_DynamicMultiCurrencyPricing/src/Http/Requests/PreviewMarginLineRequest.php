<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns\FxPricingRules;

/**
 * The margin of a line being typed in a quote or order (nothing is stored): live feedback before the line is saved.
 */
final class PreviewMarginLineRequest extends FormRequest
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
        return [
            'product_id' => ['required', 'uuid', $this->inTenant('products')],
            'currency' => ['required', 'string', Rule::in($this->currencies())],
            'unit_price' => ['required', 'numeric', 'min:0', 'max:999999999'],
            'discount_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'price_list_id' => ['nullable', 'uuid'],
        ];
    }
}
