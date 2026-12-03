<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Support\Money;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

/**
 * BAI2 cash management statements: 01 file header, 02 group header, 03 account identifier and summary (ledger balances 010 / 015), 16 transaction detail,
 * 88 continuation, 49 account trailer (control total and record count are verified), 98 group trailer, 99 file trailer. Amounts carry no decimal point
 * and are converted with the minor units of the account currency. One statement per 03 record.
 */
final class Bai2Parser implements BankStatementParserInterface
{
    private const array OPENING_TYPES = ['010', '040'];

    private const array CLOSING_TYPES = ['015', '045'];

    public function supports(FileFormat $format): bool
    {
        return $format === FileFormat::BAI2;
    }

    public function parse(string $content, ParserContext $context): array
    {
        $content = str_replace(["\r\n", "\r"], "\n", ltrim($content, "\xEF\xBB\xBF"));

        if (! mb_check_encoding($content, 'UTF-8')) {
            $content = mb_convert_encoding($content, 'UTF-8', 'ISO-8859-1');
        }

        $records = $this->records($content);

        if ($records === [] || $records[0]['type'] !== '01') {
            throw new StatementParseException('bai2_invalid_file');
        }

        $statements = [];
        $groupCurrency = $context->defaultCurrency;
        $groupDate = null;
        $account = null;

        foreach ($records as $record) {
            switch ($record['type']) {
                case '02':
                    $groupCurrency = strtoupper(trim($record['fields'][6] ?? '')) ?: $context->defaultCurrency;
                    $groupDate = $this->date($record['fields'][4] ?? '');
                    break;
                case '03':
                    $account = $this->openAccount($record, $groupCurrency, $groupDate);
                    break;
                case '16':
                    if ($account === null) {
                        throw new StatementParseException('bai2_detail_outside_account');
                    }

                    $account['lines'][] = $this->detail($record, count($account['lines']) + 1, $account['currency'], $account['asOf'], $account['warnings']);
                    $account['sum'] = Money::add($account['sum'], $this->minor($record['fields'][2] ?? '0', $account['currency']));
                    $account['count']++;
                    break;
                case '49':
                    if ($account !== null) {
                        $statements[] = $this->closeAccount($account, $record);
                        $account = null;
                    }
                    break;
            }

            if ($account !== null && in_array($record['type'], ['03', '16'], true)) {
                $account['records'] += 1 + $record['continuations'];
            }
        }

        if ($account !== null) {
            $account['warnings'][] = 'bai2_missing_account_trailer';
            $statements[] = $this->closeAccount($account, null);
        }

        if ($statements === []) {
            throw new StatementParseException('bai2_no_account');
        }

        return $statements;
    }

    /**
     * Logical records: the 88 continuation records are appended to the record they continue.
     *
     * @return list<array{type: string, fields: list<string>, continuations: int}>
     */
    private function records(string $content): array
    {
        $records = [];

        foreach (explode("\n", $content) as $line) {
            $line = trim($line);

            if ($line === '') {
                continue;
            }

            if (str_starts_with($line, '88,') && $records !== []) {
                $last = count($records) - 1;
                $records[$last]['raw'] = rtrim($records[$last]['raw'], '/').','.substr($line, 3);
                $records[$last]['continuations']++;

                continue;
            }

            $records[] = ['raw' => $line, 'continuations' => 0];
        }

        return array_map(static function (array $record): array {
            $fields = explode(',', rtrim($record['raw'], '/'));

            return ['type' => $fields[0], 'fields' => $fields, 'continuations' => $record['continuations']];
        }, $records);
    }

    /**
     * @param  array{type: string, fields: list<string>, continuations: int}  $record
     * @return array<string, mixed>
     */
    private function openAccount(array $record, string $groupCurrency, ?string $groupDate): array
    {
        $fields = $record['fields'];
        $currency = strtoupper(trim($fields[2] ?? '')) ?: $groupCurrency;
        $opening = null;
        $closing = null;
        $summarySum = '0';
        $i = 3;

        while ($i + 3 < count($fields) + 1 && isset($fields[$i])) {
            $type = trim($fields[$i]);
            $amount = trim($fields[$i + 1] ?? '');
            $fundsType = strtoupper(trim($fields[$i + 3] ?? ''));
            $step = 4;

            if ($fundsType === 'S') {
                $step = 7;
            } elseif ($fundsType === 'V') {
                $step = 6;
            } elseif ($fundsType === 'D') {
                $step = 5 + 2 * (int) ($fields[$i + 4] ?? 0);
            }

            if ($amount !== '' && preg_match('/^[+-]?\d+$/', $amount) === 1) {
                $value = $this->minor($amount, $currency);
                $summarySum = Money::add($summarySum, $value);

                if (in_array($type, self::OPENING_TYPES, true) && $opening === null) {
                    $opening = $value;
                } elseif (in_array($type, self::CLOSING_TYPES, true) && $closing === null) {
                    $closing = $value;
                }
            }

            $i += $step;
        }

        return [
            'account' => trim($fields[1] ?? ''),
            'currency' => $currency,
            'asOf' => $groupDate,
            'opening' => $opening,
            'closing' => $closing,
            'summarySum' => $summarySum,
            'sum' => '0',
            'count' => 0,
            'records' => 0,
            'lines' => [],
            'warnings' => [],
        ];
    }

