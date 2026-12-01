<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Presenters;

use Modules\UniversalBankStatementImporter\Application\DTOs\AnalysisResult;
use Modules\UniversalBankStatementImporter\Application\DTOs\AnalyzedLine;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;

/**
 * The preview document: batch header with the balance verdict, every line with its duplicate flag, matched rule, extracted references and posting
 * decision, the counters of the filter tabs and the warnings (codes the client translates).
 */
final class ImportPreviewPresenter
{
    /**
     * @return array<string, mixed>
     */
    public function present(AnalysisResult $analysis): array
    {
        $statement = $analysis->statement;
        $balance = $analysis->balance;
        $lines = array_map(fn (AnalyzedLine $line): array => $this->line($line), $analysis->lines);

        return [
            'batch' => [
                'file_name' => $analysis->fileName,
                'file_hash_sha256' => $analysis->fileHash,
                'file_format' => $analysis->format->value,
                'statement_number' => $statement->statementNumber,
                'account_iban' => $statement->accountIban,
                'account_matches' => $analysis->accountMatches,
                'currency' => $statement->currency,
                'currency_matches' => $analysis->currencyMatches,
                'period_from' => $statement->periodFrom,
                'period_to' => $statement->periodTo,
            ],
            'balance' => [
                'status' => $balance['status']->value,
                'verified' => $balance['verified'],
                'opening_balance' => $balance['opening_balance'],
                'closing_balance' => $balance['closing_balance'],
                'calculated_closing_balance' => $balance['calculated_closing_balance'],
                'discrepancy' => $balance['discrepancy'],
            ],
            'totals' => $this->totals($analysis),
            'warnings' => array_map(static function (string $warning): array {
                [$code, $detail] = array_pad(explode(':', $warning, 2), 2, null);

                return ['code' => $code, 'detail' => $detail];
            }, $analysis->warnings),
            'lines' => $lines,
        ];
    }

    /**
     * @return array<string, int>
     */
    private function totals(AnalysisResult $analysis): array
    {
        $lines = $analysis->lines;
        $count = static fn (callable $predicate): int => count(array_filter($lines, $predicate));

        return [
            'all' => count($lines),
            'ready' => $count(static fn (AnalyzedLine $l): bool => $l->importable() && $l->postingMode === PostingMode::RECONCILIATION_QUEUE),
            'duplicates' => $analysis->countDuplicates(),
            'direct_gl' => $count(static fn (AnalyzedLine $l): bool => $l->importable() && $l->postingMode === PostingMode::DIRECT_GL),
            'ignored' => $count(static fn (AnalyzedLine $l): bool => $l->importable() && $l->postingMode === PostingMode::IGNORED),
            'matched_refs' => $count(static fn (AnalyzedLine $l): bool => $l->importable() && ($l->outcome->extractedInvoiceRef !== null || $l->outcome->extractedQrScorRef !== null || $l->outcome->extractedCustomerCode !== null)),
            'errors' => $analysis->countErrors(),
            'importable' => $analysis->countImportable(),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function line(AnalyzedLine $analyzed): array
    {
        $line = $analyzed->line;
        $outcome = $analyzed->outcome;

        return [
            'line_number' => $line->lineNumber,
            'booking_date' => $line->bookingDate !== '' ? $line->bookingDate : null,
            'value_date' => $line->valueDate !== '' ? $line->valueDate : null,
            'amount' => $line->amount,
            'currency' => $line->currency,
            'original_amount' => $line->originalAmount,
            'original_currency' => $line->originalCurrency,
            'exchange_rate' => $line->exchangeRate,
            'fee_amount' => $analyzed->feeAmount,
            'description' => $line->description,
            'structured_remittance' => $line->structuredRemittance,
            'external_tx_ref' => $line->externalTxRef,
            'counterparty_name' => $line->counterpartyName,
            'counterparty_iban' => $line->counterpartyIban,
            'deduplication_hash' => $analyzed->hash !== '' ? $analyzed->hash : null,
            'is_duplicate' => $analyzed->duplicate,
            'errors' => array_map(static function (string $error): array {
                [$code, $detail] = array_pad(explode(':', $error, 2), 2, null);

                return ['code' => $code, 'detail' => $detail];
            }, $line->errors),
            'matched_rule_id' => $outcome->matchedRuleId,
            'rule_matches' => array_map(static fn (array $m): array => [
                'rule_id' => $m['rule_id'], 'name' => $m['name'], 'action_type' => $m['action_type'], 'matched_text' => $m['matched_text'], 'extracted' => $m['extracted'],
            ], $outcome->matches),
            'extracted_invoice_ref' => $outcome->extractedInvoiceRef,
            'extracted_qr_scor_ref' => $outcome->extractedQrScorRef,
            'extracted_customer_code' => $outcome->extractedCustomerCode,
            'classification' => $outcome->classification,
            'posting_mode' => $analyzed->postingMode->value,
            'target_gl_account_id' => $analyzed->targetGlAccountId,
            'overridden' => $analyzed->override !== null,
            'raw' => $line->raw,
        ];
    }
}
