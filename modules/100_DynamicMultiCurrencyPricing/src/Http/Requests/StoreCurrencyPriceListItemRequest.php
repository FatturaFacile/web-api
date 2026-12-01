<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns\FxPricingRules;

/**
 * Add one product to a currency price list at a manual price.
 */
final class StoreCurrencyPriceListItemRequest extends FormRequest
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
            'unit_price' => ['required', 'numeric', 'gt:0', 'max:999999999'],
            'min_margin_override_pct' => ['nullable', 'numeric', 'min:0', 'max:99.9999'],
        ];
    }
}
