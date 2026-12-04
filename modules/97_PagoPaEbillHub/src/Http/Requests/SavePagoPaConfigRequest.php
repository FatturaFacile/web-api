<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaProvider;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaTransport;
use Modules\PagoPaEbillHub\Domain\Enums\SplitKind;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;

/**
 * Create or change a creditor institution. The secrets are write-only: a missing secret keeps the stored one.
 */
final class SavePagoPaConfigRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $ignore = $this->route('id');

        return [
            'company_id' => ['nullable', 'uuid', $this->inTenant('companies')],
            'creditor_fiscal_code' => [$required, 'string', 'regex:/^\d{11}$/'],
            'creditor_name' => [$required, 'string', 'max:160'],
            'station_id' => [$required, 'string', 'max:40', Rule::unique('pagopa_intermediary_configs', 'station_id')->where('tenant_id', $this->tenantId())->where('creditor_fiscal_code', (string) $this->input('creditor_fiscal_code'))->ignore($ignore)],
            'intermediary_id' => [$required, 'string', 'max:40'],
            'application_code' => ['sometimes', 'string', 'regex:/^\d{2}$/'],
            'aux_digit' => [$required, Rule::enum(AuxDigit::class)],
            'segregation_code' => ['nullable', 'string', 'regex:/^\d{2}$/', Rule::requiredIf(fn (): bool => (string) $this->input('aux_digit') === AuxDigit::Aux3->value)],
            'cbill_code' => ['nullable', 'string', 'max:8', 'regex:/^[A-Za-z0-9]+$/'],
            'transport' => ['sometimes', Rule::enum(PagoPaTransport::class)],
            'provider' => ['sometimes', Rule::enum(PagoPaProvider::class)],
            'gpd_base_url' => ['nullable', 'url:https', 'max:255'],
            'aca_base_url' => ['nullable', 'url:https', 'max:255'],
            'fdr_base_url' => ['nullable', 'url:https', 'max:255'],
            'api_key' => ['nullable', 'string', 'max:500'],
            'mtls_certificate_pem' => ['nullable', 'string', 'max:20000'],
            'mtls_private_key_pem' => ['nullable', 'string', 'max:20000'],
            'app_io_service_id' => ['nullable', 'string', 'max:80'],
            'app_io_api_key' => ['nullable', 'string', 'max:500'],
            'default_iban' => ['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/'],
            'secondary_iban' => ['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/'],
            'split_rules' => ['nullable', 'array', 'max:4'],
            'split_rules.*.iban' => ['required', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/'],
            'split_rules.*.label' => ['nullable', 'string', 'max:80'],
            'split_rules.*.kind' => ['required', Rule::enum(SplitKind::class)],
            'split_rules.*.percentage' => ['nullable', 'numeric', 'gt:0', 'lt:100'],
            'split_rules.*.amount_cents' => ['nullable', 'integer', 'gt:0'],
            'webhook_secret' => ['nullable', 'string', 'min:16', 'max:200'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
