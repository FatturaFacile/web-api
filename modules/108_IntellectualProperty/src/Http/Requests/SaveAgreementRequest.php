<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IntellectualProperty\Domain\Enums\AgreementDirection;
use Modules\IntellectualProperty\Domain\Enums\BillingFrequency;
use Modules\IntellectualProperty\Domain\Enums\Exclusivity;
use Modules\IntellectualProperty\Domain\Enums\GuaranteePeriod;
use Modules\IntellectualProperty\Domain\Enums\IpCurrency;
use Modules\IntellectualProperty\Domain\Enums\RoyaltyBasis;
use Modules\IntellectualProperty\Domain\Enums\TierMode;
use Modules\IntellectualProperty\Domain\Enums\WithholdingRegime;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Create or change a licensing agreement (in / out) with the royalty terms.
 */
final class SaveAgreementRequest extends FormRequest
{
    use TenantRules;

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
            'contract_code' => ['nullable', 'string', 'max:40', $this->uniqueInTenant('ip_licensing_agreements', 'contract_code')->ignore($this->route('id'))],
            'title' => ['required', 'string', 'max:255'],
            'direction' => ['required', Rule::enum(AgreementDirection::class)],
            'counterparty_id' => ['required', 'uuid', $this->existsInTenant('contacts')],
            'ip_family_ids' => ['nullable', 'array', 'max:200'],
            'ip_family_ids.*' => ['uuid'],
            'covered_product_skus' => ['nullable', 'array', 'max:500'],
            'covered_product_skus.*' => ['string', 'max:100'],
            'territory_codes' => ['nullable', 'array', 'max:250'],
            'territory_codes.*' => ['string', 'min:2', 'max:3'],
            'exclusivity' => ['required', Rule::enum(Exclusivity::class)],
            'effective_date' => ['required', 'date'],
            'expiration_date' => ['nullable', 'date', 'after:effective_date'],
            'royalty_basis' => ['required', Rule::enum(RoyaltyBasis::class)],
            'tier_mode' => ['nullable', Rule::enum(TierMode::class)],
            'royalty_rate_tiers' => ['required', 'array', 'min:1', 'max:20'],
            'royalty_rate_tiers.*.min' => ['required', 'numeric', 'min:0'],
            'royalty_rate_tiers.*.max' => ['nullable', 'numeric', 'min:0'],
            'royalty_rate_tiers.*.rate_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'royalty_rate_tiers.*.fixed_unit_amount' => ['nullable', 'numeric', 'min:0'],
            'deductible_items_config' => ['nullable', 'array'],
            'deductible_items_config.returns' => ['boolean'],
            'deductible_items_config.unconditional_discounts' => ['boolean'],
            'deductible_items_config.freight' => ['boolean'],
            'billing_frequency' => ['required', Rule::enum(BillingFrequency::class)],
            'minimum_guarantee_amount' => ['nullable', 'numeric', 'min:0'],
            'minimum_guarantee_period' => [Rule::requiredIf(fn (): bool => (float) $this->input('minimum_guarantee_amount') > 0), 'nullable', Rule::enum(GuaranteePeriod::class)],
            'upfront_advance_amount' => ['nullable', 'numeric', 'min:0'],
            'withholding_tax_regime' => ['required', Rule::enum(WithholdingRegime::class)],
            'withholding_tax_rate' => ['nullable', 'required_if:withholding_tax_regime,CUSTOM', 'numeric', 'min:0', 'max:100'],
            'currency' => ['required', Rule::enum(IpCurrency::class)],
        ];
    }

    /**
     * An absent guarantee amount is zero (no guarantee).
     */
    protected function prepareForValidation(): void
    {
        if ($this->input('minimum_guarantee_amount') === null || (float) $this->input('minimum_guarantee_amount') <= 0.0) {
            $this->merge(['minimum_guarantee_amount' => 0, 'minimum_guarantee_period' => null]);
        }
    }
}
