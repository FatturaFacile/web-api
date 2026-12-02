<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\FxSource;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns\FxPricingRules;

/**
 * Create or replace a currency price list: peg source, currencies, FX rate and source, markup, rounding profile, minimum margin and the FX clause.
 */
final class SaveCurrencyPriceListRequest extends FormRequest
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
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/'],
            'name' => ['required', 'string', 'max:160'],
            'peg_source_type' => ['required', Rule::enum(PegSourceType::class)],
            'base_price_list_id' => ['nullable', 'required_if:peg_source_type,BASE_PRICE_LIST', 'uuid', $this->inTenant('price_lists')],
            'base_currency' => ['required', 'string', Rule::in($this->currencies())],
            'target_currency' => ['required', 'string', Rule::in($this->currencies()), 'different:base_currency'],
            'pegged_fx_rate' => ['required', 'numeric', 'gt:0', 'max:1000000'],
            'fx_source' => ['required', Rule::enum(FxSource::class)],
            'markup_percentage' => ['nullable', 'numeric', 'min:-99.9999', 'max:1000'],
            'rounding_profile_id' => ['nullable', 'uuid', $this->roundingProfile()],
            'min_margin_percentage' => ['nullable', 'numeric', 'min:0', 'max:99.9999'],
            'fx_clause_enabled' => ['nullable', 'boolean'],
            'fx_clause_threshold_pct' => ['nullable', 'numeric', 'gt:0', 'max:100'],
            'fx_clause_template_key' => ['nullable', 'string', 'max:120', 'regex:/^PDF\.QUOTE\.FX_CLAUSE\.[A-Z0-9_]+$/'],
            'valid_from' => ['nullable', 'date'],
            'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
