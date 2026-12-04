<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiEnvironment;

final class SaveSettingsRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'is_enabled' => ['sometimes', 'boolean'],
            'environment' => ['sometimes', Rule::in(OpenApiEnvironment::values())],
            'api_token' => ['sometimes', 'nullable', 'string', 'min:8', 'max:4000'],
            'timeout_seconds' => ['sometimes', 'integer', 'min:5', 'max:120'],
            'auto_sync_invoices' => ['sometimes', 'boolean'],
            'enabled_countries' => ['sometimes', 'array', 'min:1', 'max:4'],
            'enabled_countries.*' => ['string', Rule::in(OpenApiCountry::configurable())],
        ];
    }
}
