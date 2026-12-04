<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * POST /FR-invoices, /DE-invoices, /BE-invoices, /WW-invoices. The members the API requires are validated; the structured
 * members (sender, recipient, lines, payment means, tax subtotals, attachments) are forwarded as documented.
 */
final class SendForeignInvoiceRequest extends OpenApiInvoiceRequest
{
    private const array KEYS = [
        'document_number', 'issue_date', 'currency', 'type', 'amount_including_tax', 'total_amount_including_tax', 'billing_reference', 'prepaid_amount',
        'total_payable_amount', 'delivery_date', 'invoice_period', 'amount_excluding_tax', 'total_amount_excluding_tax', 'tax_amount', 'total_tax_amount',
        'sender', 'recipient', 'invoice_lines', 'payment_means', 'tax_subtotals', 'attachments', 'order_reference', 'contract_reference', 'notes',
    ];

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $country = (string) $this->route('country');
        $types = $country === 'WW' ? ['380', '381'] : ['380', '384', '386', '389', '393', '472', '381', '261', '262', '396', '503'];

        return [
            'document_number' => ['required', 'string', 'max:60'],
            'issue_date' => ['required', 'date_format:Y-m-d'],
            'currency' => ['sometimes', 'string', 'size:3'],
            'type' => ['sometimes', Rule::in($types)],
            'total_amount_including_tax' => ['required', 'numeric'],
            'total_amount_excluding_tax' => ['sometimes', 'numeric'],
            'total_tax_amount' => ['sometimes', 'numeric'],
            'total_payable_amount' => ['sometimes', 'numeric'],
            'delivery_date' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
            'invoice_period' => ['sometimes', 'array'],
            'invoice_period.start_date' => ['required_with:invoice_period', 'date_format:Y-m-d'],
            'invoice_period.end_date' => ['required_with:invoice_period', 'date_format:Y-m-d'],
            'sender' => ['required', 'array'],
            'sender.name' => ['required', 'string', 'max:255'],
            'sender.country' => [$country === 'WW' ? 'required' : 'sometimes', 'string', 'size:2'],
            'recipient' => ['required', 'array'],
            'recipient.name' => ['required', 'string', 'max:255'],
            'recipient.country' => [$country === 'WW' ? 'required' : 'sometimes', 'string', 'size:2'],
            'invoice_lines' => ['required', 'array', 'min:1', 'max:1000'],
            'invoice_lines.*' => ['array'],
            'payment_means' => ['sometimes', 'array'],
            'tax_subtotals' => ['sometimes', 'array'],
            'attachments' => ['sometimes', 'array', 'max:20'],
            'attachments.*.document' => ['required_with:attachments', 'string'],
            'local_invoice_id' => ['sometimes', 'nullable', 'string', 'max:40'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function invoice(): array
    {
        return $this->payload(self::KEYS);
    }
}
