<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\ImportRefusedException;
use Modules\UniversalBankStatementImporter\Domain\Support\Money;

/**
 * A file can hold several statements (an MT940 per day, one BAI2 account block per account, a multi-currency fintech export). The ones of the chosen bank
 * account and currency are merged into one statement: the opening balance of the first, the closing balance of the last, the lines in file order. A gap
 * between two statements (closing balance <> next opening balance) is reported as a warning.
 */
final class StatementMerger
{
    /**
     * @param  list<ParsedStatement>  $statements
     *
     * @throws ImportRefusedException when the file holds statements of several accounts or currencies and none can be chosen
     */
    public function merge(array $statements, ?string $accountIban, string $currency): ParsedStatement
    {
        $warnings = [];
        $iban = $accountIban !== null ? $this->normalize($accountIban) : null;
        $candidates = $statements;

        if ($iban !== null) {
            $own = array_values(array_filter($statements, fn (ParsedStatement $s): bool => $s->accountIban !== null && $this->normalize($s->accountIban) === $iban));

            if ($own !== [] && count($own) < count($statements)) {
                $warnings[] = 'other_accounts_skipped';
                $candidates = $own;
            }
        }

        $accounts = array_unique(array_map(static fn (ParsedStatement $s): string => (string) $s->accountIban, $candidates));

        if (count($accounts) > 1) {
            throw new ImportRefusedException('multiple_accounts_in_file', ['count' => count($accounts)]);
        }

        $currencies = array_unique(array_map(static fn (ParsedStatement $s): string => $s->currency, $candidates));

        if (count($currencies) > 1) {
            $inCurrency = array_values(array_filter($candidates, static fn (ParsedStatement $s): bool => $s->currency === $currency));

            if ($inCurrency === []) {
                throw new ImportRefusedException('multiple_currencies_in_file', ['currencies' => implode(', ', $currencies)]);
            }

            $warnings[] = 'other_currencies_skipped';
            $candidates = $inCurrency;
        }

        if (count($candidates) === 1) {
            return $candidates[0]->with(warnings: array_values(array_unique([...$candidates[0]->warnings, ...$warnings])));
        }

        $lines = [];
        $previousClosing = null;

        foreach ($candidates as $index => $statement) {
            if ($index > 0 && $previousClosing !== null && $statement->openingBalance !== null && Money::compare($previousClosing, $statement->openingBalance) !== 0) {
                $warnings[] = 'statement_gap';
            }

            $previousClosing = $statement->closingBalance;
            $warnings = [...$warnings, ...$statement->warnings];

            foreach ($statement->lines as $line) {
                $lines[] = $this->renumber($line, count($lines) + 1);
            }
        }

        $first = $candidates[0];
        $last = $candidates[count($candidates) - 1];
        $from = array_filter(array_map(static fn (ParsedStatement $s): ?string => $s->periodFrom, $candidates));
        $to = array_filter(array_map(static fn (ParsedStatement $s): ?string => $s->periodTo, $candidates));

        return new ParsedStatement(
            format: $first->format,
            statementNumber: $first->statementNumber !== $last->statementNumber ? $first->statementNumber.' … '.$last->statementNumber : $first->statementNumber,
            accountIban: $first->accountIban,
            currency: $first->currency,
            periodFrom: $from === [] ? null : min($from),
            periodTo: $to === [] ? null : max($to),
            openingBalance: $first->openingBalance,
            closingBalance: $last->closingBalance,
            lines: $lines,
            warnings: array_values(array_unique($warnings)),
        );
    }

    private function renumber(ParsedLine $line, int $number): ParsedLine
    {
        return new ParsedLine(
            $number, $line->bookingDate, $line->valueDate, $line->amount, $line->currency, $line->originalAmount, $line->originalCurrency,
            $line->exchangeRate, $line->feeAmount, $line->description, $line->structuredRemittance, $line->externalTxRef, $line->counterpartyName,
            $line->counterpartyIban, $line->raw, $line->errors,
        );
    }

    private function normalize(string $iban): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', $iban));
    }
}
