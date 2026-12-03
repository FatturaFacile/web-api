<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns\FxPricingRules;

/**
 * Price the products of a currency price list from its base (the base price list or the cost).
 */
final class GenerateItemsRequest extends FormRequest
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
            'product_ids' => ['nullable', 'array', 'max:5000'],
            'product_ids.*' => ['uuid', $this->inTenant('products')],
            'overwrite_overrides' => ['nullable', 'boolean'],
        ];
    }
}
