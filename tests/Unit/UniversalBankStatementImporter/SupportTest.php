<?php

declare(strict_types=1);

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\Enums\BalanceStatus;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\InvalidRegexException;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Support\BalanceVerifier;
use Modules\UniversalBankStatementImporter\Domain\Support\DateParser;
use Modules\UniversalBankStatementImporter\Domain\Support\NumberParser;
use Modules\UniversalBankStatementImporter\Domain\Support\ReferenceExtractor;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;
use Modules\UniversalBankStatementImporter\Domain\Support\StatementDeduplicationHash;

function bsiLine(string $amount, string $date = '2026-01-05', string $description = 'Coffee', ?string $ref = null, int $number = 1): ParsedLine
{
    return new ParsedLine(lineNumber: $number, bookingDate: $date, valueDate: $date, amount: $amount, currency: 'EUR', description: $description, externalTxRef: $ref);
}

test('amounts are read in the Swiss, European, US and SWIFT notations', function (string $raw, ?string $decimal, ?string $thousands, string $expected): void {
    expect(NumberParser::parse($raw, $decimal, $thousands))->toBe($expected);
})->with([
    'swiss with apostrophe' => ["1'234.56", '.', "'", '1234.56'],
    'swiss typographic apostrophe' => ['1’234.56', '.', "'", '1234.56'],
    'european' => ['1.234,56', ',', '.', '1234.56'],
    'us' => ['1,234.56', '.', ',', '1234.56'],
    'swift comma' => ['1234,56', ',', null, '1234.56'],
    'detected european' => ['1.234,56', null, null, '1234.56'],
    'detected us' => ['1,234.56', null, null, '1234.56'],
    'detected decimal comma' => ['1,5', null, null, '1.5'],
    'detected grouping comma' => ['1,234', null, null, '1234'],
    'detected grouping dots' => ['12.345.678', null, null, '12345678'],
    'currency code around' => ["CHF 1'234.50", '.', "'", '1234.50'],
    'parentheses negative' => ['(123.45)', '.', null, '-123.45'],
    'trailing minus' => ['123.45-', '.', null, '-123.45'],
    'unicode minus' => ['−12.30', '.', null, '-12.30'],
    'leading plus' => ['+7.10', '.', null, '7.10'],
    'leading zero kept' => ['0.50', '.', null, '0.50'],
    'non breaking space' => ["1\u{00A0}234,50", ',', null, '1234.50'],
]);

test('an empty amount cell is null and a text is refused', function (): void {
    expect(NumberParser::parse('  '))->toBeNull()
        ->and(NumberParser::parse(null))->toBeNull()
        ->and(NumberParser::parse(12.5))->toBe('12.5')
        ->and(NumberParser::parse(7))->toBe('7');

    expect(fn () => NumberParser::parse('abc'))->toThrow(StatementParseException::class);
    expect(fn () => NumberParser::parse('1.2.3', '.', null))->toThrow(StatementParseException::class);
});

test('dates are read with the profile format and an impossible date is refused instead of rolling over', function (): void {
    expect(DateParser::parse('31.12.2026', 'dd.MM.yyyy'))->toBe('2026-12-31')
        ->and(DateParser::parse('12/31/2026', 'MM/dd/yyyy'))->toBe('2026-12-31')
        ->and(DateParser::parse('31/12/2026', 'dd/MM/yyyy'))->toBe('2026-12-31')
        ->and(DateParser::parse('2026-03-05 14:20:11', 'yyyy-MM-dd HH:mm:ss'))->toBe('2026-03-05')
        ->and(DateParser::parse('20260305', 'yyyyMMdd'))->toBe('2026-03-05')
        ->and(DateParser::parse('05-Mar-2026', 'dd-MMM-yyyy'))->toBe('2026-03-05')
        ->and(DateParser::parse('2026-03-05T14:20:11+01:00', 'iso'))->toBe('2026-03-05')
        ->and(DateParser::parse('5.3.2026'))->toBe('2026-03-05')
        ->and(DateParser::parse('46023', 'excel_serial'))->toBe('2026-01-01')
        ->and(DateParser::parse('46023'))->toBe('2026-01-01')
        ->and(DateParser::parse(new DateTimeImmutable('2026-02-03 10:00:00')))->toBe('2026-02-03');

    expect(fn () => DateParser::parse('31.02.2026', 'dd.MM.yyyy'))->toThrow(StatementParseException::class);
    expect(fn () => DateParser::parse('', 'auto'))->toThrow(StatementParseException::class);
    expect(fn () => DateParser::parse('05.03.2026', 'MM/dd/yyyy'))->toThrow(StatementParseException::class);
});