    /**
     * @param  array{type: string, fields: list<string>, continuations: int}  $record
     * @param  list<string>  $warnings
     */
    private function detail(array $record, int $number, string $currency, ?string $asOf, array &$warnings): ParsedLine
    {
        $fields = $record['fields'];
        $typeCode = trim($fields[1] ?? '');
        $units = $this->minor($fields[2] ?? '0', $currency);
        $fundsType = strtoupper(trim($fields[3] ?? ''));
        $index = 4 + match ($fundsType) {
            'S' => 3,
            'V' => 2,
            'D' => 1 + 2 * (int) ($fields[4] ?? 0),
            default => 0,
        };
        $bankReference = trim($fields[$index] ?? '');
        $customerReference = trim($fields[$index + 1] ?? '');
        $text = trim(implode(',', array_slice($fields, $index + 2)));
        $code = (int) $typeCode;

        if ($code >= 100 && $code < 400) {
            $amount = $units;
        } elseif ($code >= 400 && $code < 700) {
            $amount = Money::negate($units);
        } else {
            $amount = $units;
            $warnings[] = 'bai2_unclassified_type_code:'.$typeCode;
        }

        $date = $asOf ?? throw new StatementParseException('bai2_missing_date');
        $reference = $bankReference !== '' ? $bankReference : ($customerReference !== '' ? $customerReference : null);

        return new ParsedLine(
            lineNumber: $number,
            bookingDate: $date,
            valueDate: $date,
            amount: $amount,
            currency: $currency,
            description: trim((string) preg_replace('/\s+/u', ' ', $text)),
            structuredRemittance: array_filter(['bai_type_code' => $typeCode, 'funds_type' => $fundsType !== '' ? $fundsType : null, 'bank_reference' => $bankReference !== '' ? $bankReference : null, 'customer_reference' => $customerReference !== '' ? $customerReference : null], static fn (mixed $v): bool => $v !== null),
            externalTxRef: $reference,
            raw: ['record' => implode(',', $fields)],
        );
    }

    /**
     * @param  array<string, mixed>  $account
     * @param  array{type: string, fields: list<string>, continuations: int}|null  $trailer
     */
    private function closeAccount(array $account, ?array $trailer): ParsedStatement
    {
        $warnings = $account['warnings'];

        if ($trailer !== null) {
            $expectedTotal = $this->minor($trailer['fields'][1] ?? '0', $account['currency']);
            $actualTotal = Money::add($account['summarySum'], $account['sum']);

            if (Money::compare($expectedTotal, $actualTotal) !== 0) {
                $warnings[] = 'bai2_control_total_mismatch';
            }

            $expectedRecords = (int) ($trailer['fields'][2] ?? 0);

            if ($expectedRecords !== $account['records'] + 1 + $trailer['continuations']) {
                $warnings[] = 'bai2_record_count_mismatch';
            }
        }

        /** @var list<ParsedLine> $lines */
        $lines = $account['lines'];
        $date = $account['asOf'];

        return new ParsedStatement(
            format: FileFormat::BAI2,
            statementNumber: $account['account'] !== '' ? $account['account'].($date !== null ? '-'.$date : '') : null,
            accountIban: preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{10,30}$/', strtoupper($account['account'])) === 1 ? strtoupper($account['account']) : null,
            currency: $account['currency'],
            periodFrom: $date,
            periodTo: $date,
            openingBalance: $account['opening'],
            closingBalance: $account['closing'],
            lines: $lines,
            warnings: array_values(array_unique($warnings)),
        );
    }

    /**
     * BAI amounts are integers in the minor unit of the currency.
     */
    private function minor(string $amount, string $currency): string
    {
        $amount = trim($amount);

        if (preg_match('/^([+-]?)(\d+)$/', $amount, $m) !== 1) {
            throw new StatementParseException('invalid_number', ['value' => $amount]);
        }

        $decimals = Money::minorUnits($currency);
        $digits = str_pad($m[2], $decimals + 1, '0', STR_PAD_LEFT);
        $value = $decimals === 0 ? $digits : substr($digits, 0, -$decimals).'.'.substr($digits, -$decimals);

        return Money::amount(($m[1] === '-' ? '-' : '').$value);
    }

    /**
     * YYMMDD of the group header.
     */
    private function date(string $yymmdd): ?string
    {
        if (preg_match('/^(\d{2})(\d{2})(\d{2})$/', trim($yymmdd), $m) !== 1) {
            return null;
        }

        $year = (int) $m[1] + ((int) $m[1] >= 70 ? 1900 : 2000);

        return checkdate((int) $m[2], (int) $m[3], $year) ? sprintf('%04d-%02d-%02d', $year, (int) $m[2], (int) $m[3]) : null;
    }
}
