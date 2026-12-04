<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Services;

use App\Models\Invoice;
use App\Models\PosSale;
use App\Services\Invoicing\InvoiceService;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;

/**
 * Turns a till sale into an invoice on request of the customer (fattura immediata, or simplified when the customer has
 * no VAT number). The invoice repeats the lines of the sale, discounts included, and the sale keeps its `invoice_id`: a
 * sale is invoiced once, also when the request arrives twice at the same time.
 */
final class PosInvoiceService
{
    public function __construct(private readonly InvoiceService $invoices) {}

    public function invoice(PosSale $sale, string $contactId, bool $simplified = false): Invoice
    {
        return DB::transaction(function () use ($sale, $contactId, $simplified): Invoice {
            $sale = PosSale::query()->lockForUpdate()->findOrFail($sale->id);

            if ($sale->invoice_id !== null) {
                return Invoice::query()->findOrFail($sale->invoice_id);
            }

            if ($sale->status !== 'completed') {
                throw ValidationException::withMessages(['pos_sale_id' => __('pos.invoice_sale_not_invoiceable')]);
            }

            $invoice = $this->invoices->createInvoice([
                'contact_id' => $contactId,
                'invoice_type' => 'sdi_electronic',
                'date' => now()->toDateString(),
                'currency' => 'EUR',
                'jurisdiction' => 'IT',
                'sdi_simplified' => $simplified,
                'notes' => __('pos.invoice_note', ['receipt' => $sale->receipt_number]),
                'items' => $sale->items()->get()->map(static fn ($item): array => [
                    'product_id' => $item->product_id,
                    'description' => $item->description,
                    'quantity' => (string) $item->quantity,
                    'unit_price' => (string) $item->unit_price,
                    'tax_rate' => (string) $item->tax_rate,
                ])->all(),
            ]);

            $sale->forceFill(['invoice_id' => $invoice->id, 'contact_id' => $sale->contact_id ?? $contactId])->save();

            return $invoice;
        });
    }
}
