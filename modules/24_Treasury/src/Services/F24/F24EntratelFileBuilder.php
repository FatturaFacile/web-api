<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use InvalidArgumentException;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Models\F24DelegationLine;

/**
 * Fixed-length telematic flow of the F24 for the Desktop Telematico / Entratel channel. Every record is exactly 1900
 * bytes: 1898 positional characters followed by CR LF. Fields are right-padded with spaces (alphanumeric, upper-case
 * ASCII) or left-padded with zeros (numeric, amounts in euro cents); positions are 1-based.
 *
 * Record `A` (supplier header):
 *   1 type | 2-11 supplier code (10) | 12-27 supplier fiscal code (16) | 28-35 date `YYYYMMDD` | 36-41 time `HHMMSS`
 *   | 42-45 layout version (4)
 * Record `M` (one per F24 form: taxpayer and payment):
 *   1 type | 2-17 fiscal code (16) | 18-77 surname or company (60) | 78-107 first name (30) | 108-115 birth date
 *   `DDMMYYYY` | 116-155 birth place (40) | 156-157 province | 158 gender | 159-166 payment date `YYYYMMDD`
 *   | 167-193 IBAN (27) | 194 CIN | 195-199 ABI | 200-204 CAB | 205-216 account number (12) | 217-231 total debit
 *   | 232-246 total credit | 247-261 total payable | 262-265 number of `V` records | 266 zero balance flag (`S` or `N`)
 *   | 267 compliance visto flag (`S` or `N`)
 * Record `V` (one per payment line):
 *   1 type | 2-5 progressive | 6 section (`E` erario, `P` INPS, `R` regioni, `L` IMU and local taxes, `N` INAIL)
 *   | 7-14 tributo or causale (8) | 15-24 institution code (10) | 25-41 reference number (17) | 42-45 installment
 *   | 46-51 period from `MMYYYY` | 52-57 period to `MMYYYY` | 58-61 year | 62-76 debit | 77-91 credit
 *   | 92 kind (`T` tax, `C` compensation, `I` ravvedimento interest, `P` ravvedimento penalty)
 *   | 93 ravv flag | 94 changed properties flag | 95 advance flag | 96 balance flag | 97-99 number of properties
 *   | 100-111 deduction in cents (12)
 * Record `Z` (trailer):
 *   1 type | 2-7 number of `M` records | 8-13 number of `V` records | 14-28 total debit | 29-43 total credit
 *   | 44-58 total payable | 59-64 number of records including `A` and `Z`
 */
final class F24EntratelFileBuilder
{
    public const int RECORD_LENGTH = 1900;

    public const int DATA_LENGTH = 1898;

    public const string LAYOUT_VERSION = '0100';

    private const array SECTION_CODES = [
        F24DelegationLine::SECTION_ERARIO => 'E',
        F24DelegationLine::SECTION_INPS => 'P',
        F24DelegationLine::SECTION_REGIONI => 'R',
        F24DelegationLine::SECTION_IMU => 'L',
        F24DelegationLine::SECTION_INAIL => 'N',
    ];

    /** Upper-case letters with diacritics folded to ASCII, independent of the iconv implementation of the host. */
    private const array ACCENTS = [
        'À' => 'A', 'Á' => 'A', 'Â' => 'A', 'Ã' => 'A', 'Ä' => 'A', 'Å' => 'A', 'Æ' => 'AE', 'Ç' => 'C', 'È' => 'E', 'É' => 'E',
        'Ê' => 'E', 'Ë' => 'E', 'Ì' => 'I', 'Í' => 'I', 'Î' => 'I', 'Ï' => 'I', 'Ñ' => 'N', 'Ò' => 'O', 'Ó' => 'O', 'Ô' => 'O',
        'Õ' => 'O', 'Ö' => 'O', 'Ø' => 'O', 'Œ' => 'OE', 'Ù' => 'U', 'Ú' => 'U', 'Û' => 'U', 'Ü' => 'U', 'Ý' => 'Y', 'ß' => 'SS',
        'Š' => 'S', 'Ž' => 'Z', 'Č' => 'C', 'Ł' => 'L',
    ];

    private const array KIND_CODES = [
        F24DelegationLine::KIND_TAX => 'T',
        F24DelegationLine::KIND_COMPENSATION => 'C',
        F24DelegationLine::KIND_RAV_INTEREST => 'I',
        F24DelegationLine::KIND_RAV_PENALTY => 'P',
    ];

