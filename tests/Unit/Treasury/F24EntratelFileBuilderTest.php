<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Models\F24DelegationLine;
use Modules\Treasury\Services\F24\F24EntratelFileBuilder;
use Modules\Treasury\Services\F24\ItalianBankCoordinates;

/**
 * @return array{0: F24Delegation, 1: Collection<int, F24DelegationLine>}
 */
function entratelFixture(): array
{
    $delegation = new F24Delegation([
        'taxpayer_fiscal_code' => 'RSSMRA85T10A562S',
        'taxpayer_name' => 'Rossi & Figli',
        'taxpayer_first_name' => 'Màrio',
        'taxpayer_birth_date' => '1985-12-10',
        'taxpayer_birth_place' => 'Bergamo',
        'taxpayer_birth_province' => 'bg',
        'taxpayer_gender' => 'M',
        'payment_date' => '2026-12-16',
        'has_compliance_visto' => true,
    ]);
    $lines = collect([
        new F24DelegationLine(['section' => 'inps', 'tax_code' => 'DM10', 'institution_code' => '5100', 'reference_number' => '1234567890', 'reference_period' => '112026', 'reference_period_to' => '112026', 'debit_amount' => '300.10', 'credit_amount' => '0', 'position' => 1, 'line_kind' => 'tax']),
        new F24DelegationLine(['section' => 'erario', 'tax_code' => '1040', 'installment' => '0011', 'reference_year' => '2026', 'debit_amount' => '1000.00', 'credit_amount' => '0', 'position' => 0, 'line_kind' => 'tax']),
        new F24DelegationLine(['section' => 'erario', 'tax_code' => '6099', 'reference_year' => '2025', 'debit_amount' => '0', 'credit_amount' => '250.50', 'position' => 2, 'line_kind' => 'compensation']),
        new F24DelegationLine(['section' => 'imu', 'tax_code' => '3918', 'institution_code' => 'A562', 'reference_year' => '2026', 'debit_amount' => '50.00', 'credit_amount' => '0', 'position' => 3, 'line_kind' => 'tax', 'imu_flags' => ['balance' => true, 'properties_count' => 2, 'deduction' => '200.00']]),
    ]);

    return [$delegation, $lines];
}

test('every record is exactly 1900 bytes with CRLF and the A, M, V, Z structure', function (): void {
    [$delegation, $lines] = entratelFixture();
    $file = (new F24EntratelFileBuilder)->build($delegation, $lines, 'IT60X0542811101000000123456', 'FATTFACILE', '01234567890', CarbonImmutable::parse('2026-12-01 10:20:30'));
    $records = explode("\r\n", rtrim($file, "\r\n"));

    expect(strlen($file))->toBe(1900 * 7)
        ->and(str_ends_with($file, "\r\n"))->toBeTrue()
        ->and($records)->toHaveCount(7)
        ->and(array_map(static fn (string $record): string => $record[0], $records))->toBe(['A', 'M', 'V', 'V', 'V', 'V', 'Z']);

    foreach ($records as $record) {
        expect(strlen($record))->toBe(1898);
    }
});

test('header and form records carry their fields at the documented positions', function (): void {
    [$delegation, $lines] = entratelFixture();
    $records = explode("\r\n", rtrim((new F24EntratelFileBuilder)->build($delegation, $lines, 'IT60X0542811101000000123456', 'FATTFACILE', '01234567890', CarbonImmutable::parse('2026-12-01 10:20:30')), "\r\n"));

    [$header, $form] = $records;

    // Record A: supplier code 2-11, fiscal code 12-27, date 28-35, time 36-41, layout 42-45.
    expect(substr($header, 1, 10))->toBe('FATTFACILE')
        ->and(substr($header, 11, 16))->toBe(str_pad('01234567890', 16))
        ->and(substr($header, 27, 8))->toBe('20261201')
        ->and(substr($header, 35, 6))->toBe('102030')
        ->and(substr($header, 41, 4))->toBe('0100');

    // Record M: fiscal code 2-17, surname 18-77, first name 78-107, birth date 108-115, province 156-157, gender 158,
    // payment date 159-166, IBAN 167-193, CIN 194, ABI 195-199, CAB 200-204, account 205-216, totals 217-261.
    expect(substr($form, 1, 16))->toBe('RSSMRA85T10A562S')
        ->and(substr($form, 17, 60))->toBe(str_pad('ROSSI  FIGLI', 60))
        ->and(substr($form, 77, 30))->toBe(str_pad('MARIO', 30))
        ->and(substr($form, 107, 8))->toBe('10121985')
        ->and(substr($form, 155, 2))->toBe('BG')
        ->and(substr($form, 157, 1))->toBe('M')
        ->and(substr($form, 158, 8))->toBe('20261216')
        ->and(substr($form, 166, 27))->toBe('IT60X0542811101000000123456')
        ->and(substr($form, 193, 1))->toBe('X')
        ->and(substr($form, 194, 5))->toBe('05428')
        ->and(substr($form, 199, 5))->toBe('11101')
        ->and(substr($form, 204, 12))->toBe('000000123456')
        ->and(substr($form, 216, 15))->toBe('000000000135010')
        ->and(substr($form, 231, 15))->toBe('000000000025050')
        ->and(substr($form, 246, 15))->toBe('000000000109960')
        ->and(substr($form, 261, 4))->toBe('0004')
        ->and(substr($form, 265, 1))->toBe('N')
        ->and(substr($form, 266, 1))->toBe('S');
});

