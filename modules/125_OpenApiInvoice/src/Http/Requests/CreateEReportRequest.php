<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * POST /FR-ereporting: a transaction report and/or a payment report for the French e-reporting.
 */
final class CreateEReportRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'fiscal_id' => ['required', 'string', 'max:40'],
            'vat_id' => ['sometimes', 'nullable', 'string', 'max:40'],
            'type_code' => ['required', Rule::in(['IN', 'RE'])],
            'document_id' => ['required', 'string', 'max:80'],
            'issue_date' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
            'issue_time' => ['sometimes', 'nullable', 'string', 'max:20'],
            'time_zone' => ['sometimes', 'nullable', 'string', 'max:40'],
            'transaction_report' => ['sometimes', 'array'],
            'transaction_report.period' => ['sometimes', 'string', 'max:30'],
            'transaction_report.b2c_transactions' => ['sometimes', 'array'],
            'transaction_report.b2c_transactions.*.date' => ['required', 'date_format:Y-m-d'],
            'transaction_report.b2c_transactions.*.category' => ['required', Rule::in(['TLB1', 'TPS1', 'TNT1', 'TMA1'])],
            'transaction_report.b2c_transactions.*.amount_including_tax' => ['required', 'numeric'],
            'transaction_report.b2c_transactions.*.amount_excluding_tax' => ['required', 'numeric'],
            'transaction_report.b2c_transactions.*.vat_amount' => ['required', 'numeric'],
            'transaction_report.b2bi_invoices' => ['sometimes', 'array'],
            'transaction_report.b2bi_invoices.*.document_id' => ['required', 'string', 'max:80'],
            'transaction_report.b2bi_invoices.*.issue_date' => ['required', 'date_format:Y-m-d'],
            'payment_report' => ['sometimes', 'array'],
            'payment_report.period' => ['sometimes', 'string', 'max:30'],
            'payment_report.b2bi_payments' => ['sometimes', 'array'],
            'payment_report.b2bi_payments.*.document_id' => ['required', 'string', 'max:80'],
            'payment_report.b2bi_payments.*.issue_date' => ['required', 'date_format:Y-m-d'],
            'payment_report.b2c_payments' => ['sometimes', 'array'],
            'payment_report.b2c_payments.*.date' => ['required', 'date_format:Y-m-d'],
            'payment_report.b2c_payments.*.amount' => ['required', 'numeric'],
            'payment_report.b2c_payments.*.vat_amount' => ['required', 'numeric'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function report(): array
    {
        return $this->payload(['fiscal_id', 'vat_id', 'type_code', 'document_id', 'issue_date', 'issue_time', 'time_zone', 'transaction_report', 'payment_report']);
    }
}
