<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Support\DateParser;
use Modules\UniversalBankStatementImporter\Domain\Support\Money;
use Modules\UniversalBankStatementImporter\Domain\Support\NumberParser;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

/**
 * Open Financial Exchange (OFX 1.x SGML with unclosed leaf tags, OFX 2.x XML; bank `STMTRS` and credit card `CCSTMTRS` statements) and Quicken
 * Interchange Format (`!Type:Bank` / `!Type:CCard`, one entry per `^`).
 */
final class OfxQifParser implements BankStatementParserInterface
{
    public function supports(FileFormat $format): bool
    {
        return $format === FileFormat::OFX || $format === FileFormat::QIF;
    }

    public function parse(string $content, ParserContext $context): array
    {
        $content = ltrim($content, "\xEF\xBB\xBF");

        if (preg_match('/^\s*!(?:Type|Account|Option|Clear)/i', $content) === 1) {
            return [$this->qif($this->toUtf8($content, null), $context)];
        }

        return $this->ofx($content, $context);
    }

    /**
     * @return list<ParsedStatement>
     */
    private function ofx(string $content, ParserContext $context): array
    {
        $charset = preg_match('/CHARSET:\s*(\w+)/i', $content, $m) === 1 ? strtoupper($m[1]) : null;
        $content = $this->toUtf8($content, $charset);

        if (preg_match_all('/<(STMTRS|CCSTMTRS)>(.*?)<\/\1>/is', $content, $blocks, PREG_SET_ORDER) < 1) {
            throw new StatementParseException('ofx_no_statement');
        }

        $statements = [];

        foreach ($blocks as $block) {
            $statements[] = $this->ofxStatement($block[2], $context);
        }

        return $statements;
    }

    private function ofxStatement(string $block, ParserContext $context): ParsedStatement
    {
        $currency = strtoupper($this->leaf($block, 'CURDEF') ?? $context->defaultCurrency);
        $accountId = strtoupper(str_replace(' ', '', $this->leaf($block, 'ACCTID') ?? ''));
        $lines = [];

        if (preg_match_all('/<STMTTRN>(.*?)<\/STMTTRN>/is', $block, $transactions) > 0) {
            foreach ($transactions[1] as $index => $transaction) {
                $lines[] = $this->ofxLine($index + 1, $transaction, $currency);
            }
        }

        $ledger = preg_match('/<LEDGERBAL>(.*?)<\/LEDGERBAL>/is', $block, $m) === 1 ? $m[1] : null;
        $closing = $ledger !== null ? $this->leaf($ledger, 'BALAMT') : null;
        $closingDate = $ledger !== null ? $this->ofxDate($this->leaf($ledger, 'DTASOF')) : null;

        return new ParsedStatement(
            format: FileFormat::OFX,
            statementNumber: $accountId !== '' ? $accountId.'-'.($this->ofxDate($this->leaf($block, 'DTEND')) ?? $closingDate ?? '') : null,
            accountIban: preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{10,30}$/', $accountId) === 1 ? $accountId : null,
            currency: $currency,
            periodFrom: $this->ofxDate($this->leaf($block, 'DTSTART')),
            periodTo: $this->ofxDate($this->leaf($block, 'DTEND')) ?? $closingDate,
            openingBalance: null,
            closingBalance: $closing !== null ? Money::amount((string) NumberParser::parse($closing)) : null,
            lines: $lines,
        );
    }

    private function ofxLine(int $number, string $transaction, string $currency): ParsedLine
    {
        $posted = $this->ofxDate($this->leaf($transaction, 'DTPOSTED'));
        $amountText = $this->leaf($transaction, 'TRNAMT');

        if ($posted === null || $amountText === null) {
            throw new StatementParseException('ofx_invalid_transaction', ['line' => $number]);
        }

        $amount = Money::amount((string) NumberParser::parse($amountText));
        $name = $this->text($this->leaf($transaction, 'NAME'));
        $memo = $this->text($this->leaf($transaction, 'MEMO'));
        $description = implode(' - ', array_unique(array_filter([$name, $memo], static fn (?string $v): bool => $v !== null && $v !== '')));
        $original = preg_match('/<(?:ORIGCURRENCY|CURRENCY)>(.*?)<\/(?:ORIGCURRENCY|CURRENCY)>/is', $transaction, $m) === 1 ? $m[1] : null;
        $originalCurrency = $original !== null ? strtoupper((string) $this->leaf($original, 'CURSYM')) : null;
        $rate = $original !== null ? $this->leaf($original, 'CURRATE') : null;
        $originalAmount = null;

        if ($originalCurrency !== null && $originalCurrency !== '' && $originalCurrency !== $currency && $rate !== null) {
            $rateValue = NumberParser::parse($rate);

            if ($rateValue !== null && bccomp($rateValue, '0', 8) === 1) {
                $originalAmount = bcmul($amount, $rateValue, Money::SCALE);
                $rate = Money::rate($rateValue);
            }
        }

        $reference = $this->leaf($transaction, 'FITID') ?? $this->leaf($transaction, 'REFNUM') ?? $this->leaf($transaction, 'CHECKNUM');

        return new ParsedLine(
            lineNumber: $number,
            bookingDate: $posted,
            valueDate: $this->ofxDate($this->leaf($transaction, 'DTUSER')) ?? $this->ofxDate($this->leaf($transaction, 'DTAVAIL')) ?? $posted,
            amount: $amount,
            currency: $currency,
            originalAmount: $originalAmount,
            originalCurrency: $originalAmount !== null ? $originalCurrency : null,
            exchangeRate: $originalAmount !== null ? $rate : null,
            description: $description,
            structuredRemittance: array_filter(['transaction_type' => $this->leaf($transaction, 'TRNTYPE'), 'check_number' => $this->leaf($transaction, 'CHECKNUM')], static fn (mixed $v): bool => $v !== null),
            externalTxRef: $reference,
            counterpartyName: $name,
            raw: ['transaction' => trim($transaction)],
        );
    }

