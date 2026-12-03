<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Treasury\Models\BankAccount;
use Modules\UniversalBankStatementImporter\Application\DTOs\AnalysisResult;
use Modules\UniversalBankStatementImporter\Application\DTOs\AnalyzedLine;
use Modules\UniversalBankStatementImporter\Domain\Enums\BalanceStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\BatchStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\LineReconciliationStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\ImportRefusedException;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;
use Throwable;

/**
 * The write side of the engine: stores the batch and its new lines in one transaction (the unique index on the anti-duplication hash is the last line
 * of defence against a concurrent import), remembers the choices the user asked to remember, and then hands the lines to the reconciliation engine.
 */
final class StatementCommitService
{
    private const int INSERT_CHUNK = 250;

    public function __construct(
        private readonly ReconciliationDispatcher $dispatcher,
        private readonly RuleLearningService $learning,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @throws ImportRefusedException
     */
    public function commit(AnalysisResult $analysis, BankAccount $account, ?BankImportProfile $profile, ?string $userId, bool $allowBalanceDiscrepancy = false, bool $allowAccountMismatch = false): BankStatementImportBatch
    {
        $this->guard($analysis, $account, $allowBalanceDiscrepancy, $allowAccountMismatch);

        $tenantId = (string) $this->tenantContext->getTenantId();
        $importable = array_values(array_filter($analysis->lines, static fn (AnalyzedLine $l): bool => $l->importable()));

        try {
            [$batch, $lines] = DB::transaction(function () use ($analysis, $account, $profile, $userId, $tenantId, $importable): array {
                $batch = BankStatementImportBatch::query()->create($this->batchAttributes($analysis, $account, $profile, $userId, count($importable)));
                $stored = $this->storeLines($batch, $account, $tenantId, $importable);
                $this->remember($profile, $importable, $stored);

                return [$batch, $stored];
            });
        } catch (UniqueConstraintViolationException) {
            throw new ImportRefusedException('concurrent_import', [], 409);
        }

        $errors = $analysis->countErrors();
        $status = BatchStatus::IMPORTED;
        $warnings = $analysis->warnings;

        try {
            $summary = $this->dispatcher->dispatch($batch, $account, $lines);
            $errors += $summary['errors'];
            $batch->bank_statement_id = $summary['statement_id'];

            if ($errors > 0) {
                $status = BatchStatus::PARTIALLY_IMPORTED;
            } elseif ($this->settled($lines)) {
                $status = BatchStatus::RECONCILED;
            }
        } catch (Throwable $e) {
            report($e);
            $status = BatchStatus::FAILED;
            $warnings[] = 'handoff_failed';
        }

        $batch->forceFill(['status' => $status, 'error_lines_count' => $errors, 'warnings' => $warnings])->save();

        return $batch->refresh();
    }

    /**
     * @throws ImportRefusedException
     */
    private function guard(AnalysisResult $analysis, BankAccount $account, bool $allowBalanceDiscrepancy, bool $allowAccountMismatch): void
    {
        if (trim($account->iban) === '') {
            throw new ImportRefusedException('account_needs_iban');
        }

        if (! $allowAccountMismatch && ($analysis->accountMatches === false || ! $analysis->currencyMatches)) {
            throw new ImportRefusedException('account_mismatch');
        }

        if (! $allowBalanceDiscrepancy && $analysis->balance['status'] === BalanceStatus::MISMATCH) {
            throw new ImportRefusedException('balance_mismatch', ['discrepancy' => (string) $analysis->balance['discrepancy']]);
        }

        if ($analysis->countImportable() === 0) {
            throw new ImportRefusedException($analysis->countDuplicates() > 0 ? 'all_lines_duplicate' : 'nothing_to_import');
        }
    }

    /**
     * @return array<string, mixed>
     */
    private function batchAttributes(AnalysisResult $analysis, BankAccount $account, ?BankImportProfile $profile, ?string $userId, int $imported): array
    {
        $statement = $analysis->statement;
        $balance = $analysis->balance;

        return [
            'bank_account_id' => $account->id,
            'bank_import_profile_id' => $profile?->id,
            'file_name' => mb_substr($analysis->fileName, 0, 255),
            'file_hash_sha256' => $analysis->fileHash,
            'file_format' => $analysis->format->value,
            'statement_number' => $statement->statementNumber !== null ? mb_substr($statement->statementNumber, 0, 100) : null,
            'period_from' => $statement->periodFrom,
            'period_to' => $statement->periodTo,
            'opening_balance' => $balance['opening_balance'],
            'closing_balance' => $balance['closing_balance'],
            'calculated_closing_balance' => $balance['calculated_closing_balance'],
            'balance_verified' => $balance['verified'],
            'balance_discrepancy' => $balance['discrepancy'],
            'currency' => $statement->currency,
            'total_lines' => count($analysis->lines),
            'imported_lines_count' => $imported,
            'duplicate_lines_count' => $analysis->countDuplicates(),
            'error_lines_count' => $analysis->countErrors(),
            'status' => BatchStatus::IMPORTED->value,
            'warnings' => $analysis->warnings,
            'imported_by' => $userId,
            'imported_at' => now(),
        ];
    }

    /**
     * @param  list<AnalyzedLine>  $importable
     * @return Collection<int, ImportedStatementLine>
     */
    private function storeLines(BankStatementImportBatch $batch, BankAccount $account, string $tenantId, array $importable): Collection
    {
        $now = now();
        $rows = [];

        foreach ($importable as $analyzed) {
            $line = $analyzed->line;
            $outcome = $analyzed->outcome;
            $mode = $analyzed->postingMode;
            $rows[] = [
                'id' => (string) Str::uuid7(),
                'tenant_id' => $tenantId,
                'batch_id' => $batch->id,
                'bank_account_id' => $account->id,
                'line_number' => $line->lineNumber,
                'booking_date' => $line->bookingDate,
                'value_date' => $line->valueDate,
                'amount' => $line->amount,
                'currency' => $line->currency,
                'original_amount' => $line->originalAmount,
                'original_currency' => $line->originalCurrency,
                'exchange_rate' => $line->exchangeRate,
                'fee_amount' => $analyzed->feeAmount,
                'description' => $line->description,
                'structured_remittance' => $line->structuredRemittance === [] ? null : json_encode($line->structuredRemittance, JSON_THROW_ON_ERROR | JSON_UNESCAPED_UNICODE),
                'external_tx_ref' => $line->externalTxRef !== null ? mb_substr($line->externalTxRef, 0, 100) : null,
                'counterparty_name' => $line->counterpartyName !== null ? mb_substr($line->counterpartyName, 0, 255) : null,
                'counterparty_iban' => $line->counterpartyIban,
                'deduplication_hash' => $analyzed->hash,
                'matched_rule_id' => $outcome->matchedRuleId,
                'extracted_invoice_ref' => $outcome->extractedInvoiceRef !== null ? mb_substr($outcome->extractedInvoiceRef, 0, 100) : null,
                'extracted_qr_scor_ref' => $outcome->extractedQrScorRef !== null ? mb_substr($outcome->extractedQrScorRef, 0, 40) : null,
                'extracted_customer_code' => $outcome->extractedCustomerCode !== null ? mb_substr($outcome->extractedCustomerCode, 0, 60) : null,
                'posting_mode' => $mode->value,
                'target_gl_account_id' => $mode === PostingMode::DIRECT_GL ? $analyzed->targetGlAccountId : null,
                'reconciliation_status' => ($mode === PostingMode::IGNORED ? LineReconciliationStatus::IGNORED : LineReconciliationStatus::PENDING)->value,
                'raw_payload' => json_encode([
                    'source' => $line->raw,
                    'classification' => $outcome->classification,
                    'rule_matches' => array_map(static fn (array $m): array => ['rule_id' => $m['rule_id'], 'name' => $m['name'], 'action_type' => $m['action_type'], 'extracted' => $m['extracted']], $outcome->matches),
                    'overridden' => $analyzed->override !== null,
                ], JSON_THROW_ON_ERROR | JSON_UNESCAPED_UNICODE),
                'created_at' => $now,
                'updated_at' => $now,
            ];
        }

        foreach (array_chunk($rows, self::INSERT_CHUNK) as $chunk) {
            ImportedStatementLine::query()->withoutGlobalScopes()->insert($chunk);
        }

        return ImportedStatementLine::query()->where('batch_id', $batch->id)->orderBy('line_number')->get();
    }

    /**
     * The choices the user asked to remember (auto-learning), and the rules the user confirmed.
     *
     * @param  list<AnalyzedLine>  $importable
     * @param  Collection<int, ImportedStatementLine>  $stored
     */
    private function remember(?BankImportProfile $profile, array $importable, Collection $stored): void
    {
        $byHash = $stored->keyBy('deduplication_hash');

        foreach ($importable as $analyzed) {
            $override = $analyzed->override;

            if ($override === null || ! (bool) ($override['remember'] ?? false)) {
                continue;
            }

            $line = $byHash->get($analyzed->hash);

            if (! $line instanceof ImportedStatementLine) {
                continue;
            }

            $changed = isset($override['posting_mode']) || isset($override['rule']);

            if ($changed) {
                $this->learning->learn($profile?->id, $line, $override + ['posting_mode' => $analyzed->postingMode->value, 'target_gl_account_id' => $analyzed->targetGlAccountId]);
            } elseif ($analyzed->outcome->matchedRuleId !== null) {
                $this->learning->confirm($analyzed->outcome->matchedRuleId);
            }
        }
    }

    /**
     * Every line that is not ignored is reconciled or booked.
     *
     * @param  Collection<int, ImportedStatementLine>  $lines
     */
    private function settled(Collection $lines): bool
    {
        return $lines->every(static fn (ImportedStatementLine $l): bool => in_array($l->reconciliation_status, [LineReconciliationStatus::AUTO_MATCHED, LineReconciliationStatus::POSTED_DIRECT, LineReconciliationStatus::IGNORED], true));
    }
}
