<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * POST /IT-invoices_import: an invoice issued or received outside OpenAPI.com, recorded with its SDI outcome.
 */
final class ImportInvoiceRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'invoice' => ['required', 'string', 'max:7000000'],
            'details' => ['sometimes', 'array'],
            'details.sdi_id' => ['sometimes', 'nullable', 'string', 'max:80'],
            'details.sdi_filename' => ['sometimes', 'nullable', 'string', 'max:120'],
            'details.sdi_status' => ['sometimes', Rule::in(['DELIVERED', 'ACCEPTED', 'REJECTED', 'TERMS_EXPIRED', 'NOT_DELIVERED'])],
            'details.sdi_message' => ['sometimes', 'nullable', 'string', 'max:1000'],
            'details.sdi_update_date' => ['sometimes', 'nullable', 'date'],
            'details.invoice_date' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function importPayload(): array
    {
        return $this->payload(['invoice', 'details']);
    }
}