    private function qif(string $content, ParserContext $context): ParsedStatement
    {
        $entries = [];
        $entry = [];

        foreach (preg_split('/\R/', $content) ?: [] as $line) {
            $line = rtrim($line);

            if ($line === '' || $line[0] === '!') {
                continue;
            }

            if ($line[0] === '^') {
                if ($entry !== []) {
                    $entries[] = $entry;
                }

                $entry = [];

                continue;
            }

            $entry[$line[0]] = trim(substr($line, 1));
        }

        if ($entry !== []) {
            $entries[] = $entry;
        }

        $lines = [];
        $opening = null;
        $dates = [];

        foreach ($entries as $e) {
            $amountText = $e['T'] ?? $e['U'] ?? null;

            if (! isset($e['D']) || $amountText === null) {
                throw new StatementParseException('qif_invalid_entry', ['line' => count($lines) + 1]);
            }

            $amount = Money::amount((string) NumberParser::parse($amountText));

            if (strcasecmp($e['P'] ?? '', 'Opening Balance') === 0) {
                $opening = $amount;

                continue;
            }

            $date = $this->qifDate($e['D'], $context->config->dateFormat);
            $dates[] = $date;
            $payee = $this->text($e['P'] ?? null);
            $memo = $this->text($e['M'] ?? null);

            $lines[] = new ParsedLine(
                lineNumber: count($lines) + 1,
                bookingDate: $date,
                valueDate: $date,
                amount: $amount,
                currency: $context->defaultCurrency,
                description: implode(' - ', array_unique(array_filter([$payee, $memo], static fn (?string $v): bool => $v !== null && $v !== ''))),
                structuredRemittance: array_filter(['category' => $this->text($e['L'] ?? null), 'cleared' => $e['C'] ?? null], static fn (mixed $v): bool => $v !== null && $v !== ''),
                externalTxRef: $this->text($e['N'] ?? null),
                counterpartyName: $payee,
                raw: $e,
            );
        }

        sort($dates);

        return new ParsedStatement(
            format: FileFormat::QIF,
            statementNumber: null,
            accountIban: $context->accountIban,
            currency: $context->defaultCurrency,
            periodFrom: $dates[0] ?? null,
            periodTo: $dates !== [] ? $dates[count($dates) - 1] : null,
            openingBalance: $opening,
            closingBalance: null,
            lines: $lines,
        );
    }

    /**
     * QIF dates are `M/D/YYYY` unless the profile says otherwise; `D/M'YY` writes the apostrophe for years after 1999.
     */
    private function qifDate(string $value, string $format): string
    {
        $value = str_replace(' ', '', $value);
        $value = (string) preg_replace("/'(\\d{2})$/", '/20$1', $value);
        $value = (string) preg_replace_callback('/\/(\d{2})$/', static fn (array $m): string => '/'.((int) $m[1] >= 70 ? '19' : '20').$m[1], $value);

        if ($format !== 'auto') {
            return DateParser::parse($value, $format);
        }

        foreach (['MM/dd/yyyy', 'yyyy-MM-dd', 'dd.MM.yyyy'] as $candidate) {
            try {
                return DateParser::parse($value, $candidate);
            } catch (StatementParseException) {
                continue;
            }
        }

        throw new StatementParseException('invalid_date', ['value' => $value]);
    }

    /**
     * Value of a leaf tag, open (SGML) or closed (XML); null when absent or empty.
     */
    private function leaf(string $block, string $tag): ?string
    {
        if (preg_match('/<'.$tag.'>\s*([^<\r\n]*)/i', $block, $m) !== 1) {
            return null;
        }

        $value = trim(html_entity_decode($m[1], ENT_QUOTES | ENT_XML1, 'UTF-8'));

        return $value === '' ? null : $value;
    }

    /**
     * `YYYYMMDD[HHMMSS[.XXX][timezone]]` to `Y-m-d`.
     */
    private function ofxDate(?string $value): ?string
    {
        if ($value === null || preg_match('/^(\d{4})(\d{2})(\d{2})/', $value, $m) !== 1 || ! checkdate((int) $m[2], (int) $m[3], (int) $m[1])) {
            return null;
        }

        return $m[1].'-'.$m[2].'-'.$m[3];
    }

    private function text(?string $value): ?string
    {
        $value = $value === null ? null : trim((string) preg_replace('/\s+/u', ' ', $value));

        return $value === '' ? null : $value;
    }

    private function toUtf8(string $content, ?string $charset): string
    {
        if ($charset === 'UTF-8' || ($charset === null && mb_check_encoding($content, 'UTF-8'))) {
            return $content;
        }

        return mb_convert_encoding($content, 'UTF-8', $charset === '1252' || $charset === null ? 'Windows-1252' : 'ISO-8859-1');
    }
}
