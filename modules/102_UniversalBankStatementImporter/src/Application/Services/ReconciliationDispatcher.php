<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use App\Actions\Banking\ImportBankStatement;
use App\DTOs\Banking\ParsedStatement;
use App\DTOs\Banking\ParsedStatementLine;
use App\Models\BankStatementLine;
use App\Services\Banking\BankReconciliationService;
use App\Services\Banking\ReconciliationSettings;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Validation\ValidationException;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\Treasury\Exceptions\TreasuryOperationException;
use Modules\Treasury\Models\BankAccount;
use Modules\UniversalBankStatementImporter\Domain\Enums\LineReconciliationStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;

/**
 * Hand-off of the imported lines to the bank reconciliation engine (Mod 012). Every line that is not ignored becomes a line of one Mod 012 statement
 * (identified by its anti-duplication hash); lines routed to a ledger account are booked straight to it (categorisation, no open item); the rest are run
 * through the automatic reconciliation against the open invoices.
 */
final class ReconciliationDispatcher
{
    public function __construct(
        private readonly ImportBankStatement $statements,
        private readonly BankReconciliationService $reconciliation,
    ) {}

    /**
     * @param  Collection<int, ImportedStatementLine>  $lines  The lines stored by the commit.
     * @return array{statement_id: string|null, sent: int, posted: int, auto_matched: int, errors: int}
     */
    public function dispatch(BankStatementImportBatch $batch, BankAccount $account, Collection $lines): array
    {
        $sendable = $lines->filter(static fn (ImportedStatementLine $l): bool => $l->posting_mode !== PostingMode::IGNORED)->values();
        $summary = ['statement_id' => null, 'sent' => 0, 'posted' => 0, 'auto_matched' => 0, 'errors' => 0];

        if ($sendable->isEmpty()) {
            return $summary;
        }

        $result = $this->statements->executeParsed($this->parsed($batch, $account, $sendable), hash('sha256', 'universal-import|'.$batch->id));
        $statement = $result['statement'];
        $summary['statement_id'] = (string) $statement->id;
        $held = BankStatementLine::query()->where('bank_statement_id', $statement->id)->get()->keyBy('entry_reference');

        foreach ($sendable as $line) {
            $statementLine = $held->get($line->deduplication_hash);

            if ($statementLine instanceof BankStatementLine) {
                $line->update(['reconciliation_ref_id' => $statementLine->id]);
                $summary['sent']++;
            }
        }

        $settings = ReconciliationSettings::forStatement($statement);

        foreach ($sendable->where('posting_mode', PostingMode::DIRECT_GL) as $line) {
            $statementLine = $held->get($line->deduplication_hash);

            if (! $statementLine instanceof BankStatementLine) {
                continue;
            }

            $error = $this->post($line, $statementLine, $settings);

            if ($error === null) {
                $line->update(['reconciliation_status' => LineReconciliationStatus::POSTED_DIRECT, 'posting_error' => null]);
                $summary['posted']++;
            } else {
                $line->update(['posting_error' => mb_substr($error, 0, 1000)]);
                $summary['errors']++;
            }
        }

        $this->reconciliation->reconcileStatement($statement->refresh());

        $queued = $sendable->where('posting_mode', PostingMode::RECONCILIATION_QUEUE)->filter(static fn (ImportedStatementLine $l): bool => $l->reconciliation_ref_id !== null);
        $matched = BankStatementLine::query()->whereIn('id', $queued->pluck('reconciliation_ref_id')->all())->where('reconciled', true)->pluck('id')->all();

        foreach ($queued as $line) {
            if (in_array((string) $line->reconciliation_ref_id, array_map('strval', $matched), true)) {
                $line->update(['reconciliation_status' => LineReconciliationStatus::AUTO_MATCHED]);
                $summary['auto_matched']++;
            }
        }

        return $summary;
    }

    /**
     * Books a line to its ledger account. Debits go to the account as an expense (a fee as a bank expense), credits as a transfer in; the fee the
     * provider withheld is booked to the configured bank charges account by the posting itself.
     *
     * @return string|null the reason it could not be booked, null on success
     */
    private function post(ImportedStatementLine $line, BankStatementLine $statementLine, ReconciliationSettings $settings): ?string
    {
        $account = $line->target_gl_account_id !== null ? ChartOfAccount::query()->find($line->target_gl_account_id) : null;
        $isFee = ($line->raw_payload['classification'] ?? null) === 'bank_fee';

        // A bank fee without a chosen account goes to the bank charges account configured for the tenant (the categorisation resolves it).
        if (! $account instanceof ChartOfAccount && ! ($isFee && $line->target_gl_account_id === null)) {
            return __('bank_statement_import.errors.gl_account_unknown');
        }

        $credit = bccomp((string) $line->amount, '0', 4) >= 0;
        $category = $credit
            ? BankStatementLine::CATEGORY_INTERNAL_TRANSFER
            : ($isFee ? BankStatementLine::CATEGORY_BANK_EXPENSE : BankStatementLine::CATEGORY_GENERIC_EXPENSE);

        try {
            $this->reconciliation->categorize($statementLine, $category, $account instanceof ChartOfAccount ? (string) $account->account_code : null, __('bank_statement_import.messages.posted_by_import'), $settings);
        } catch (ValidationException $e) {
            return (string) collect($e->errors())->flatten()->first();
        } catch (TreasuryOperationException $e) {
            return $e->getMessage();
        }

        return null;
    }

    /**
     * @param  Collection<int, ImportedStatementLine>  $lines
     */
    private function parsed(BankStatementImportBatch $batch, BankAccount $account, Collection $lines): ParsedStatement
    {
        $dates = $lines->map(static fn (ImportedStatementLine $l): string => $l->booking_date->toDateString())->sort()->values();

        return new ParsedStatement(
            sourceFormat: $batch->file_format->value,
            accountIban: strtoupper(str_replace(' ', '', (string) $account->iban)),
            statementDate: CarbonImmutable::parse($batch->period_to?->toDateString() ?? (string) $dates->last()),
            openingBalance: $batch->opening_balance !== null ? (float) $batch->opening_balance : null,
            closingBalance: $batch->closing_balance !== null ? (float) $batch->closing_balance : null,
            currency: (string) $batch->currency,
            lines: $lines->map(static fn (ImportedStatementLine $l): ParsedStatementLine => new ParsedStatementLine(
                bookingDate: CarbonImmutable::parse($l->booking_date->toDateString()),
                valueDate: CarbonImmutable::parse(($l->value_date ?? $l->booking_date)->toDateString()),
                amount: abs((float) $l->amount),
                feeAmount: (float) ($l->fee_amount ?? 0),
                direction: bccomp((string) $l->amount, '0', 4) >= 0 ? ParsedStatementLine::CREDIT : ParsedStatementLine::DEBIT,
                reference: $l->external_tx_ref,
                qrReference: $l->extracted_qr_scor_ref !== null ? mb_substr($l->extracted_qr_scor_ref, 0, 35) : null,
                description: $l->description,
                counterpartName: $l->counterparty_name,
                counterpartIban: $l->counterparty_iban,
                entryReference: $l->deduplication_hash,
            ))->all(),
        );
    }
}