test('payment lines are ordered by section and carry section code, amounts, kind and property flags', function (): void {
    [$delegation, $lines] = entratelFixture();
    $records = explode("\r\n", rtrim((new F24EntratelFileBuilder)->build($delegation, $lines, 'IT60X0542811101000000123456', 'FATTFACILE', '01234567890', CarbonImmutable::parse('2026-12-01')), "\r\n"));

    $first = $records[2];
    $compensation = $records[3];
    $inps = $records[4];
    $imu = $records[5];

    // Record V: progressive 2-5, section 6, tributo 7-14, institution 15-24, reference 25-41, installment 42-45,
    // period from 46-51, period to 52-57, year 58-61, debit 62-76, credit 77-91, kind 92.
    expect(substr($first, 1, 4))->toBe('0001')
        ->and($first[5])->toBe('E')
        ->and(substr($first, 6, 8))->toBe(str_pad('1040', 8))
        ->and(substr($first, 41, 4))->toBe('0011')
        ->and(substr($first, 57, 4))->toBe('2026')
        ->and(substr($first, 61, 15))->toBe('000000000100000')
        ->and(substr($first, 76, 15))->toBe(str_repeat('0', 15))
        ->and($first[91])->toBe('T')
        ->and(substr($compensation, 76, 15))->toBe('000000000025050')
        ->and($compensation[91])->toBe('C')
        ->and($inps[5])->toBe('P')
        ->and(substr($inps, 6, 8))->toBe(str_pad('DM10', 8))
        ->and(substr($inps, 14, 10))->toBe(str_pad('5100', 10))
        ->and(substr($inps, 24, 17))->toBe(str_pad('1234567890', 17))
        ->and(substr($inps, 45, 6))->toBe('112026')
        ->and(substr($inps, 51, 6))->toBe('112026')
        ->and($imu[5])->toBe('L')
        ->and(substr($imu, 14, 10))->toBe(str_pad('A562', 10))
        ->and($imu[95])->toBe('S')
        ->and(substr($imu, 96, 3))->toBe('002')
        ->and(substr($imu, 99, 12))->toBe('000000020000');
});

test('the trailer closes the flow with the number of records and the totals', function (): void {
    [$delegation, $lines] = entratelFixture();
    $records = explode("\r\n", rtrim((new F24EntratelFileBuilder)->build($delegation, $lines, 'IT60X0542811101000000123456', 'FATTFACILE', '01234567890', CarbonImmutable::parse('2026-12-01')), "\r\n"));
    $trailer = end($records);

    expect($trailer[0])->toBe('Z')
        ->and(substr($trailer, 1, 6))->toBe('000001')
        ->and(substr($trailer, 7, 6))->toBe('000004')
        ->and(substr($trailer, 13, 15))->toBe('000000000135010')
        ->and(substr($trailer, 28, 15))->toBe('000000000025050')
        ->and(substr($trailer, 43, 15))->toBe('000000000109960')
        ->and(substr($trailer, 58, 6))->toBe('000007');
});

test('a payer IBAN that is not Italian is refused', function (): void {
    [$delegation, $lines] = entratelFixture();

    expect(fn () => (new F24EntratelFileBuilder)->build($delegation, $lines, 'DE89370400440532013000', 'FATTFACILE', '01234567890', CarbonImmutable::now()))
        ->toThrow(InvalidArgumentException::class);
});

test('the CIN of an Italian IBAN is computed from ABI, CAB and account number', function (): void {
    expect(ItalianBankCoordinates::cin('05428', '11101', '000000123456'))->toBe('X')
        ->and(ItalianBankCoordinates::hasValidCin('IT60X0542811101000000123456'))->toBeTrue()
        ->and(ItalianBankCoordinates::hasValidCin('IT60A0542811101000000123456'))->toBeFalse()
        ->and(ItalianBankCoordinates::split('DE89370400440532013000'))->toBeNull()
        ->and(ItalianBankCoordinates::split('it60 X054 2811 1010 0000 0123 456'))->toBe(['cin' => 'X', 'abi' => '05428', 'cab' => '11101', 'account' => '000000123456']);
});
