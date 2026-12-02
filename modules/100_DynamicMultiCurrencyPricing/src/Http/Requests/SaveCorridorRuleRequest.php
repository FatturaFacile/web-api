<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The FX corridor of a currency price list: reference rate, tolerances and the days outside the corridor that raise a proposal.
 */
final class SaveCorridorRuleRequest extends FormRequest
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
            'reference_fx_rate' => ['required', 'numeric', 'gt:0', 'max:1000000'],
            'lower_tolerance_pct' => ['required', 'numeric', 'gt:0', 'lt:100'],
            'upper_tolerance_pct' => ['required', 'numeric', 'gt:0', 'max:1000'],
            'consecutive_breach_days_threshold' => ['required', 'integer', 'min:1', 'max:60'],
            'auto_propose_recalculation' => ['nullable', 'boolean'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
