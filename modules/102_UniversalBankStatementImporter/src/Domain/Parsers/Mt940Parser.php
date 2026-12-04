<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use DateTimeImmutable;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Support\Money;
use Modules\UniversalBankStatementImporter\Domain\Support\StatementDeduplicationHash;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

/**
 * SWIFT MT940 (customer statement) and MT942 (interim transaction report), with or without the `{1:}{2:}{4: ... -}` message envelope and with any number
 * of statements per file. Reads :20: :21: :25: :28C: :60F/M: :61: :86: :62F/M: :64: :65: (and :34F: :13D: :90D/C: of the MT942).
 */
final class Mt940Parser implements BankStatementParserInterface
{
    public function supports(FileFormat $format): bool
    {
        return $format === FileFormat::MT940 || $format === FileFormat::MT942;
    }

    public function parse(string $content, ParserContext $context): array
    {
        $content = str_replace(["\r\n", "\r"], "\n", ltrim($content, "\xEF\xBB\xBF"));

        if (! mb_check_encoding($content, 'UTF-8')) {
            $content = mb_convert_encoding($content, 'UTF-8', 'ISO-8859-1');
        }

        $statements = [];

        foreach ($this->messages($content) as $body) {
            foreach ($this->statementBlocks($this->tags($body)) as $tags) {
                $statements[] = $this->statement($tags, $context);
            }
        }

        if ($statements === []) {
            throw new StatementParseException('mt940_no_statement');
        }

        return $statements;
    }

    /**
     * @return list<string>
     */
    private function messages(string $content): array
    {
        if (preg_match_all('/\{4:\s*(.*?)\s*-?\}/s', $content, $matches) > 0) {
            return $matches[1];
        }

        return [$content];
    }

    /**
     * @return list<array{0: string, 1: string}>
     */
    private function tags(string $body): array
    {
        $tags = [];

        foreach (explode("\n", $body) as $line) {
            if (preg_match('/^:(\d{2}[A-Z]?):(.*)$/', $line, $m) === 1) {
                $tags[] = [$m[1], $m[2]];
            } elseif ($tags !== [] && trim($line) !== '' && trim($line) !== '-' && ! str_starts_with($line, '{')) {
                $tags[count($tags) - 1][1] .= "\n".$line;
            }
        }

        return $tags;
    }

    /**
     * A new statement starts at each :20: tag.
     *
     * @param  list<array{0: string, 1: string}>  $tags
     * @return list<list<array{0: string, 1: string}>>
     */
    private function statementBlocks(array $tags): array
    {
        $blocks = [];
        $current = [];

        foreach ($tags as $tag) {
            if ($tag[0] === '20' && $current !== []) {
                $blocks[] = $current;
                $current = [];
            }

            $current[] = $tag;
        }

        if ($current !== []) {
            $blocks[] = $current;
        }

        return $blocks;
    }

    /**
     * @param  list<array{0: string, 1: string}>  $tags
     */
    private function statement(array $tags, ParserContext $context): ParsedStatement
    {
        $reference = null;
        $sequence = null;
        $account = null;
        $opening = null;
        $closing = null;
        $isInterim = false;
        $entries = [];

        foreach ($tags as [$tag, $value]) {
            $value = trim($value);

            switch ($tag) {
                case '20':
                    $reference = $value;
                    break;
                case '25':
                case '25P':
                    $account = $value;
                    break;
                case '28C':
                case '28':
                    $sequence = $value;
                    break;
                case '60F':
                case '60M':
                    $opening ??= $this->balance($value);
                    break;
                case '62F':
                case '62M':
                    $closing = $this->balance($value);
                    break;
                case '34F':
                case '13D':
                    $isInterim = true;
                    break;
                case '61':
                    $entries[] = ['61' => $value, '86' => null];
                    break;
                case '86':
                    if ($entries !== [] && $entries[count($entries) - 1]['86'] === null) {
                        $entries[count($entries) - 1]['86'] = $value;
                    }
                    break;
            }
        }

        $currency = $opening['currency'] ?? $closing['currency'] ?? $context->defaultCurrency;
        $lines = [];

        foreach ($entries as $index => $entry) {
            $lines[] = $this->line($index + 1, $entry['61'], $entry['86'], $currency);
        }

        return new ParsedStatement(
            format: $isInterim ? FileFormat::MT942 : FileFormat::MT940,
            statementNumber: $sequence ?? $reference,
            accountIban: $this->iban($account),
            currency: $currency,
            periodFrom: $opening['date'] ?? null,
            periodTo: $closing['date'] ?? null,
            openingBalance: $opening['amount'] ?? null,
            closingBalance: $closing['amount'] ?? null,
            lines: $lines,
        );
    }

