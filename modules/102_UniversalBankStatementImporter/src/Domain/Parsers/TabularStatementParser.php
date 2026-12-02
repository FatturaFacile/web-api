<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use DateTimeInterface;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\AmountMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\InvalidRegexException;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Support\DateParser;
use Modules\UniversalBankStatementImporter\Domain\Support\Money;
use Modules\UniversalBankStatementImporter\Domain\Support\NumberParser;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

/**
 * Universal CSV and spreadsheet reader driven by a profile: header row offset, footer rows, delimiter and encoding, column mapping by header name or
 * position, date and number formats, and the three ways a file expresses the direction (signed amount, debit and credit columns, amount plus a
 * CR/DR or +/- column). Optional fee, original amount / currency and exchange rate columns, and balance cells (`B2`) for exports that print them.
 * A row that cannot be read becomes a line with errors (reported, never imported) instead of failing the whole file.
 */
final class TabularStatementParser implements BankStatementParserInterface
{
    public function __construct(private readonly TabularGridReader $grid) {}

    public function supports(FileFormat $format): bool
    {
        return $format === FileFormat::CSV || $format === FileFormat::XLSX;
    }

    public function parse(string $content, ParserContext $context): array
    {
        $config = $context->config;
        $grid = $this->grid->read($content, $config);
        $rows = $grid['rows'];
        $headerRow = $config->headerRowIndex >= 0 ? ($rows[$config->headerRowIndex] ?? null) : null;

        if ($config->headerRowIndex >= 0 && $headerRow === null) {
            throw new StatementParseException('tabular_no_header');
        }

        [$columns, $warnings] = $this->resolveColumns($config, $headerRow === null ? null : array_map(TabularGridReader::cellText(...), $headerRow));
        $first = $config->headerRowIndex + 1;
        $last = $this->lastDataRow($rows, $config->skipFooterRows);
        $lines = [];

        for ($index = $first; $index <= $last; $index++) {
            $row = $rows[$index] ?? [];

            if ($this->isEmpty($row) || $this->isSkipped($row, $config)) {
                continue;
            }

            $lines[] = $this->line($index + 1, $row, $headerRow, $columns, $config, $context);
        }

        if ($lines === []) {
            throw new StatementParseException('tabular_no_data');
        }

        $valid = array_values(array_filter($lines, static fn (ParsedLine $line): bool => $line->errors === []));
        $dates = array_map(static fn (ParsedLine $line): string => $line->bookingDate, $valid);
        sort($dates);
        $currency = $config->currency ?? ($valid[0]->currency ?? $context->defaultCurrency);

        return [new ParsedStatement(
            format: $grid['is_spreadsheet'] ? FileFormat::XLSX : FileFormat::CSV,
            statementNumber: null,
            accountIban: $context->accountIban,
            currency: $currency,
            periodFrom: $dates[0] ?? null,
            periodTo: $dates !== [] ? $dates[count($dates) - 1] : null,
            openingBalance: $this->balanceCell($rows, $config->openingBalanceCell, $config),
            closingBalance: $this->balanceCell($rows, $config->closingBalanceCell, $config),
            lines: $lines,
            warnings: $warnings,
        )];
    }

    /**
     * @param  list<string>|null  $header
     * @return array{0: array<string, int>, 1: list<string>} the resolved column positions and the warnings of the optional columns that are missing
     */
    private function resolveColumns(ParserConfig $config, ?array $header): array
    {
        $columns = [];
        $unresolved = [];

        foreach ($config->columnMappings as $field => $column) {
            if (is_int($column)) {
                $columns[$field] = $column;

                continue;
            }

            $found = null;
            $alternatives = array_map('trim', explode('|', $column));

            if ($header !== null) {
                foreach ($alternatives as $alternative) {
                    foreach ($header as $position => $title) {
                        if (mb_strtolower(trim($title)) === mb_strtolower($alternative)) {
                            $found = $position;
                            break 2;
                        }
                    }
                }
            }

            if ($found === null && count($alternatives) === 1 && ctype_digit($column)) {
                $found = (int) $column;
            }

            if ($found === null) {
                $unresolved[$field] = $column;

                continue;
            }

            $columns[$field] = $found;
        }

        $complete = (isset($columns['booking_date']) || isset($columns['value_date'])) && match ($config->amountMode) {
            AmountMode::SINGLE_SIGNED => isset($columns['amount']),
            AmountMode::SEPARATE_DEBIT_CREDIT => isset($columns['debit_amount']) || isset($columns['credit_amount']),
            AmountMode::SIGN_COLUMN => isset($columns['amount'], $columns['sign']),
        };

        if (! $complete) {
            // A mapped column that is missing from the header of a required field names itself in the error; an unmapped one is an incomplete mapping.
            foreach (['booking_date', 'value_date', 'amount', 'sign', 'debit_amount', 'credit_amount'] as $field) {
                if (isset($unresolved[$field])) {
                    throw new StatementParseException('tabular_column_not_found', ['column' => $unresolved[$field], 'field' => $field]);
                }
            }

            throw new StatementParseException('tabular_mapping_incomplete');
        }

        // Optional columns (reference, original amount, exchange rate...) that this export does not carry are reported, not fatal.
        $missing = array_map(static fn (string $field): string => 'tabular_optional_column_missing:'.$field, array_keys($unresolved));

        return [$columns, $missing];
    }

