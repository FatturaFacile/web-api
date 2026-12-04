<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IntellectualProperty\Domain\Enums\IpCurrency;
use Modules\IntellectualProperty\Domain\Enums\TaxRegime;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Compute or save the Patent Box ledger of a family, a fiscal year and a regime. Cost buckets and incomes left empty come from the ERP (timesheets, fixed
 * assets, royalty statements).
 */
final class PatentBoxRequest extends FormRequest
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
            'ip_family_id' => ['required', 'uuid', $this->existsInTenant('ip_families')],
            'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'tax_regime' => ['required', Rule::enum(TaxRegime::class)],
            'currency' => ['nullable', Rule::enum(IpCurrency::class)],
            'qualifying_rd_internal_costs' => ['nullable', 'numeric', 'min:0'],
            'qualifying_rd_unrelated_outsourced_costs' => ['nullable', 'numeric', 'min:0'],
            'non_qualifying_related_party_rd_costs' => ['nullable', 'numeric', 'min:0'],
            'ip_acquisition_costs' => ['nullable', 'numeric', 'min:0'],
            'eligible_ip_gross_income' => ['nullable', 'numeric', 'min:0'],
            'eligible_ip_net_profit' => ['nullable', 'numeric', 'min:0'],
            'ch_cantonal_relief_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