test('the java style date tokens translate to PHP formats', function (): void {
    expect(DateParser::toPhpFormat('dd.MM.yyyy'))->toBe('d.m.Y')
        ->and(DateParser::toPhpFormat('yyyy-MM-dd HH:mm:ss'))->toBe('Y-m-d H:i:s')
        ->and(DateParser::toPhpFormat('yyyy-MM-dd\'T\'HH:mm:ss'))->toBe('Y-m-d\\TH:i:s')
        ->and(DateParser::toPhpFormat('dd-MMM-yy'))->toBe('d-M-y');
});

test('the anti-duplication hash is deterministic and sensitive to every component', function (): void {
    $base = StatementDeduplicationHash::compute('acc-1', '2026-01-05', '12.5', 'eur', 'REF1');

    expect($base)->toHaveLength(64)
        ->and($base)->toBe(StatementDeduplicationHash::compute('acc-1', '2026-01-05', '12.5000', 'EUR', 'REF1'))
        ->and($base)->not->toBe(StatementDeduplicationHash::compute('acc-2', '2026-01-05', '12.5', 'EUR', 'REF1'))
        ->and($base)->not->toBe(StatementDeduplicationHash::compute('acc-1', '2026-01-06', '12.5', 'EUR', 'REF1'))
        ->and($base)->not->toBe(StatementDeduplicationHash::compute('acc-1', '2026-01-05', '12.51', 'EUR', 'REF1'))
        ->and($base)->not->toBe(StatementDeduplicationHash::compute('acc-1', '2026-01-05', '12.5', 'CHF', 'REF1'))
        ->and($base)->not->toBe(StatementDeduplicationHash::compute('acc-1', '2026-01-05', '12.5', 'EUR', 'REF2'));
});

test('references that say nothing are not references', function (): void {
    expect(StatementDeduplicationHash::normalizeReference(' nonref '))->toBeNull()
        ->and(StatementDeduplicationHash::normalizeReference('NOTPROVIDED'))->toBeNull()
        ->and(StatementDeduplicationHash::normalizeReference(null))->toBeNull()
        ->and(StatementDeduplicationHash::normalizeReference('ab 12 cd'))->toBe('AB12CD');
});

test('identical movements of one file get different hashes and the same file hashes the same way twice', function (): void {
    $lines = [bsiLine('-3.00', '2026-01-05', 'Coffee shop', null, 1), bsiLine('-3.00', '2026-01-05', 'Coffee shop', null, 2), bsiLine('-9.00', '2026-01-06', 'Lunch', 'TX9', 3)];
    $hashes = StatementDeduplicationHash::forLines('acc-1', $lines);

    expect($hashes)->toHaveCount(3)
        ->and($hashes[0])->not->toBe($hashes[1])
        ->and($hashes)->toBe(StatementDeduplicationHash::forLines('acc-1', $lines));
});

test('an overlapping file hashes the shared movements identically', function (): void {
    $first = StatementDeduplicationHash::forLines('acc-1', [bsiLine('-3.00', '2026-01-05', 'Coffee', null, 1), bsiLine('-9.00', '2026-01-06', 'Lunch', null, 2)]);
    $overlap = StatementDeduplicationHash::forLines('acc-1', [bsiLine('-9.00', '2026-01-06', 'Lunch', null, 1), bsiLine('-5.00', '2026-01-07', 'Taxi', null, 2)]);

    expect($overlap[0])->toBe($first[1])->and($overlap[1])->not->toBeIn($first);
});

