<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\CollectionRemittances\Domain\Data\ParsedReturn;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * SIX LSV+ and PostFinance BDD (Business Direct Debit) collection file, fixed records of 160 characters (1-based positions):
 *
 * - `H` header: 2-4 scheme (`LSV` / `BDD`), 5-14 participant identification (LSV-ID or BDD ID), 15-22 creation date YYYYMMDD, 23-28 batch number,
 *   29-31 currency (CHF / EUR), 32-52 creditor IBAN, 53-82 creditor name, 83-90 collection date YYYYMMDD.
 * - `T` transaction: 2-7 sequence, 8-34 QR / ESR reference (27 digits, modulo 10 recursive check digit), 35-68 debtor IBAN, 69-98 debtor name,
 *   99-110 amount in cents, 111-118 due date YYYYMMDD, 119-153 end-to-end identification.
 * - `Z` total: 2-7 number of transactions, 8-25 total in cents.
 *
 * Return file: `R` records with the same layout of `T` and, in 154-155, the rejection code (mapped to ISO 20022), in 111-118 the return date.
 */
final class LsvBddFile
{
    private const int LENGTH = 160;

    /**
     * @param  list<RemittanceLine>  $lines
     */
    public function generate(RemittanceContext $context, array $lines): string
    {
        if ($lines === []) {
            throw CollectionException::because('empty_batch');
        }

        if (! in_array(strtoupper($context->currency), ['CHF', 'EUR'], true)) {
            throw CollectionException::because('unsupported_currency', ['currency' => $context->currency]);
        }

        $scheme = $context->batchType === BatchType::CH_POSTFINANCE_BDD ? 'BDD' : 'LSV';
        $header = $this->blank();
        $this->put($header, 1, 1, 'H');
        $this->put($header, 2, 3, $scheme);
        $this->put($header, 5, 10, strtoupper((string) $context->creditorIdentifier));
        $this->put($header, 15, 8, CarbonImmutable::parse($context->remittanceDate)->format('Ymd'));
        $this->put($header, 23, 6, str_pad((string) $context->batchNumber, 6, '0', STR_PAD_LEFT));
        $this->put($header, 29, 3, strtoupper($context->currency));
        $this->put($header, 32, 21, BankingIdentifiers::normalizeIban($context->creditorIban));
        $this->put($header, 53, 30, $this->ascii($context->creditorName));
        $this->put($header, 83, 8, CarbonImmutable::parse($context->executionDate)->format('Ymd'));
        $records = [$header];

        $sequence = 0;
        $total = '0';

        foreach ($lines as $line) {
            $sequence++;

            if ($line->qrrReference === null || ! QrrReference::isValid($line->qrrReference)) {
                throw CollectionException::because('invalid_qrr_reference', ['invoice' => $line->invoiceReference]);
            }

            if (! BankingIdentifiers::isValidIban($line->debtorIban) || BankingIdentifiers::swissClearingFromIban($line->debtorIban) === null) {
                throw CollectionException::because('invalid_debtor_iban', ['invoice' => $line->invoiceReference]);
            }

            $cents = bcmul($line->amount, '100', 0);
            $total = bcadd($total, $cents, 0);

            $record = $this->blank();
            $this->put($record, 1, 1, 'T');
            $this->put($record, 2, 6, str_pad((string) $sequence, 6, '0', STR_PAD_LEFT));
            $this->put($record, 8, 27, $line->qrrReference);
            $this->put($record, 35, 34, BankingIdentifiers::normalizeIban($line->debtorIban));
            $this->put($record, 69, 30, $this->ascii($line->debtorName));
            $this->put($record, 99, 12, str_pad($cents, 12, '0', STR_PAD_LEFT));
            $this->put($record, 111, 8, CarbonImmutable::parse($line->dueDate)->format('Ymd'));
            $this->put($record, 119, 35, $line->endToEndId);
            $records[] = $record;
        }

        $footer = $this->blank();
        $this->put($footer, 1, 1, 'Z');
        $this->put($footer, 2, 6, str_pad((string) $sequence, 6, '0', STR_PAD_LEFT));
        $this->put($footer, 8, 18, str_pad($total, 18, '0', STR_PAD_LEFT));
        $records[] = $footer;

        return implode("\r\n", $records)."\r\n";
    }

    /**
     * @return list<string> error codes (empty when valid)
     */
    public function validate(string $content): array
    {
        $rows = $this->rows($content);
        $errors = [];

        if ($rows === [] || ! str_starts_with($rows[0], 'H')) {
            return ['missing_header'];
        }

        foreach ($rows as $row) {
            if (strlen($row) !== self::LENGTH) {
                $errors[] = 'record_length';
                break;
            }
        }

        $transactions = array_values(array_filter($rows, static fn (string $row): bool => $row[0] === 'T'));
        $footer = end($rows);

        if ($footer === false || $footer[0] !== 'Z') {
            return [...$errors, 'missing_footer'];
        }

        if ((int) substr($footer, 1, 6) !== count($transactions)) {
            $errors[] = 'count_mismatch';
        }

        if ((int) substr($footer, 7, 18) !== array_sum(array_map(static fn (string $row): int => (int) substr($row, 98, 12), $transactions))) {
            $errors[] = 'total_mismatch';
        }

        foreach ($transactions as $transaction) {
            if (! QrrReference::isValid(substr($transaction, 7, 27))) {
                $errors[] = 'invalid_qrr_reference';
                break;
            }
        }

        return $errors;
    }

    /**
     * @return list<ParsedReturn>
     */
    public function parseReturns(string $content): array
    {
        $returns = [];

        foreach ($this->rows($content) as $row) {
            if ($row[0] !== 'R' || strlen($row) < 155) {
                continue;
            }

            $date = substr($row, 110, 8);
            $returns[] = new ParsedReturn(
                endToEndId: trim(substr($row, 118, 35)),
                reasonCode: ReasonCodeCatalog::toIso(trim(substr($row, 153, 2)), 'LSV'),
                reasonSource: 'LSV',
                returnType: ReturnType::CH_LSV_REJECTION,
                rTransaction: null,
                amount: bcdiv((string) (int) substr($row, 98, 12), '100', 2),
                returnDate: ctype_digit($date) ? CarbonImmutable::createFromFormat('Ymd', $date)->toDateString() : null,
            );
        }

        return $returns;
    }

    /**
     * @return list<string>
     */
    private function rows(string $content): array
    {
        return array_values(array_filter(preg_split('/\r\n|\n|\r/', $content) ?: [], static fn (string $row): bool => $row !== ''));
    }

    private function blank(): string
    {
        return str_repeat(' ', self::LENGTH);
    }

    private function put(string &$record, int $position, int $length, string $value): void
    {
        $record = substr_replace($record, str_pad(substr($value, 0, $length), $length), $position - 1, $length);
    }

    private function ascii(string $value): string
    {
        $converted = iconv('UTF-8', 'ASCII//TRANSLIT//IGNORE', $value);

        return strtoupper(preg_replace('/[^A-Za-z0-9 .,\'\/&()+-]/', '', $converted === false ? $value : $converted) ?? '');
    }
}