    /**
     * @param  list<list<mixed>>  $rows
     */
    private function lastDataRow(array $rows, int $footerRows): int
    {
        $last = count($rows) - 1;
        $skipped = 0;

        while ($last >= 0 && $skipped < $footerRows) {
            if (! $this->isEmpty($rows[$last])) {
                $skipped++;
            }

            $last--;
        }

        return $last;
    }

    /**
     * @param  array<int, mixed>  $row
     */
    private function isEmpty(array $row): bool
    {
        foreach ($row as $cell) {
            if ($cell !== null && trim(TabularGridReader::cellText($cell)) !== '') {
                return false;
            }
        }

        return true;
    }

    /**
     * @param  array<int, mixed>  $row
     */
    private function isSkipped(array $row, ParserConfig $config): bool
    {
        if ($config->skipRowPattern === null) {
            return false;
        }

        try {
            return SafeRegex::match($config->skipRowPattern, implode(' ', array_map(TabularGridReader::cellText(...), $row))) !== null;
        } catch (InvalidRegexException) {
            throw new StatementParseException('tabular_invalid_skip_pattern');
        }
    }

    /**
     * @param  array<int, mixed>  $row
     * @param  array<int, mixed>|null  $header
     * @param  array<string, int>  $columns
     */
    private function line(int $number, array $row, ?array $header, array $columns, ParserConfig $config, ParserContext $context): ParsedLine
    {
        $raw = [];

        foreach ($row as $position => $cell) {
            $title = $header !== null && isset($header[$position]) && trim(TabularGridReader::cellText($header[$position])) !== '' ? TabularGridReader::cellText($header[$position]) : (string) $position;
            $raw[$title] = TabularGridReader::cellText($cell);
        }

        try {
            $booking = $this->date($row, $columns['booking_date'] ?? $columns['value_date'], $config);
            $value = isset($columns['value_date']) && $this->cell($row, $columns['value_date']) !== null ? $this->date($row, $columns['value_date'], $config) : $booking;
            [$amount, $fee] = $this->amounts($row, $columns, $config);
            $currency = isset($columns['currency']) ? strtoupper((string) $this->text($row, $columns['currency'])) : '';
            $currency = preg_match('/^[A-Z]{3}$/', $currency) === 1 ? $currency : ($config->currency ?? $context->defaultCurrency);
            $originalAmount = isset($columns['original_amount']) ? NumberParser::parse($this->numberCell($row, $columns['original_amount']), $config->decimalSeparator, $config->thousandsSeparator) : null;
            $originalCurrency = isset($columns['original_currency']) ? strtoupper((string) $this->text($row, $columns['original_currency'])) : '';
            $rate = isset($columns['exchange_rate']) ? $this->rate($this->numberCell($row, $columns['exchange_rate'])) : null;
            $hasOriginal = $originalAmount !== null && preg_match('/^[A-Z]{3}$/', $originalCurrency) === 1;

            return new ParsedLine(
                lineNumber: $number,
                bookingDate: $booking,
                valueDate: $value,
                amount: $amount,
                currency: $currency,
                originalAmount: $hasOriginal ? Money::amount($originalAmount) : null,
                originalCurrency: $hasOriginal ? $originalCurrency : null,
                exchangeRate: $rate !== null && bccomp($rate, '0', 8) === 1 ? Money::rate($rate) : null,
                feeAmount: $fee,
                description: (string) $this->text($row, $columns['description'] ?? null),
                externalTxRef: $this->text($row, $columns['reference'] ?? null),
                counterpartyName: $this->text($row, $columns['counterparty_name'] ?? null),
                counterpartyIban: $this->iban($this->text($row, $columns['counterparty_iban'] ?? null)),
                raw: $raw,
            );
        } catch (StatementParseException $e) {
            return new ParsedLine(lineNumber: $number, bookingDate: '', valueDate: '', amount: '0.0000', currency: $context->defaultCurrency, raw: $raw, errors: [$e->errorKey.($e->replace !== [] ? ':'.implode(',', array_map('strval', $e->replace)) : '')]);
        }
    }

