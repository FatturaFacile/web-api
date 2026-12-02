<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\CollectionRemittances\Domain\Data\ParsedReturn;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * CBI Ri.Ba. flat file (fixed length records of 120 characters, one receipt = records 14, 20, 30, 40, 50, 51, 70) and the parser of the
 * unpaid return flow. Record layout (1-based positions; the first character is a blank filler):
 *
 * - IB (header): 2-3 `IB`, 4-8 SIA code of the sender, 9-13 ABI of the receiving bank, 14-19 creation date DDMMYY, 20-39 support name,
 *   40-45 filler, 114 currency flag `E`.
 * - 14: 2-3 `14`, 4-10 progressive, 23-28 due date DDMMYY, 29-33 causale `30000`, 34-46 amount in cents (13), 47 sign `-`, 48-52 ABI and 53-57 CAB
 *   of the creditor bank, 58-69 creditor account, 70-74 ABI and 75-79 CAB of the debtor bank, 92-96 SIA code, 97 code type `4`,
 *   98-113 customer code, 120 currency `E`.
 * - 20: 11-34 / 35-58 / 59-82 / 83-106 creditor description; 30: 11-40 debtor name, 41-56 fiscal code or VAT number;
 *   40: 11-40 address, 41-45 postal code, 46-69 city, 70-71 province; 50: 11-100 invoice reference, 101-116 creditor VAT number;
 *   51: 11-20 receipt number, 21-40 creditor name; 70: closes the receipt.
 * - EF (footer): 4-8 sender, 9-13 receiver, 14-19 date, 20-39 support name, 46-52 number of receipts, 53-67 total negative, 68-82 total positive,
 *   83-89 number of records.
 *
 * Return flow: the same records come back from the bank; in record 14 the causale (29-33) carries the unpaid reason (`xx` in 31-32)
 * and the receipt number of record 51 identifies the receipt.
 */
final class CbiRiBaFile
{
    private const int LENGTH = 120;

    /**
     * @param  list<RemittanceLine>  $lines
     */
    public function generate(RemittanceContext $context, array $lines): string
    {
        if ($lines === []) {
            throw CollectionException::because('empty_batch');
        }

        $sia = $this->digits((string) $context->siaCode, 5);
        $abi = $this->digits((string) $context->creditorAbi, 5);
        $date = CarbonImmutable::parse($context->remittanceDate)->format('dmy');
        $support = sprintf('RIBA%06d%s', $context->batchNumber, CarbonImmutable::parse($context->remittanceDate)->format('Ymd'));
        $records = [];

        $header = $this->blank();
        $this->put($header, 2, 2, 'IB');
        $this->put($header, 4, 5, $sia);
        $this->put($header, 9, 5, $abi);
        $this->put($header, 14, 6, $date);
        $this->put($header, 20, 20, $support);
        $this->put($header, 114, 1, 'E');
        $records[] = $header;

        $total = '0';
        $progressive = 0;

        foreach ($lines as $line) {
            $progressive++;
            $cents = $this->cents($line->amount);
            $total = bcadd($total, $cents, 0);
            $debtorBank = $line->debtorAbi !== null && $line->debtorCab !== null ? [$line->debtorAbi, $line->debtorCab] : null;

            if ($debtorBank === null) {
                throw CollectionException::because('missing_debtor_bank_coordinates', ['invoice' => $line->invoiceReference]);
            }

            $r14 = $this->record('14', $progressive);
            $this->put($r14, 23, 6, CarbonImmutable::parse($line->dueDate)->format('dmy'));
            $this->put($r14, 29, 5, '30000');
            $this->put($r14, 34, 13, str_pad($cents, 13, '0', STR_PAD_LEFT));
            $this->put($r14, 47, 1, '-');
            $this->put($r14, 48, 5, $abi);
            $this->put($r14, 53, 5, $this->digits((string) $context->creditorCab, 5));
            $this->put($r14, 58, 12, $this->digits((string) $context->creditorAccountNumber, 12));
            $this->put($r14, 70, 5, $this->digits($debtorBank[0], 5));
            $this->put($r14, 75, 5, $this->digits($debtorBank[1], 5));
            $this->put($r14, 92, 5, $sia);
            $this->put($r14, 97, 1, '4');
            $this->put($r14, 98, 16, str_pad(substr($line->endToEndId, -16), 16, '0', STR_PAD_LEFT));
            $this->put($r14, 120, 1, 'E');
            $records[] = $r14;

            $r20 = $this->record('20', $progressive);
            foreach ([11, 35, 59, 83] as $index => $position) {
                $this->put($r20, $position, 24, mb_substr($this->ascii($context->creditorName), $index * 24, 24));
            }
            $records[] = $r20;

            $r30 = $this->record('30', $progressive);
            $this->put($r30, 11, 30, $this->ascii($line->debtorName));
            $this->put($r30, 41, 16, strtoupper($line->debtorFiscalId));
            $records[] = $r30;

            $r40 = $this->record('40', $progressive);
            $this->put($r40, 11, 30, $this->ascii($line->debtorStreet));
            $this->put($r40, 41, 5, $this->digits($line->debtorPostalCode, 5));
            $this->put($r40, 46, 24, $this->ascii($line->debtorCity));
            $this->put($r40, 70, 2, strtoupper($line->debtorProvince));
            $records[] = $r40;

            $r50 = $this->record('50', $progressive);
            $this->put($r50, 11, 90, $this->ascii('FATTURA '.$line->invoiceReference.' DEL '.CarbonImmutable::parse($line->invoiceDate)->format('d/m/Y')));
            $this->put($r50, 101, 16, strtoupper($context->creditorFiscalId));
            $records[] = $r50;

            $r51 = $this->record('51', $progressive);
            $this->put($r51, 11, 10, str_pad(substr($line->endToEndId, -10), 10, '0', STR_PAD_LEFT));
            $this->put($r51, 21, 20, $this->ascii($context->creditorName));
            $records[] = $r51;

            $records[] = $this->record('70', $progressive);
        }

        $footer = $this->blank();
        $this->put($footer, 2, 2, 'EF');
        $this->put($footer, 4, 5, $sia);
        $this->put($footer, 9, 5, $abi);
        $this->put($footer, 14, 6, $date);
        $this->put($footer, 20, 20, $support);
        $this->put($footer, 46, 7, str_pad((string) $progressive, 7, '0', STR_PAD_LEFT));
        $this->put($footer, 53, 15, str_pad('0', 15, '0', STR_PAD_LEFT));
        $this->put($footer, 68, 15, str_pad($total, 15, '0', STR_PAD_LEFT));
        $this->put($footer, 83, 7, str_pad((string) (count($records) + 1), 7, '0', STR_PAD_LEFT));
        $this->put($footer, 114, 1, 'E');
        $records[] = $footer;

        return implode("\r\n", $records)."\r\n";
    }

