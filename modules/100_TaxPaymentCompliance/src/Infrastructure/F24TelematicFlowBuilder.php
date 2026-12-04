<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Infrastructure;

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;

/**
 * Fixed-width telematic flows of a Modello F24 (CRLF terminated records, zero padded numerics in cents, upper-case ASCII text padded on the right).
 *
 * CBI home banking flow (120 characters): `IB` header (sender, receiver, creation date, flow id), `10` payment instruction (progressive, payment date, total
 * debit, total credit, net), `20` taxpayer (fiscal code, VAT number, name), `30` one row per F24 line (section, tax code, entity, installment, reference, year,
 * debit, credit), `EF` trailer (records, total net).
 *
 * Agenzia delle Entrate F24 / Entratel flow (300 characters): record `A` supplier header, record `M` one per delegation (taxpayer, payment date, totals),
 * record `V` one per line, record `Z` trailer (number of delegations, lines, totals). The layouts are the ones agreed with the gateway of the tenant; the
 * flow is produced deterministically from the validated delegation.
 */
final class F24TelematicFlowBuilder
{
    public const int CBI_LENGTH = 120;

    public const int ENTRATEL_LENGTH = 300;

    private const array SECTION_CODES = ['erario' => 'E', 'inps' => 'P', 'regioni' => 'R', 'imu_local' => 'L', 'inail' => 'I'];

    /**
     * @param  array{reference: string, taxpayer_fiscal_code: string, vat_number: string|null, taxpayer_name: string|null, payment_due_date: string, total_debit: int, total_credit: int, lines: list<array<string, mixed>>}  $f24
     */
    public function cbi(array $f24, CarbonImmutable $createdAt): string
    {
        $records = [];
        $records[] = $this->record(self::CBI_LENGTH, 'IB', [[$this->short($f24['reference']), 8, false], [$createdAt->format('Ymd'), 8, true], ['F24', 3, false]]);
        $records[] = $this->record(self::CBI_LENGTH, '10', [
            ['1', 7, true],
            [CarbonImmutable::parse($f24['payment_due_date'])->format('dmY'), 8, true],
            [(string) $f24['total_debit'], 15, true],
            [(string) $f24['total_credit'], 15, true],
            [(string) ($f24['total_debit'] - $f24['total_credit']), 15, true],
        ]);
        $records[] = $this->record(self::CBI_LENGTH, '20', [[$f24['taxpayer_fiscal_code'], 16, false], [(string) $f24['vat_number'], 11, false], [(string) $f24['taxpayer_name'], 60, false]]);

        foreach ($f24['lines'] as $index => $line) {
            $records[] = $this->record(self::CBI_LENGTH, '30', [
                [(string) ($index + 1), 4, true],
                [self::SECTION_CODES[(string) $line['section']] ?? 'E', 1, false],
                [(string) $line['tax_code'], 6, false],
                [(string) ($line['entity_code'] ?? ''), 8, false],
                [(string) ($line['installment'] ?? ''), 4, false],
                [(string) ($line['reference_number'] ?? ''), 10, false],
                [(string) ($line['year'] ?? ''), 4, true],
                [(string) $line['debit_cents'], 13, true],
                [(string) $line['credit_cents'], 13, true],
            ]);
        }

        $records[] = $this->record(self::CBI_LENGTH, 'EF', [[(string) (count($records) + 1), 6, true], [(string) ($f24['total_debit'] - $f24['total_credit']), 15, true]]);

        return implode("\r\n", $records)."\r\n";
    }

    /**
     * @param  array{reference: string, taxpayer_fiscal_code: string, vat_number: string|null, taxpayer_name: string|null, payment_due_date: string, total_debit: int, total_credit: int, lines: list<array<string, mixed>>}  $f24
     */
    public function entratel(array $f24, CarbonImmutable $createdAt, string $supplierFiscalCode): string
    {
        $records = [];
        $records[] = $this->record(self::ENTRATEL_LENGTH, 'A', [[$supplierFiscalCode, 16, false], [$createdAt->format('YmdHis'), 14, true], ['F24', 3, false], [$this->short($f24['reference']), 8, false]]);
        $records[] = $this->record(self::ENTRATEL_LENGTH, 'M', [
            [$f24['taxpayer_fiscal_code'], 16, false],
            [(string) $f24['vat_number'], 11, false],
            [(string) $f24['taxpayer_name'], 60, false],
            [CarbonImmutable::parse($f24['payment_due_date'])->format('dmY'), 8, true],
            [(string) $f24['total_debit'], 15, true],
            [(string) $f24['total_credit'], 15, true],
            [(string) ($f24['total_debit'] - $f24['total_credit']), 15, true],
        ]);

        foreach ($f24['lines'] as $index => $line) {
            $records[] = $this->record(self::ENTRATEL_LENGTH, 'V', [
                [(string) ($index + 1), 4, true],
                [self::SECTION_CODES[(string) $line['section']] ?? 'E', 1, false],
                [(string) $line['tax_code'], 8, false],
                [(string) ($line['entity_code'] ?? ''), 10, false],
                [(string) ($line['reference_number'] ?? ''), 17, false],
                [(string) ($line['installment'] ?? ''), 4, false],
                [(string) ($line['year'] ?? ''), 4, true],
                [(string) $line['debit_cents'], 15, true],
                [(string) $line['credit_cents'], 15, true],
            ]);
        }

        $records[] = $this->record(self::ENTRATEL_LENGTH, 'Z', [['1', 6, true], [(string) count($f24['lines']), 6, true], [(string) $f24['total_debit'], 15, true], [(string) $f24['total_credit'], 15, true]]);

        return implode("\r\n", $records)."\r\n";
    }

    /**
     * @param  list<array{0: string, 1: int, 2: bool}>  $fields  value, length, numeric
     */
    private function record(int $length, string $type, array $fields): string
    {
        $line = $type;

        foreach ($fields as [$value, $width, $numeric]) {
            $line .= $numeric
                ? str_pad(substr(preg_replace('/\D/', '', $value) ?? '', -$width), $width, '0', STR_PAD_LEFT)
                : str_pad(substr($this->ascii($value), 0, $width), $width);
        }

        return str_pad($line, $length);
    }

    private function short(string $reference): string
    {
        return substr(strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', $reference)), -8);
    }

    private function ascii(string $value): string
    {
        $folded = iconv('UTF-8', 'ASCII//TRANSLIT//IGNORE', mb_strtoupper(trim($value))) ?: '';

        return (string) preg_replace('/[^A-Z0-9 .,\'\/\-]/', '', strtoupper($folded));
    }
}
