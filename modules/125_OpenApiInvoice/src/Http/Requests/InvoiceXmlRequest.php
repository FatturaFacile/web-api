<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * An Italian FatturaPA XML to validate (POST /IT-invoices_validate) or to transmit (POST /IT-invoices). The XML travels in the JSON body.
 * The credentials of the signature service are optional and only valid for an immediate (not queued) transmission.
 */
final class InvoiceXmlRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'xml' => ['required', 'string', 'max:5000000'],
            'local_invoice_id' => ['sometimes', 'nullable', 'string', 'max:40'],
            'send_now' => ['sometimes', 'boolean'],
            'signature_user' => ['sometimes', 'nullable', 'string', 'max:255', 'required_with:signature_password'],
            'signature_password' => ['sometimes', 'nullable', 'string', 'max:255', 'required_with:signature_user'],
        ];
    }
}