    /**
     * Whether the file is well formed: every record has 120 characters, the footer counts match.
     *
     * @return list<string> error codes (empty when valid)
     */
    public function validate(string $content): array
    {
        $rows = $this->rows($content);
        $errors = [];

        foreach ($rows as $row) {
            if (strlen($row) !== self::LENGTH) {
                $errors[] = 'record_length';
                break;
            }
        }

        if ($rows === [] || substr($rows[0], 1, 2) !== 'IB') {
            $errors[] = 'missing_header';
        }

        $footer = $rows === [] ? '' : end($rows);

        if (substr($footer, 1, 2) !== 'EF') {
            $errors[] = 'missing_footer';

            return $errors;
        }

        $receipts = count(array_filter($rows, static fn (string $row): bool => substr($row, 1, 2) === '14'));
        $total = array_sum(array_map(static fn (string $row): int => (int) substr($row, 33, 13), array_filter($rows, static fn (string $row): bool => substr($row, 1, 2) === '14')));

        if ((int) substr($footer, 45, 7) !== $receipts) {
            $errors[] = 'receipt_count_mismatch';
        }

        if ((int) substr($footer, 67, 15) !== $total) {
            $errors[] = 'total_mismatch';
        }

        if ((int) substr($footer, 82, 7) !== count($rows)) {
            $errors[] = 'record_count_mismatch';
        }

        return $errors;
    }

    /**
     * Unpaid receipts of a CBI return flow.
     *
     * @return list<ParsedReturn>
     */
    public function parseReturns(string $content): array
    {
        $returns = [];
        $current = null;

        foreach ($this->rows($content) as $row) {
            $type = substr($row, 1, 2);

            if ($type === '14') {
                $current = [
                    'causale' => trim(substr($row, 28, 5)),
                    'amount' => bcdiv((string) (int) substr($row, 33, 13), '100', 2),
                    'due' => $this->date(substr($row, 22, 6)),
                ];
            } elseif ($type === '51' && $current !== null) {
                $reason = substr($current['causale'], 2, 2);
                $returns[] = new ParsedReturn(
                    endToEndId: trim(substr($row, 10, 10)),
                    reasonCode: ReasonCodeCatalog::toIso($reason === '00' ? '' : $reason, 'CBI'),
                    reasonSource: 'CBI',
                    returnType: ReturnType::UNPAID_RIBA,
                    rTransaction: null,
                    amount: $current['amount'],
                    returnDate: $current['due'],
                );
                $current = null;
            }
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

    private function date(string $ddmmyy): ?string
    {
        if (! ctype_digit($ddmmyy) || strlen($ddmmyy) !== 6) {
            return null;
        }

        return CarbonImmutable::createFromFormat('dmy', $ddmmyy)->toDateString();
    }

    private function blank(): string
    {
        return str_repeat(' ', self::LENGTH);
    }

    private function record(string $type, int $progressive): string
    {
        $record = $this->blank();
        $this->put($record, 2, 2, $type);
        $this->put($record, 4, 7, str_pad((string) $progressive, 7, '0', STR_PAD_LEFT));

        return $record;
    }

    /** Writes a value at a 1-based position, left aligned and space padded, never beyond the field length. */
    private function put(string &$record, int $position, int $length, string $value): void
    {
        $value = str_pad(substr($value, 0, $length), $length);
        $record = substr_replace($record, $value, $position - 1, $length);
    }

    private function digits(string $value, int $length): string
    {
        return str_pad(substr(preg_replace('/\D/', '', $value) ?? '', 0, $length), $length, '0', STR_PAD_LEFT);
    }

    private function cents(string $amount): string
    {
        $cents = ltrim(bcmul($amount, '100', 0), '0');

        return $cents === '' ? '0' : $cents;
    }

    private function ascii(string $value): string
    {
        $converted = iconv('UTF-8', 'ASCII//TRANSLIT//IGNORE', $value);

        return strtoupper(preg_replace('/[^A-Za-z0-9 .,\'\/&()+-]/', '', $converted === false ? $value : $converted) ?? '');
    }
}
