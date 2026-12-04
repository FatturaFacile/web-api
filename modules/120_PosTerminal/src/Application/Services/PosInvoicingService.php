<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\Contact;
use App\Services\Invoicing\InvoiceService;
use Modules\FiscalRetail\Actions\IssueCommercialDocument;
use Modules\PosTerminal\Domain\Enums\DocumentType;
use Modules\PosTerminal\Domain\Enums\TenderType;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosOrder;

/**
 * The document the customer asks for at the counter, issued at checkout through the existing engines: the FatturaPA TD01 of the invoicing
 * engine (Mod 026), the Swiss invoice with QR-Bill (Mod 023) and the speaking commercial document (Mod 086). The plain receipt needs nothing.
 */
final readonly class PosInvoicingService
{
    public function __construct(private InvoiceService $invoices, private IssueCommercialDocument $documents) {}

    /**
     * Checks the customer carries what the document needs, before anything is stored.
     */
    public function assertCustomerFits(DocumentType $type, ?Contact $customer): void
    {
        if (! $type->needsCustomer()) {
            return;
        }

        if (! $customer instanceof Contact) {
            throw PosException::because('customer_required_for_document', ['document' => $type->value]);
        }

        $hasTaxId = trim((string) $customer->vat_number) !== '' || trim((string) $customer->fiscal_code) !== '';

        if (($type === DocumentType::FATTURA_PA || $type === DocumentType::DOCUMENTO_COMMERCIALE) && ! $hasTaxId) {
            throw PosException::because('customer_tax_id_required');
        }

        if ($type === DocumentType::FATTURA_PA && trim((string) $customer->sdi_code) === '' && trim((string) $customer->pec) === '') {
            throw PosException::because('customer_sdi_or_pec_required');
        }
    }

    /**
     * Issues the document of an already stored order and links it.
     *
     * @return array{invoice_id: ?string, commercial_document_id: ?string}
     */
    public function issue(PosOrder $order, DocumentType $type, ?Contact $customer, string $currency): array
    {
        return match ($type) {
            DocumentType::FATTURA_PA, DocumentType::SWISS_QR_BILL => ['invoice_id' => $this->issueInvoice($order, $type, $customer, $currency), 'commercial_document_id' => null],
            DocumentType::DOCUMENTO_COMMERCIALE => ['invoice_id' => null, 'commercial_document_id' => $this->issueCommercialDocument($order, $customer)],
            DocumentType::RECEIPT => ['invoice_id' => null, 'commercial_document_id' => null],
        };
    }

    private function issueInvoice(PosOrder $order, DocumentType $type, ?Contact $customer, string $currency): string
    {
        $customer instanceof Contact || throw PosException::because('customer_required_for_document', ['document' => $type->value]);
        $date = ($order->issued_at ?? now())->toDateString();
        $paidOnAccount = $order->payments->contains(static fn ($payment): bool => $payment->tender_type === TenderType::CUSTOMER_ACCOUNT);

        $invoice = $this->invoices->issue([
            'tenant_id' => (string) $order->tenant_id,
            'contact_id' => (string) $customer->id,
            'invoice_type' => 'standard',
            'document_type' => $type === DocumentType::FATTURA_PA ? 'TD01' : null,
            'jurisdiction' => $type === DocumentType::FATTURA_PA ? 'IT' : 'CH',
            'date' => $date,
            'due_date' => $date,
            'currency' => $currency,
            'payment_method' => $this->paymentMethod($order),
            'notes' => __('pos_terminal.notes.invoice_from_pos', ['number' => (string) $order->order_number]),
        ], $order->lines->map(static fn ($line): array => [
            'product_id' => $line->product_id,
            'description' => $line->description,
            'quantity' => (string) $line->quantity,
            'unit_price' => (string) $line->unit_price_net,
            'tax_rate' => (string) $line->vat_rate,
            'discount_percentage' => (string) $line->discount_percent,
        ])->all());

        // Paid at the counter: the invoice is settled by the tenders unless part of it stays on the customer account.
        if (! $paidOnAccount) {
            $invoice->forceFill(['payment_status' => 'paid', 'total_paid' => $invoice->total_gross])->save();
        }

        return (string) $invoice->id;
    }

    private function issueCommercialDocument(PosOrder $order, ?Contact $customer): string
    {
        $document = $this->documents->sale($order->lines->map(static fn ($line): array => [
            'description' => $line->description,
            'quantity' => (string) $line->quantity,
            'unit_price' => bcdiv((string) $line->net_amount, (string) $line->quantity, 6),
            'tax_rate' => (string) $line->vat_rate,
        ])->all(), $this->paymentMethod($order));

        if ($customer instanceof Contact) {
            $document->forceFill([
                'customer_id' => (string) $customer->id,
                'customer_fiscal_code' => $customer->fiscal_code,
                'customer_vat_number' => $customer->vat_number,
            ])->save();
        }

        return (string) $document->id;
    }

    /**
     * SDI payment code of the tender that paid most of the order: MP01 cash, MP08 card (also TWINT), MP05 for the rest.
     */
    private function paymentMethod(PosOrder $order): string
    {
        $totals = [];

        foreach ($order->payments as $payment) {
            $totals[$payment->tender_type->value] = PosMoney::add($totals[$payment->tender_type->value] ?? '0.00', (string) $payment->amount);
        }

        arsort($totals);
        $main = array_key_first($totals);

        return match ($main) {
            TenderType::CASH->value => 'MP01',
            TenderType::CARD_EFT->value, TenderType::TWINT->value => 'MP08',
            default => 'MP05',
        };
    }
}
