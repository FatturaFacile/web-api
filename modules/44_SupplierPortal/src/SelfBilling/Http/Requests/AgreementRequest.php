<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\SelfBilling\Enums\FiscalRegime;
use Modules\SupplierPortal\SelfBilling\Enums\Frequency;
use Modules\SupplierPortal\SelfBilling\Enums\SourceType;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingPartyResolver;

/**
 * Creates or replaces (while it is a draft) a self-billing agreement. The numbering prefix and the agreement number are
 * unique inside the company; an Italian agreement states the document type, a Swiss one never does.
 */
final class AgreementRequest extends FormRequest
{
    use TenantScopedRules;

    /**
     * Access is decided by the module.access middleware and the policy.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();
        $ignore = (string) $this->route('id');

        return [
            'supplier_id' => ['required', 'uuid', $this->tenantOwns('suppliers')],
            'agreement_number' => ['nullable', 'string', 'max:40', Rule::unique('sp_self_billing_agreements', 'agreement_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore !== '' ? $ignore : null)],
            'fiscal_regime' => ['required', Rule::in(FiscalRegime::values())],
            'document_type' => ['nullable', 'required_if:fiscal_regime,IT', 'prohibited_if:fiscal_regime,CH', Rule::in(['TD01', 'TD20'])],
            'source_type' => ['required', Rule::in(SourceType::values())],
            'frequency' => ['required', Rule::in(Frequency::values())],
            'effective_from' => ['required', 'date_format:Y-m-d'],
            'effective_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from'],
            'series_prefix' => ['required', 'string', 'regex:/^[A-Za-z0-9]{1,8}$/', Rule::unique('sp_self_billing_agreements', 'series_prefix')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore !== '' ? $ignore : null)],
            'series_start_number' => ['nullable', 'integer', 'min:1', 'max:999999'],
            'series_yearly_reset' => ['nullable', 'boolean'],
            'series_padding' => ['nullable', 'integer', 'min:1', 'max:6'],
            'currency' => ['required', 'string', 'size:3'],
            'document_language' => ['nullable', Rule::in(SelfBillingPartyResolver::Languages)],
            'supplier_fiscal_regime' => ['nullable', 'regex:/^RF\d{2}$/'],
            'default_vat_rate' => ['nullable', 'required_if:source_type,SAL', 'numeric', 'min:0', 'max:100'],
            'default_vat_nature' => ['nullable', 'regex:/^N[1-7](\.[1-9])?$/'],
            'vat_legal_reference' => ['nullable', 'string', 'max:200'],
            'payment_terms_days' => ['nullable', 'integer', 'min:0', 'max:365'],
            'payment_terms_code' => ['nullable', 'string', 'max:30'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public function messages(): array
    {
        return [
            'series_prefix.regex' => __('self_billing.validation.series_prefix'),
            'series_prefix.unique' => __('self_billing.validation.series_prefix_taken'),
            'agreement_number.unique' => __('self_billing.validation.agreement_number_taken'),
            'document_type.required_if' => __('self_billing.validation.document_type_required'),
            'document_type.prohibited_if' => __('self_billing.validation.document_type_swiss'),
            'default_vat_rate.required_if' => __('self_billing.validation.default_vat_rate_required'),
            'default_vat_nature.regex' => __('self_billing.validation.vat_nature'),
            'supplier_fiscal_regime.regex' => __('self_billing.validation.supplier_fiscal_regime'),
        ];
    }
}
