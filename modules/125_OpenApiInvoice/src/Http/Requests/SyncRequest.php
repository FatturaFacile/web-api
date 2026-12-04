<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;

/**
 * Synchronisation of configurations or invoices, optionally for one country.
 */
final class SyncRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'country' => ['sometimes', 'nullable', Rule::in(OpenApiCountry::configurable())],
            'fiscal_id' => ['sometimes', 'nullable', 'string', 'max:40'],
            'state' => ['sometimes', 'array'],
            'state.*' => ['string', Rule::in(['NEW', 'SENT', 'RECEIVED', 'DONE', 'ERROR'])],
            'direction' => ['sometimes', 'array'],
            'direction.*' => ['string', Rule::in(['incoming', 'outgoing'])],
        ];
    }
}
