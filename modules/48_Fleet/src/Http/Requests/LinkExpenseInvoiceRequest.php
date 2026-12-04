<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * Links an expense to a supplier invoice of the company (Mod 015).
 */
final class LinkExpenseInvoiceRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'vendor_invoice_id' => ['required', 'uuid', $this->ownRow('passive_invoices')],
            'use_invoice_amounts' => ['sometimes', 'boolean'],
        ];
    }
}