    /**
     * @param  Collection<int, F24DelegationLine>  $lines
     * @param  string  $payerIban  the account debited, an Italian IBAN (empty for a zero balance form)
     * @param  string  $supplierCode  identification of the sender towards the channel (10 characters at most)
     * @param  string  $supplierFiscalCode  fiscal code of the company sending the flow
     *
     * @throws InvalidArgumentException when the payer IBAN is given but is not an Italian IBAN
     */
    public function build(F24Delegation $delegation, Collection $lines, string $payerIban, string $supplierCode, string $supplierFiscalCode, CarbonImmutable $createdAt): string
    {
        $bank = ['cin' => '', 'abi' => '', 'cab' => '', 'account' => ''];
        $iban = strtoupper((string) preg_replace('/\s+/', '', $payerIban));

        if ($iban !== '') {
            $bank = ItalianBankCoordinates::split($iban) ?? throw new InvalidArgumentException('The payer IBAN is not an Italian IBAN.');
        }

        $sorted = $lines->sortBy(fn (F24DelegationLine $line): string => sprintf('%d-%05d', (int) array_search($line->section, F24DelegationLine::SECTIONS, true), $line->position))->values();
        $debit = '0.00';
        $credit = '0.00';

        foreach ($sorted as $line) {
            $debit = bcadd($debit, (string) $line->debit_amount, 2);
            $credit = bcadd($credit, (string) $line->credit_amount, 2);
        }

        $payable = bcsub($debit, $credit, 2);

        $records = [
            $this->record('A', [
                [$supplierCode, 10, false],
                [$supplierFiscalCode, 16, false],
                [$createdAt->format('Ymd'), 8, true],
                [$createdAt->format('His'), 6, true],
                [self::LAYOUT_VERSION, 4, true],
            ]),
            $this->record('M', [
                [(string) $delegation->taxpayer_fiscal_code, 16, false],
                [(string) $delegation->taxpayer_name, 60, false],
                [(string) $delegation->taxpayer_first_name, 30, false],
                [$delegation->taxpayer_birth_date?->format('dmY') ?? '', 8, true],
                [(string) $delegation->taxpayer_birth_place, 40, false],
                [(string) $delegation->taxpayer_birth_province, 2, false],
                [(string) $delegation->taxpayer_gender, 1, false],
                [$delegation->payment_date->format('Ymd'), 8, true],
                [$iban, 27, false],
                [$bank['cin'], 1, false],
                [$bank['abi'], 5, false],
                [$bank['cab'], 5, false],
                [$bank['account'], 12, false],
                [$this->cents($debit), 15, true],
                [$this->cents($credit), 15, true],
                [$this->cents($payable), 15, true],
                [(string) $sorted->count(), 4, true],
                [bccomp($payable, '0', 2) === 0 ? 'S' : 'N', 1, false],
                [$delegation->has_compliance_visto ? 'S' : 'N', 1, false],
            ]),
        ];

        foreach ($sorted as $index => $line) {
            $flags = (array) ($line->imu_flags ?? []);
            $records[] = $this->record('V', [
                [(string) ($index + 1), 4, true],
                [self::SECTION_CODES[$line->section], 1, false],
                [(string) $line->tax_code, 8, false],
                [(string) $line->institution_code, 10, false],
                [(string) $line->reference_number, 17, false],
                [(string) $line->installment, 4, false],
                [(string) $line->reference_period, 6, false],
                [(string) $line->reference_period_to, 6, false],
                [(string) $line->reference_year, 4, false],
                [$this->cents((string) $line->debit_amount), 15, true],
                [$this->cents((string) $line->credit_amount), 15, true],
                [self::KIND_CODES[$line->line_kind] ?? 'T', 1, false],
                [$this->flag($flags, 'ravvedimento'), 1, false],
                [$this->flag($flags, 'changed_properties'), 1, false],
                [$this->flag($flags, 'advance'), 1, false],
                [$this->flag($flags, 'balance'), 1, false],
                [(string) ($flags['properties_count'] ?? ''), 3, true],
                [$this->cents((string) ($flags['deduction'] ?? '0')), 12, true],
            ]);
        }

        $records[] = $this->record('Z', [
            ['1', 6, true],
            [(string) $sorted->count(), 6, true],
            [$this->cents($debit), 15, true],
            [$this->cents($credit), 15, true],
            [$this->cents($payable), 15, true],
            [(string) (count($records) + 1), 6, true],
        ]);

        return implode('', $records);
    }

    /**
     * @param  list<array{0: string, 1: int, 2: bool}>  $fields  value, length, numeric
     */
    private function record(string $type, array $fields): string
    {
        $data = $type;

        foreach ($fields as [$value, $length, $numeric]) {
            $data .= $numeric
                ? str_pad(substr(preg_replace('/\D/', '', $value) ?? '', -$length), $length, '0', STR_PAD_LEFT)
                : str_pad(substr($this->ascii($value), 0, $length), $length);
        }

        return str_pad($data, self::DATA_LENGTH)."\r\n";
    }

    /**
     * @param  array<string, mixed>  $flags
     */
    private function flag(array $flags, string $key): string
    {
        return ! empty($flags[$key]) ? 'S' : ' ';
    }

    private function cents(string $amount): string
    {
        return ltrim(bcmul(bcadd($amount, '0', 2), '100', 0), '-') ?: '0';
    }

    private function ascii(string $value): string
    {
        $folded = strtr(mb_strtoupper(trim($value)), self::ACCENTS);

        return (string) preg_replace('/[^A-Z0-9 .,\'\/\-]/', '', $folded);
    }
}
