<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Domain\Enums\AllocationDriver;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Enums\JurisdictionAxis;
use Modules\TransferPricing\Domain\Enums\ServiceCategory;
use Modules\TransferPricing\Domain\Enums\TpMethod;

/**
 * Create or change an intercompany agreement. The provider is always the active entity; the status and the attachment have their own actions.
 */
final class SaveAgreementRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'group_id' => ['nullable', 'uuid'],
            'provider_company_id' => ['nullable', 'uuid'],
            'recipient_company_id' => ['nullable', 'uuid'],
            'recipient_tenant_id' => [$required, 'uuid', 'exists:tenants,id', Rule::notIn([(string) $tenantId])],
            'recipient_contact_id' => ['nullable', 'uuid'],
            'contract_code' => [$required, 'string', 'max:40', Rule::unique('tp_intercompany_agreements', 'contract_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'title' => [$required, 'string', 'max:200'],
            'service_category' => [$required, Rule::enum(ServiceCategory::class)],
            'tp_method' => [$required, Rule::enum(TpMethod::class)],
            'markup_percentage' => [$required, 'numeric', 'min:0', 'max:100'],
            'allocation_driver' => [$required, Rule::enum(AllocationDriver::class)],
            'driver_certified_values' => ['nullable', 'array'],
            'driver_certified_values.value' => ['nullable', 'numeric', 'min:0'],
            'driver_certified_values.certified_by' => ['nullable', 'string', 'max:160'],
            'driver_certified_values.certified_at' => ['nullable', 'date'],
            'driver_certified_values.period' => ['nullable', 'string', 'max:60'],
            'driver_certified_values.source' => ['nullable', 'string', 'max:255'],
            'benefit_test_description' => ['nullable', 'string', 'max:5000'],
            'shared_cost_center_ids' => ['nullable', 'array'],
            'shared_cost_center_ids.*' => ['uuid'],
            'classification_rules' => ['nullable', 'array', 'max:50'],
            'classification_rules.*.classification' => ['required', Rule::enum(CostClassification::class)],
            'classification_rules.*.match' => ['required', 'array', 'min:1'],
            'classification_rules.*.match.cost_center_id' => ['nullable', 'uuid'],
            'classification_rules.*.match.nature_type' => ['nullable', 'string', 'max:40'],
            'classification_rules.*.match.source_type' => ['nullable', 'string', 'max:40'],
            'classification_rules.*.match.account_code' => ['nullable', 'string', 'max:40'],
            'classification_rules.*.match.keyword' => ['nullable', 'string', 'max:120'],
            'currency' => ['nullable', Rule::in(['CHF', 'EUR'])],
            'vat_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'jurisdiction_axis' => ['nullable', Rule::enum(JurisdictionAxis::class)],
            'effective_from' => [$required, 'date'],
            'effective_to' => ['nullable', 'date', 'after_or_equal:effective_from'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
