<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;

/**
 * PATCH /{CC}-configurations/{fiscal_id}: flags, addresses, stores (IT), receipt authentication (IT) and callback bindings.
 */
final class UpdateConfigurationRequest extends OpenApiInvoiceRequest
{
    private const array UPDATE_KEYS = ['receipts', 'merchant_address', 'stores', 'receipts_authentication', 'customer_invoice', 'supplier_invoice', 'e_receipts', 'legal_storage', 'api_configurations', 'address'];

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $configuration = OaiCompanyConfiguration::query()->find((string) $this->route('id'));
        $events = OpenApiCountry::tryFrom((string) $configuration?->country)?->callbackEvents() ?? [];

        return [
            'receipts' => ['sometimes', 'boolean'],
            'e_receipts' => ['sometimes', 'boolean'],
            'legal_storage' => ['sometimes', 'boolean'],
            'customer_invoice' => ['sometimes', 'boolean'],
            'supplier_invoice' => ['sometimes', 'boolean'],
            'merchant_address' => ['sometimes', 'array'],
            'merchant_address.street_address' => ['required_with:merchant_address', 'string', 'max:255'],
            'merchant_address.street_number' => ['required_with:merchant_address', 'string', 'max:20'],
            'merchant_address.zip_code' => ['required_with:merchant_address', 'string', 'max:10'],
            'merchant_address.city' => ['required_with:merchant_address', 'string', 'max:120'],
            'merchant_address.province' => ['required_with:merchant_address', 'string', 'size:2'],
            'address' => ['sometimes', 'array'],
            'address.street_address' => ['required_with:address', 'string', 'max:255'],
            'address.zip_code' => ['required_with:address', 'string', 'max:12'],
            'address.city' => ['required_with:address', 'string', 'max:120'],
            'stores' => ['sometimes', 'array', 'max:50'],
            'stores.*.label' => ['required', 'string', 'max:120'],
            'receipts_authentication' => ['sometimes', 'array'],
            'receipts_authentication.taxCode' => ['required_with:receipts_authentication', 'string', 'max:16'],
            'receipts_authentication.password' => ['sometimes', 'string', 'max:255'],
            'receipts_authentication.pin' => ['sometimes', 'string', 'max:20'],
            'api_configurations' => ['sometimes', 'array'],
            'api_configurations.*.event' => ['required', 'string', Rule::in($events)],
            'api_configurations.*.callback' => ['required', 'array'],
            'api_configurations.*.callback.url' => ['required', 'url:https'],
            'api_configurations.*.callback.method' => ['sometimes', Rule::in(['POST', 'JSON'])],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function changes(): array
    {
        return $this->payload(self::UPDATE_KEYS);
    }
}
