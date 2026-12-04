<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;

/**
 * POST /IT-receipts and POST /IT-e-receipts. The two documents differ: amounts are numbers on a receipt and decimal strings on an e-receipt.
 */
final class CreateReceiptRequest extends OpenApiInvoiceRequest
{
    private const array RECEIPT_VAT = ['4', '5', '10', '22', '2', '6.4', '7', '7.3', '7.5', '7.65', '7.95', '8.3', '8.5', '8.8', '9.5', '12.3', 'N1', 'N2', 'N3', 'N4', 'N5', 'N6'];

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->kind() === ReceiptKind::Receipt ? $this->receiptRules() : $this->eReceiptRules();
    }

    public function kind(): ReceiptKind
    {
        return ReceiptKind::fromSegment((string) $this->route('kind'));
    }

    /**
     * @return array<string, mixed>
     */
    public function receipt(): array
    {
        $keys = $this->kind() === ReceiptKind::Receipt
            ? ['fiscal_id', 'items', 'cash_payment_amount', 'electronic_payment_amount', 'ticket_restaurant_payment_amount', 'ticket_restaurant_quantity', 'goods_uncollected_amount', 'services_uncollected_amount', 'invoice_issuing', 'linked_receipt', 'discount', 'lottery_code', 'tags']
            : ['fiscal_id', 'cashier_id', 'store_id', 'cr_id', 'type', 'items', 'document_date', 'proof', 'cash_payment_amount', 'electronic_payment_amount', 'ticket_restaurant_payment_amount', 'ticket_restaurant_quantity', 'services_uncollected_amount', 'goods_uncollected_amount', 'rounding_up', 'rounding_down', 'invoice_issuing', 'uncollected_dcr_to_ssn', 'discount', 'additional_text', 'customer_tax_code', 'lottery_code'];

        return $this->payload($keys);
    }

    /**
     * @return array<string, mixed>
     */
    private function receiptRules(): array
    {
        return [
            'fiscal_id' => ['required', 'string', 'max:40'],
            'items' => ['required', 'array', 'min:1', 'max:500'],
            'items.*.quantity' => ['required', 'numeric', 'gt:0'],
            'items.*.description' => ['required', 'string', 'max:255'],
            'items.*.unit_price' => ['required', 'numeric'],
            'items.*.vat_rate_code' => ['required', Rule::in(self::RECEIPT_VAT)],
            'items.*.discount' => ['sometimes', 'numeric', 'min:0'],
            'items.*.complimentary' => ['sometimes', 'boolean'],
            'items.*.sku' => ['sometimes', 'nullable', 'string', 'max:80'],
            'cash_payment_amount' => ['required', 'numeric', 'min:0'],
            'electronic_payment_amount' => ['sometimes', 'numeric', 'min:0'],
            'ticket_restaurant_payment_amount' => ['sometimes', 'numeric', 'min:0'],
            'ticket_restaurant_quantity' => ['sometimes', 'integer', 'min:0'],
            'goods_uncollected_amount' => ['sometimes', 'numeric', 'min:0'],
            'services_uncollected_amount' => ['sometimes', 'numeric', 'min:0'],
            'invoice_issuing' => ['sometimes', 'boolean'],
            'linked_receipt' => ['sometimes', 'nullable', 'string', 'max:80'],
            'discount' => ['sometimes', 'numeric', 'min:0'],
            'lottery_code' => ['sometimes', 'nullable', 'string', 'size:8'],
            'tags' => ['sometimes', 'array', 'max:20'],
            'tags.*' => ['string', 'max:60'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function eReceiptRules(): array
    {
        $amount = ['sometimes', 'nullable', 'regex:/^\d+(\.\d{1,2})?$/'];

        return [
            'fiscal_id' => ['required', 'string', 'max:40'],
            'cashier_id' => ['sometimes', 'nullable', 'string', 'max:80'],
            'store_id' => ['sometimes', 'nullable', 'string', 'max:80'],
            'cr_id' => ['sometimes', 'nullable', 'string', 'max:80'],
            'type' => ['sometimes', Rule::in(['sale'])],
            'document_date' => ['sometimes', 'nullable', 'date'],
            'proof' => ['sometimes', Rule::in(['POS', 'VR', 'ND'])],
            'items' => ['required', 'array', 'min:1', 'max:500'],
            'items.*.type' => ['sometimes', Rule::in(['goods', 'service'])],
            'items.*.quantity' => ['required', 'regex:/^\d+(\.\d{1,3})?$/'],
            'items.*.description' => ['required', 'string', 'max:255'],
            'items.*.unit_price' => ['required', 'regex:/^\d+(\.\d{1,2})?$/'],
            'items.*.vat_rate_code' => ['sometimes', Rule::in(['2.00', '4.00', '5.00', '10.00', '22.00', '6.40', '7.00', '7.30', '7.50', '7.65', '7.95', '8.30', '8.50', '8.80', '9.50', '12.30', 'N1', 'N2', 'N3', 'N4', 'N5', 'N6'])],
            'items.*.simplified_vat_allocation' => ['sometimes', 'boolean'],
            'items.*.discount' => $amount,
            'items.*.surcharge' => $amount,
            'items.*.prepaid_or_voucher' => ['sometimes', 'boolean'],
            'items.*.complimentary' => ['sometimes', 'boolean'],
            'cash_payment_amount' => $amount,
            'electronic_payment_amount' => $amount,
            'ticket_restaurant_payment_amount' => $amount,
            'ticket_restaurant_quantity' => ['sometimes', 'integer', 'min:0'],
            'services_uncollected_amount' => $amount,
            'goods_uncollected_amount' => $amount,
            'rounding_up' => $amount,
            'rounding_down' => $amount,
            'invoice_issuing' => ['sometimes', 'boolean'],
            'uncollected_dcr_to_ssn' => ['sometimes', 'boolean'],
            'discount' => $amount,
            'additional_text' => ['sometimes', 'nullable', 'string', 'max:500'],
            'customer_tax_code' => ['sometimes', 'nullable', 'string', 'max:16'],
            'lottery_code' => ['sometimes', 'nullable', 'string', 'size:8'],
        ];
    }
}
