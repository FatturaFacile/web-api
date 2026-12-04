<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;

/**
 * Registers a company at OpenAPI.com (POST /{IT|FR|DE|BE}-configurations). The required members follow the specification of the country.
 */
final class StoreConfigurationRequest extends OpenApiInvoiceRequest
{
    private const array CREATE_KEYS = ['fiscal_id', 'vat_id', 'name', 'email', 'receipts', 'customer_invoice', 'supplier_invoice', 'e_receipts', 'legal_storage', 'merchant_address', 'stores', 'receipts_authentication', 'api_configurations', 'address'];

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $country = (string) $this->input('country');
        $tenantId = (string) app(TenantContext::class)->getTenantId();

        $rules = [
            'country' => ['required', Rule::in(OpenApiCountry::configurable())],
            'fiscal_id' => ['required', 'string', 'max:40', Rule::unique(OaiCompanyConfiguration::class, 'fiscal_id')->where('tenant_id', $tenantId)->where('country', $country)->whereNull('deleted_at')],
            'vat_id' => ['sometimes', 'nullable', 'string', 'max:40'],
            'name' => ['required', 'string', 'max:255'],
            'email' => ['required', 'email', 'max:255'],
            'customer_invoice' => ['sometimes', 'boolean'],
            'supplier_invoice' => ['sometimes', 'boolean'],
            'bind_callbacks' => ['sometimes', 'boolean'],
            'api_configurations' => ['sometimes', 'array'],
            'api_configurations.*.event' => ['required_with:api_configurations', 'string', Rule::in(OpenApiCountry::tryFrom($country)?->callbackEvents() ?? [])],
            'api_configurations.*.callback' => ['required_with:api_configurations', 'array'],
            'api_configurations.*.callback.url' => ['required_with:api_configurations', 'url:https'],
            'api_configurations.*.callback.method' => ['sometimes', Rule::in(['POST', 'JSON'])],
            'api_configurations.*.callback.retry' => ['sometimes', 'integer', 'min:0', 'max:10'],
        ];

        if ($country === OpenApiCountry::Italy->value) {
            return $rules + [
                'receipts' => ['sometimes', 'boolean'],
                'e_receipts' => ['sometimes', 'boolean'],
                'legal_storage' => ['sometimes', 'boolean'],
                'merchant_address' => ['sometimes', 'array'],
                'merchant_address.street_address' => ['required_with:merchant_address', 'string', 'max:255'],
                'merchant_address.street_number' => ['required_with:merchant_address', 'string', 'max:20'],
                'merchant_address.zip_code' => ['required_with:merchant_address', 'string', 'max:10'],
                'merchant_address.city' => ['required_with:merchant_address', 'string', 'max:120'],
                'merchant_address.province' => ['required_with:merchant_address', 'string', 'size:2'],
                'stores' => ['sometimes', 'array', 'max:50'],
                'stores.*.label' => ['required', 'string', 'max:120'],
                'stores.*.address' => ['sometimes', 'array'],
                'stores.*.cash_registers' => ['sometimes', 'array'],
                'stores.*.cash_registers.*.label' => ['required', 'string', 'max:120'],
                'receipts_authentication' => ['sometimes', 'array'],
                'receipts_authentication.taxCode' => ['required_with:receipts_authentication', 'string', 'max:16'],
                'receipts_authentication.password' => ['required_with:receipts_authentication', 'string', 'max:255'],
                'receipts_authentication.pin' => ['required_with:receipts_authentication', 'string', 'max:20'],
            ];
        }

        return $rules + [
            'address' => ['required', 'array'],
            'address.street_address' => ['required', 'string', 'max:255'],
            'address.zip_code' => ['required', 'string', 'max:12'],
            'address.city' => ['required', 'string', 'max:120'],
            'address.country' => ['sometimes', 'nullable', 'string', 'size:2'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function configuration(): array
    {
        return $this->payload(self::CREATE_KEYS);
    }
}
