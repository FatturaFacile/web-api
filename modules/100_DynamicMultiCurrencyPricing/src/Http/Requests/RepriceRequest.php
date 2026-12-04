<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns\FxPricingRules;

/**
 * Preview or apply the guided bulk repricing of a price list: the new pegged rate (the latest spot rate of the FX source when omitted), whether the
 * manual overrides are kept or recalculated, and the proposal the run closes.
 */
final class RepriceRequest extends FormRequest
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
            'new_fx_rate' => ['nullable', 'numeric', 'gt:0', 'max:1000000'],
            'preserve_manual_overrides' => ['nullable', 'boolean'],
            'proposal_id' => ['nullable', 'uuid', $this->inTenant('fx_corridor_breach_proposals')],
        ];
    }
}
