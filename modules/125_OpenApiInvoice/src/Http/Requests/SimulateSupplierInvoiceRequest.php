<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * POST /IT-invoices_supplier_simulate: sandbox only; the optional XML is the supplier invoice to deliver.
 */
final class SimulateSupplierInvoiceRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'fiscal_id' => ['required', 'string', 'max:40'],
            'invoice' => ['sometimes', 'nullable', 'string', 'max:5000000'],
        ];
    }
}