    /**
     * @param  array<int, mixed>  $row
     * @param  array<string, int>  $columns
     * @return array{0: string, 1: string|null} the signed amount booked on the account and the positive fee
     */
    private function amounts(array $row, array $columns, ParserConfig $config): array
    {
        $number = fn (?int $column): ?string => $column === null ? null : NumberParser::parse($this->numberCell($row, $column), $config->decimalSeparator, $config->thousandsSeparator);

        $amount = match ($config->amountMode) {
            AmountMode::SINGLE_SIGNED => $this->invert($number($columns['amount']), $config),
            AmountMode::SEPARATE_DEBIT_CREDIT => $this->debitCredit($number($columns['debit_amount'] ?? null), $number($columns['credit_amount'] ?? null)),
            AmountMode::SIGN_COLUMN => $this->signed($number($columns['amount']), (string) $this->text($row, $columns['sign']), $config),
        };

        if ($amount === null) {
            throw new StatementParseException('tabular_missing_amount');
        }

        $fee = $number($columns['fee_amount'] ?? null);
        $fee = $fee === null || bccomp($fee, '0', 8) === 0 ? null : Money::abs($fee);

        // The fee always lowers the balance: a credit of 100 with fee 1.50 is 98.50 on the account, a debit of -100 with fee 1 is -101.
        if ($fee !== null && $config->feeMode === 'gross_in_amount') {
            $amount = Money::sub($amount, $fee);
        }

        return [Money::amount($amount), $fee];
    }

    private function invert(?string $amount, ParserConfig $config): ?string
    {
        return $amount !== null && $config->invertSign ? Money::negate($amount) : $amount;
    }

    private function debitCredit(?string $debit, ?string $credit): ?string
    {
        if ($debit === null && $credit === null) {
            return null;
        }

        return Money::sub(Money::abs($credit ?? '0'), Money::abs($debit ?? '0'));
    }

    private function signed(?string $amount, string $marker, ParserConfig $config): ?string
    {
        if ($amount === null) {
            return null;
        }

        $marker = strtoupper(trim($marker));

        return match (true) {
            in_array($marker, $config->signValues['credit'], true) => Money::abs($amount),
            in_array($marker, $config->signValues['debit'], true) => Money::negate(Money::abs($amount)),
            default => throw new StatementParseException('tabular_unknown_sign', ['value' => $marker]),
        };
    }

    /**
     * @param  array<int, mixed>  $row
     */
    private function date(array $row, int $column, ParserConfig $config): string
    {
        $cell = $this->cell($row, $column);

        if ($cell === null || (is_string($cell) && trim($cell) === '')) {
            throw new StatementParseException('tabular_missing_date');
        }

        return DateParser::parse($cell instanceof DateTimeInterface || is_int($cell) || is_float($cell) ? $cell : (string) $cell, $config->dateFormat);
    }

    /**
     * @param  array<int, mixed>  $row
     */
    private function cell(array $row, int $column): string|int|float|DateTimeInterface|null
    {
        $value = $row[$column] ?? null;

        return is_string($value) || is_int($value) || is_float($value) || $value instanceof DateTimeInterface ? $value : (is_bool($value) ? (int) $value : null);
    }

    /**
     * A cell read as a number: a date cell in a number column is an error of the mapping, not a number.
     *
     * @param  array<int, mixed>  $row
     */
    private function numberCell(array $row, int $column): string|int|float|null
    {
        $value = $this->cell($row, $column);

        if ($value instanceof DateTimeInterface) {
            throw new StatementParseException('invalid_number', ['value' => $value->format('Y-m-d')]);
        }

        return $value;
    }

    /**
     * An exchange rate never carries a thousands separator: the point or the comma is the decimal separator whatever the amount format of the file is.
     */
    private function rate(string|int|float|null $cell): ?string
    {
        $rate = NumberParser::parse(is_string($cell) ? str_replace(',', '.', $cell) : $cell, '.', null);

        return $rate !== null && bccomp($rate, '0', 8) === 1 ? $rate : null;
    }

    /**
     * @param  array<int, mixed>  $row
     */
    private function text(array $row, ?int $column): ?string
    {
        if ($column === null) {
            return null;
        }

        $text = trim(TabularGridReader::cellText($row[$column] ?? null));

        return $text === '' ? null : (string) preg_replace('/\s+/u', ' ', $text);
    }

    private function iban(?string $value): ?string
    {
        $candidate = $value === null ? null : strtoupper(str_replace(' ', '', $value));

        return $candidate !== null && preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{10,30}$/', $candidate) === 1 ? $candidate : null;
    }

    /**
     * A balance printed in a cell of the file, addressed like a spreadsheet (`B2`), counted on the raw rows before the header offset.
     *
     * @param  list<list<mixed>>  $rows
     */
    private function balanceCell(array $rows, ?string $address, ParserConfig $config): ?string
    {
        if ($address === null) {
            return null;
        }

        if (preg_match('/^([A-Z]+)(\d+)$/', $address, $m) !== 1) {
            throw new StatementParseException('tabular_invalid_cell', ['value' => $address]);
        }

        $column = 0;

        foreach (str_split($m[1]) as $letter) {
            $column = $column * 26 + (ord($letter) - 64);
        }

        $cell = $rows[(int) $m[2] - 1][$column - 1] ?? null;
        $value = is_string($cell) || is_int($cell) || is_float($cell) ? NumberParser::parse($cell, $config->decimalSeparator, $config->thousandsSeparator) : null;

        if ($value === null) {
            throw new StatementParseException('tabular_balance_cell_empty', ['value' => $address]);
        }

        return Money::amount($value);
    }
}
