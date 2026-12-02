<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Inline edit of an item of a currency price list: a changed price becomes a manual override; the minimum margin of the item can be set apart.
 */
final class UpdateCurrencyPriceListItemRequest extends FormRequest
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
        return [
            'unit_price' => ['sometimes', 'numeric', 'gt:0', 'max:999999999'],
            'min_margin_override_pct' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:99.9999'],
        ];
    }
}
