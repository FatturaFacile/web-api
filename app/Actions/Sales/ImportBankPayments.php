<?php

declare(strict_types=1);

namespace App\Actions\Sales;

use App\Models\Invoice;
use App\Models\PaymentImport;
use App\Models\PaymentImportLine;
use App\Services\Banking\CamtParser;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\GeneralLedger\Exceptions\FiscalPeriodException;

class ImportBankPayments
{
    /** @var array<string, ?string> the bank booking reference of each imported line, for the payment it books */
    private array $entryReferences = [];

    public function __construct(
        private readonly CamtParser $parser,
        private readonly RecordPayment $recordPayment,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * Import a camt.053/camt.054 file: new entries are matched to invoices (QR/SCOR reference first, then the
     * invoice number in the remittance text) and booked as payments. Already imported entries are skipped.
     */
    public function execute(string $xml, string $fileName): PaymentImport
    {
        $entries = $this->parser->parse($xml);
        $tenantId = $this->tenantContext->getTenantId();

        return DB::transaction(function () use ($entries, $fileName, $tenantId): PaymentImport {
            $import = PaymentImport::create([
                'tenant_id' => $tenantId,
                'user_id' => Auth::id(),
                'file_name' => $fileName,
                'total_entries' => count($entries),
            ]);

            $matched = 0;
            $fees = 0.0;
            $duplicates = 0;

            foreach ($entries as $entry) {
                if (PaymentImportLine::where('entry_hash', $entry['hash'])->exists()) {
                    $duplicates++;

                    continue;
                }

                $line = $import->lines()->create([
                    'tenant_id' => $tenantId,
                    'entry_hash' => $entry['hash'],
                    'booking_date' => $entry['booking_date'],
                    'amount' => $entry['amount'],
                    'currency' => $entry['currency'],
                    'reference' => $entry['reference'],
                    'remittance_info' => $entry['remittance_info'],
                    'debtor_name' => $entry['debtor_name'],
                    'fee_amount' => $entry['fee_amount'],
                    'reference_type' => $entry['reference_type'],
                ]);
                $fees += $entry['fee_amount'];
                $this->entryReferences[(string) $line->id] = $entry['entry_reference'] ?? null;

                $invoice = $this->findInvoice($entry);

                if ($invoice !== null && $this->book($line, $invoice)) {
                    $matched++;
                }
            }

            $import->update(['matched_entries' => $matched, 'duplicate_entries' => $duplicates, 'total_fees' => round($fees, 2)]);

            return $import->load('lines');
        });
    }

    /**
     * Manually book an unmatched line against a chosen invoice.
     */
    public function matchManually(PaymentImportLine $line, Invoice $invoice): PaymentImportLine
    {
        if ($line->status === 'matched') {
            throw ValidationException::withMessages(['line' => __('sales.import_line_matched')]);
        }

        return DB::transaction(function () use ($line, $invoice): PaymentImportLine {
            $payment = $this->recordPayment->execute($invoice, $this->paymentData($line));
            $line->update(['status' => 'matched', 'invoice_id' => $invoice->id, 'payment_id' => $payment->id, 'note' => null]);
            $line->paymentImport()->increment('matched_entries');

            return $line->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $entry
     */
    private function findInvoice(array $entry): ?Invoice
    {
        $open = fn () => Invoice::query()->where('payment_status', '!=', 'paid')->whereNotIn('invoice_type', ['proforma', 'credit_note']);

        if ($entry['reference'] !== null) {
            $byReference = $open()->whereHas('qrBillData', fn ($q) => $q->whereRaw("replace(scor_reference, ' ', '') = ?", [$entry['reference']]))->first();

            if ($byReference !== null) {
                return $byReference;
            }
        }

        $text = trim(($entry['remittance_info'] ?? '').' '.($entry['reference'] ?? ''));

        if ($text === '') {
            return null;
        }

        $byNumber = $open()->get()->first(fn (Invoice $invoice): bool => str_contains($text, $invoice->invoice_number));

        if ($byNumber !== null) {
            return $byNumber;
        }

        // Payment channels of other modules (eBill: EndToEndId, network transaction id) claim the entries without a QR / SCOR reference.
        foreach (app()->tagged('bank.invoice_reference_resolvers') as $resolver) {
            $claimed = $resolver->resolve($text);

            if ($claimed !== null && $claimed->payment_status !== 'paid' && ! in_array($claimed->invoice_type, ['proforma', 'credit_note'], true)) {
                return $claimed;
            }
        }

        return null;
    }

    private function book(PaymentImportLine $line, Invoice $invoice): bool
    {
        if ($invoice->currency !== $line->currency) {
            $line->update(['note' => "Currency mismatch with invoice {$invoice->invoice_number}."]);

            return false;
        }

        try {
            $payment = DB::transaction(function () use ($invoice, $line) {
                $payment = $this->recordPayment->execute($invoice, $this->paymentData($line));
                $this->recordWithheldFee($invoice, $line);

                return $payment;
            });
        } catch (ValidationException $e) {
            $line->update(['note' => "Invoice {$invoice->invoice_number}: ".collect($e->errors())->flatten()->implode(' ')]);

            return false;
        } catch (FiscalPeriodException $e) {
            $line->update(['note' => "Invoice {$invoice->invoice_number}: {$e->getMessage()}"]);

            return false;
        }

        $line->update(['status' => 'matched', 'invoice_id' => $invoice->id, 'payment_id' => $payment->id]);

        return true;
    }

    /**
     * The fee the bank kept out of the amount the customer paid: it closes the invoice and goes to the bank charges.
     */
    private function recordWithheldFee(Invoice $invoice, PaymentImportLine $line): void
    {
        $fee = (float) $line->fee_amount;

        if ($fee <= 0) {
            return;
        }

        $balance = (float) $invoice->refresh()->outstandingAmount();

        if ($balance > 0) {
            $this->recordPayment->execute($invoice, ['type' => 'bank_fee', 'amount' => min($fee, $balance)] + $this->paymentData($line));
        }
    }

    /**
     * @return array{amount: float, paid_at: string, payment_method: null, reference: ?string, notes: ?string}
     */
    private function paymentData(PaymentImportLine $line): array
    {
        return [
            'amount' => (float) $line->amount,
            'paid_at' => ($line->booking_date ?? today())->toDateString(),
            'payment_method' => null,
            // Entries without a QR / SCOR reference keep the bank's own booking reference on the payment.
            'reference' => $line->reference ?? $this->entryReferences[(string) $line->id] ?? null,
            'notes' => __('sales.bank_import_note', ['detail' => $line->remittance_info ?? $line->debtor_name ?? '']),
        ];
    }
}