    /**
     * @return array{amount: string, date: string, currency: string}
     */
    private function balance(string $value): array
    {
        if (preg_match('/^([CD])(\d{6})([A-Z]{3})([\d,]+)/', $value, $m) !== 1) {
            throw new StatementParseException('mt940_invalid_balance', ['value' => $value]);
        }

        $amount = Money::amount(str_replace(',', '.', $m[4]));

        return ['amount' => $m[1] === 'D' ? Money::negate($amount) : $amount, 'date' => $this->date($m[2]), 'currency' => $m[3]];
    }

    private function line(int $number, string $entry, ?string $information, string $currency): ParsedLine
    {
        $parts = explode("\n", $entry, 2);
        $head = trim($parts[0]);
        $supplementary = trim($parts[1] ?? '');

        if (preg_match('/^(\d{6})(\d{4})?(RC|RD|C|D)([A-Z])?(\d+(?:,\d*)?)([NSF][A-Z0-9]{3})(.*)$/', $head, $m) !== 1) {
            throw new StatementParseException('mt940_invalid_entry', ['value' => mb_substr($head, 0, 60), 'line' => $number]);
        }

        $valueDate = $this->date($m[1]);
        $bookingDate = $m[2] !== '' ? $this->entryDate($m[2], $valueDate) : $valueDate;
        $amount = Money::amount(str_replace(',', '.', $m[5]));
        $debit = $m[3] === 'D' || $m[3] === 'RC';
        $references = explode('//', $m[7], 2);
        $customerReference = trim($references[0]);
        $bankReference = trim($references[1] ?? '');
        $info = $information !== null ? Mt940InformationParser::parse($information) : null;
        $description = $info['description'] ?? '';

        if ($description === '' && $supplementary !== '') {
            $description = trim((string) preg_replace('/\s+/u', ' ', $supplementary));
        }

        $tags = $info['tags'] ?? [];
        $externalRef = $bankReference !== '' ? $bankReference : (StatementDeduplicationHash::normalizeReference($customerReference) !== null ? $customerReference : null);
        $externalRef ??= $tags['EREF'] ?? $tags['KREF'] ?? null;

        if ($externalRef !== null && StatementDeduplicationHash::normalizeReference($externalRef) === null) {
            $externalRef = null;
        }

        return new ParsedLine(
            lineNumber: $number,
            bookingDate: $bookingDate,
            valueDate: $valueDate,
            amount: $debit ? Money::negate($amount) : $amount,
            currency: $currency,
            description: $description,
            structuredRemittance: array_filter([
                'tags' => $tags !== [] ? $tags : null,
                'gvc' => $info['gvc'] ?? null,
                'booking_text' => $info['booking_text'] ?? null,
                'primanota' => $info['primanota'] ?? null,
                'transaction_type' => $m[6],
                'customer_reference' => $customerReference !== '' ? $customerReference : null,
                'bank_reference' => $bankReference !== '' ? $bankReference : null,
                'counterparty_bic' => $info['counterparty_bic'] ?? null,
                'is_reversal' => $m[3][0] === 'R' ? true : null,
            ], static fn (mixed $v): bool => $v !== null),
            externalTxRef: $externalRef,
            counterpartyName: $info['counterparty_name'] ?? null,
            counterpartyIban: $info['counterparty_iban'] ?? null,
            raw: ['field_61' => $entry, 'field_86' => $information],
        );
    }

    private function iban(?string $account): ?string
    {
        if ($account === null) {
            return null;
        }

        $candidate = strtoupper(str_replace(' ', '', explode('/', $account)[0]));

        return preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{10,30}$/', $candidate) === 1 ? $candidate : null;
    }

    /**
     * YYMMDD: years 70 to 99 are 19xx, the others 20xx.
     */
    private function date(string $yymmdd): string
    {
        $year = (int) substr($yymmdd, 0, 2);
        $year += $year >= 70 ? 1900 : 2000;
        $month = (int) substr($yymmdd, 2, 2);
        $day = (int) substr($yymmdd, 4, 2);

        if (! checkdate($month, $day, $year)) {
            throw new StatementParseException('invalid_date', ['value' => $yymmdd]);
        }

        return sprintf('%04d-%02d-%02d', $year, $month, $day);
    }

    /**
     * The entry date carries month and day only: it takes the year of the value date that puts it closest to the value date (year ends).
     */
    private function entryDate(string $mmdd, string $valueDate): string
    {
        $value = new DateTimeImmutable($valueDate);
        $best = null;

        foreach ([-1, 0, 1] as $shift) {
            $year = (int) $value->format('Y') + $shift;
            $month = (int) substr($mmdd, 0, 2);
            $day = (int) substr($mmdd, 2, 2);

            if (! checkdate($month, $day, $year)) {
                continue;
            }

            $candidate = new DateTimeImmutable(sprintf('%04d-%02d-%02d', $year, $month, $day));
            $distance = abs((int) $candidate->diff($value)->format('%a'));

            if ($best === null || $distance < $best[0]) {
                $best = [$distance, $candidate];
            }
        }

        if ($best === null) {
            throw new StatementParseException('invalid_date', ['value' => $mmdd]);
        }

        return $best[1]->format('Y-m-d');
    }
}