test('opening balance plus movements equals the closing balance', function (): void {
    $lines = [bsiLine('-250.00'), bsiLine('1500.50')];
    $ok = BalanceVerifier::verify('1000.00', '2250.50', $lines);
    $bad = BalanceVerifier::verify('1000.00', '2250.00', $lines);

    expect($ok['status'])->toBe(BalanceStatus::VERIFIED)->and($ok['verified'])->toBeTrue()->and($ok['calculated_closing_balance'])->toBe('2250.5000')->and($ok['discrepancy'])->toBe('0.0000')
        ->and($bad['status'])->toBe(BalanceStatus::MISMATCH)->and($bad['verified'])->toBeFalse()->and($bad['discrepancy'])->toBe('-0.5000');
});

test('the balance tolerance is explicit and a file without balances is not verifiable', function (): void {
    $lines = [bsiLine('10.00')];

    expect(BalanceVerifier::verify('0', '10.04', $lines, '0.05')['status'])->toBe(BalanceStatus::VERIFIED)
        ->and(BalanceVerifier::verify('0', '10.06', $lines, '0.05')['status'])->toBe(BalanceStatus::MISMATCH)
        ->and(BalanceVerifier::verify(null, '10.00', $lines)['status'])->toBe(BalanceStatus::NOT_VERIFIABLE)
        ->and(BalanceVerifier::verify('0', null, $lines)['verified'])->toBeNull();
});

test('the Swiss QR reference and the ISO 11649 creditor reference are found only with a valid check digit', function (): void {
    $found = ReferenceExtractor::find('Zahlung 21 00000 00003 13947 14300 09017 danke RF18 5390 0754 7034 ende');

    expect($found['qr_reference'])->toBe('210000000003139471430009017')
        ->and($found['scor_reference'])->toBe('RF18539007547034')
        ->and(ReferenceExtractor::find('order 210000000003139471430009018')['qr_reference'])->toBeNull()
        ->and(ReferenceExtractor::find('RF19539007547034')['scor_reference'])->toBeNull()
        ->and(ReferenceExtractor::isValidQrReference('210000000003139471430009017'))->toBeTrue()
        ->and(ReferenceExtractor::isValidScorReference('RF18539007547034'))->toBeTrue();
});

test('patterns are validated, matched with character offsets and bounded', function (): void {
    $match = SafeRegex::match('INV[ -]?(\d+)', 'Payment für Rechnung inv-4711 grazie');

    expect($match)->not->toBeNull()
        ->and($match['text'])->toBe('inv-4711')
        ->and($match['groups'][1])->toBe('4711')
        ->and($match['start'])->toBe(21)
        ->and($match['length'])->toBe(8)
        ->and(SafeRegex::extract($match, null))->toBe('4711')
        ->and(SafeRegex::extract($match, '0'))->toBe('inv-4711')
        ->and(SafeRegex::match('^ACME$', 'other'))->toBeNull();

    $named = SafeRegex::match('(?<number>\d{4})', 'x 2026');
    expect(SafeRegex::extract($named, 'number'))->toBe('2026');
});

test('an invalid, empty or oversized pattern is refused and a catastrophic one hits the limit', function (): void {
    expect(SafeRegex::isValid('(unclosed'))->toBeFalse()
        ->and(SafeRegex::isValid(''))->toBeFalse()
        ->and(SafeRegex::isValid(str_repeat('a', SafeRegex::MAX_PATTERN_LENGTH + 1)))->toBeFalse()
        ->and(SafeRegex::isValid('a~b'))->toBeTrue();

    expect(fn () => SafeRegex::compile('[a-'))->toThrow(InvalidRegexException::class);
    expect(fn () => SafeRegex::match('^(a+)+$', str_repeat('a', 60).'!'))->toThrow(InvalidRegexException::class);
});
