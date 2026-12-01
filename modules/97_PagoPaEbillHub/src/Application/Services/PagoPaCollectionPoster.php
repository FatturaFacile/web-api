<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use App\Actions\Sales\RecordPayment;
use App\Models\Invoice;
use App\Models\Payment;
use Illuminate\Support\Carbon;
use Illuminate\Validation\ValidationException;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;

/**
 * Books a pagoPA collection on the customer invoice of a debt position: the payment is recorded through the sales engine (RecordPayment), which updates
 * the invoice and posts the collection in the Prima Nota (Dr bank / Cr receivables), once per reference. A position without an invoice, or an invoice
 * that cannot take the payment (proforma, amount above the open balance), is not posted: the caller marks the collection as a discrepancy to review.
 */
final class PagoPaCollectionPoster
{
    public const string METHOD = 'pagopa';

    public function __construct(private readonly RecordPayment $recordPayment) {}

    /**
     * @return array{payment_id: string, ledger_entry_id: string|null}|null null when nothing could be posted
     */
    public function post(PagoPaDebtPosition $position, int $amountCents, Carbon $paidAt, string $reference, ?string $bankStatementLineId = null, ?string $bankAccountId = null): ?array
    {
        if ($position->invoice_id === null || $amountCents <= 0) {
            return null;
        }

        $invoice = Invoice::query()->find($position->invoice_id);

        if ($invoice === null) {
            return null;
        }

        try {
            $payment = $this->recordPayment->execute($invoice, [
                'amount' => $amountCents / 100,
                'paid_at' => $paidAt->toDateString(),
                'payment_method' => self::METHOD,
                'reference' => $reference,
                'notes' => 'pagoPA IUV '.$position->iuv,
                'type' => 'payment',
                'bank_statement_line_id' => $bankStatementLineId,
                'bank_account_id' => $bankAccountId,
                'unique_reference' => true,
            ]);
        } catch (ValidationException) {
            return null;
        }

        return ['payment_id' => (string) $payment->id, 'ledger_entry_id' => $this->entryOf($payment)];
    }

    private function entryOf(Payment $payment): ?string
    {
        $entry = JournalEntry::withoutGlobalScopes()
            ->where('tenant_id', $payment->tenant_id)
            ->where('source_document_type', 'customer_payment')
            ->where('source_document_id', (string) $payment->id)
            ->where('status', 'posted')
            ->first();

        return $entry === null ? null : (string) $entry->id;
    }
}
