<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Commands;

use App\Enums\InvoiceStatus;
use App\Services\ItalianSdi\InvoiceFiscalService;
use App\Services\Sales\DocumentTotalsCalculator;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Application\Services\InvoiceEnvironmentalLineContributor;
use Modules\PackagingCompliance\Models\EnvironmentalContributionEntry;
use Modules\PackagingCompliance\Models\EnvironmentalDocumentNotice;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

/**
 * Recalculates the environmental lines of a draft sales invoice: the lines generated earlier are removed (with their entries, the deposit links and the notice
 * text they added), then the contributions, the deposits and the legal notices are computed again from the products and the delivery note of the invoice.
 * Running it twice gives the same invoice.
 */
final class AppendEnvironmentalContributionsToInvoiceHandler
{
    public function __construct(
        private readonly InvoiceEnvironmentalLineContributor $contributor,
        private readonly DocumentTotalsCalculator $totals,
        private readonly InvoiceFiscalService $fiscal,
    ) {}

    public function handle(AppendEnvironmentalContributionsToInvoiceCommand $command): SalesInvoice
    {
        return DB::transaction(function () use ($command): SalesInvoice {
            $invoice = SalesInvoice::query()->whereKey($command->invoiceId)->lockForUpdate()->first()
                ?? throw PackagingComplianceException::because('invoice_not_found', [], 404);

            if ($invoice->status !== InvoiceStatus::Draft->value || in_array($invoice->invoice_type, ['proforma', 'credit_note'], true)) {
                throw PackagingComplianceException::because('invoice_not_editable');
            }

            $this->removeGenerated($invoice);

            $remaining = SalesInvoiceItem::query()->where('invoice_id', $invoice->id)->get();
            $items = $remaining->map(static fn (SalesInvoiceItem $item): array => [
                'product_id' => $item->product_id,
                'quantity' => (string) $item->quantity,
                'unit_price' => (string) $item->unit_price,
                'tax_rate' => (string) $item->tax_rate,
                'discount_percentage' => (string) $item->discount_percentage,
                'product_charge_type_id' => $item->product_charge_type_id,
            ])->all();

            $generated = $this->contributor->linesFor([
                'tenant_id' => (string) $invoice->tenant_id,
                'contact_id' => (string) $invoice->contact_id,
                'date' => $invoice->date->toDateString(),
                'currency' => (string) $invoice->currency,
                'invoice_type' => (string) $invoice->invoice_type,
                'delivery_note_id' => $invoice->delivery_note_id,
            ], $items);

            foreach ($generated['items'] as $line) {
                SalesInvoiceItem::create([
                    'id' => (string) Str::uuid7(),
                    'tenant_id' => $invoice->tenant_id,
                    'invoice_id' => $invoice->id,
                    'description' => $line['description'],
                    'quantity' => $line['quantity'],
                    'unit_price' => $line['unit_price'],
                    'tax_rate' => $line['tax_rate'],
                    'discount_percentage' => '0',
                    'line_total' => '0',
                    'uom' => $line['uom'],
                    'natura' => $line['natura'] ?? null,
                    'environmental_line' => $line['environmental_line'],
                ]);
            }

            $this->recomputeTotals($invoice);

            if ($generated['notes'] !== null) {
                $invoice->notes = trim((string) $invoice->notes."\n".$generated['notes']);
                $invoice->save();
            }

            $this->contributor->book((string) $invoice->id, $generated['bookings']);

            return $invoice->refresh()->load('items');
        });
    }

    private function removeGenerated(SalesInvoice $invoice): void
    {
        SalesInvoiceItem::query()->where('invoice_id', $invoice->id)->whereNotNull('environmental_line')->get()->each->delete();
        EnvironmentalContributionEntry::query()->where('document_type', 'invoice')->where('document_id', $invoice->id)->get()->each->delete();
        ReturnablePackagingLedgerEntry::query()->where('deposit_invoice_id', $invoice->id)->update(['deposit_invoice_id' => null]);

        $notices = EnvironmentalDocumentNotice::query()->where('document_type', 'invoice')->where('document_id', $invoice->id)->get();

        if ($notices->isNotEmpty()) {
            $notes = (string) $invoice->notes;

            foreach ($notices as $notice) {
                $notes = str_replace($notice->notice_text, '', $notes);
            }

            $invoice->notes = trim((string) preg_replace("/\n{2,}/", "\n", $notes)) ?: null;
            $invoice->save();
            $notices->each->delete();
        }
    }

    /**
     * Totals of the whole document from its stored lines; the new lines take their computed amounts.
     */
    private function recomputeTotals(SalesInvoice $invoice): void
    {
        $items = SalesInvoiceItem::query()->where('invoice_id', $invoice->id)->orderBy('created_at')->orderBy('id')->get();
        $computed = $this->totals->calculateDecimal($items->map(static fn (SalesInvoiceItem $item): array => [
            'quantity' => (string) $item->quantity,
            'unit_price' => (string) $item->unit_price,
            'tax_rate' => (string) $item->tax_rate,
            'discount_percentage' => (string) $item->discount_percentage,
        ])->all());

        foreach ($items->values() as $index => $item) {
            $item->forceFill(['line_total' => $computed['items'][$index]['line_total']])->save();
        }

        $invoice->forceFill([
            'subtotal' => $computed['subtotal'],
            'discount_amount' => $computed['discount_total'],
            'total_net' => $computed['total_net'],
            'total_tax' => $computed['total_tax'],
            'total_gross' => $computed['total_gross'],
            'receivable_amount' => $computed['total_gross'],
        ]);
        $this->fiscal->apply($invoice);
        $invoice->save();
    }
}
