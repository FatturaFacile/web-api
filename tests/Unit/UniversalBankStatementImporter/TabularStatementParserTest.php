<?php

declare(strict_types=1);

use Modules\UniversalBankStatementImporter\Application\Services\GridInspector;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Parsers\FormatDetector;
use Modules\UniversalBankStatementImporter\Domain\Parsers\TabularGridReader;
use Modules\UniversalBankStatementImporter\Domain\Parsers\TabularStatementParser;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

/**
 * @param  array<string, mixed>  $config
 * @return list<ParsedStatement>
 */
function parseTabular(string $content, array $config, string $currency = 'EUR'): array
{
    return (new TabularStatementParser(new TabularGridReader))->parse($content, new ParserContext(ParserConfig::fromArray($config), $currency, null));
}

test('a Swiss semicolon CSV in ISO-8859-1 is read with its date and number formats and a bad row is reported, not fatal', function (): void {
    $csv = mb_convert_encoding("Datum;Beschreibung;Betrag;Währung\n05.01.2026;Kaffee;-4.50;CHF\n06.01.2026;Zahlung Rechnung 2026-1;1'250.00;CHF\n07.01.2026;Fehler;abc;CHF\n", 'ISO-8859-1', 'UTF-8');

    [$statement] = parseTabular($csv, [
        'date_format' => 'dd.MM.yyyy', 'decimal_separator' => '.', 'thousands_separator' => "'",
        'column_mappings' => ['booking_date' => 'Datum', 'description' => 'Beschreibung', 'amount' => 'Betrag', 'currency' => 'Währung'],
    ], 'CHF');

    expect($statement->format)->toBe(FileFormat::CSV)
        ->and($statement->currency)->toBe('CHF')
        ->and($statement->periodFrom)->toBe('2026-01-05')
        ->and($statement->periodTo)->toBe('2026-01-06')
        ->and($statement->lines)->toHaveCount(3)
        ->and($statement->lines[0]->amount)->toBe('-4.5000')
        ->and($statement->lines[0]->lineNumber)->toBe(2)
        ->and($statement->lines[1]->amount)->toBe('1250.0000')
        ->and($statement->lines[1]->description)->toBe('Zahlung Rechnung 2026-1')
        ->and($statement->lines[2]->errors)->toBe(['invalid_number:abc'])
        ->and($statement->lines[2]->raw['Betrag'])->toBe('abc');
});

test('debit and credit columns, an amount with a sign column and the inverted card sign all give signed amounts', function (): void {
    [$debitCredit] = parseTabular("Date,Text,Debit,Credit\n2026-01-05,A,10.00,\n2026-01-06,B,,25.50\n", [
        'amount_mode' => 'separate_debit_credit', 'column_mappings' => ['booking_date' => 'Date', 'description' => 'Text', 'debit_amount' => 'Debit', 'credit_amount' => 'Credit'],
    ]);
    [$sign] = parseTabular("Date,Amount,DC\n2026-01-05,10.00,D\n2026-01-06,5.00,CR\n", [
        'amount_mode' => 'sign_column', 'column_mappings' => ['booking_date' => 'Date', 'amount' => 'Amount', 'sign' => 'DC'],
    ]);
    [$card] = parseTabular("Date,Amount\n2026-01-05,12.30\n2026-01-06,-2.00\n", [
        'invert_sign' => true, 'column_mappings' => ['booking_date' => 'Date', 'amount' => 'Amount'],
    ]);

    expect([$debitCredit->lines[0]->amount, $debitCredit->lines[1]->amount])->toBe(['-10.0000', '25.5000'])
        ->and([$sign->lines[0]->amount, $sign->lines[1]->amount])->toBe(['-10.0000', '5.0000'])
        ->and([$card->lines[0]->amount, $card->lines[1]->amount])->toBe(['-12.3000', '2.0000']);

    [$unknown] = parseTabular("Date,Amount,DC\n2026-01-05,10.00,X\n", ['amount_mode' => 'sign_column', 'column_mappings' => ['booking_date' => 'Date', 'amount' => 'Amount', 'sign' => 'DC']]);
    expect($unknown->lines[0]->errors)->toBe(['tabular_unknown_sign:X']);
});

test('a fee column is kept apart and, for a gross amount, deducted from the balance', function (): void {
    $csv = "Date,Gross,Fee\n2026-01-05,100.00,1.50\n2026-01-06,-100.00,1.00\n";

    [$gross] = parseTabular($csv, ['fee_mode' => 'gross_in_amount', 'column_mappings' => ['booking_date' => 'Date', 'amount' => 'Gross', 'fee_amount' => 'Fee']]);
    [$net] = parseTabular($csv, ['column_mappings' => ['booking_date' => 'Date', 'amount' => 'Gross', 'fee_amount' => 'Fee']]);

    expect([$gross->lines[0]->amount, $gross->lines[0]->feeAmount])->toBe(['98.5000', '1.5000'])
        ->and([$gross->lines[1]->amount, $gross->lines[1]->feeAmount])->toBe(['-101.0000', '1.0000'])
        ->and($net->lines[0]->amount)->toBe('100.0000')
        ->and($net->lines[0]->feeAmount)->toBe('1.5000');
});

test('headers can be alternatives in several languages and a missing optional column is only a warning', function (): void {
    [$statement] = parseTabular("Date;Betrag\n05.01.2026;1,00\n", [
        'delimiter' => ';', 'date_format' => 'dd.MM.yyyy', 'decimal_separator' => ',',
        'column_mappings' => ['booking_date' => 'Datum|Date|Data', 'amount' => 'Importo|Betrag', 'reference' => 'Referenz|Reference'],
    ]);

    expect($statement->lines[0]->amount)->toBe('1.0000')->and($statement->warnings)->toBe(['tabular_optional_column_missing:reference']);

    expect(fn () => parseTabular("Date;Other\n05.01.2026;1,00\n", ['column_mappings' => ['booking_date' => 'Date', 'amount' => 'Betrag']]))->toThrow(StatementParseException::class);
    expect(fn () => parseTabular("Date;Other\n05.01.2026;1,00\n", ['column_mappings' => ['booking_date' => 'Date']]))->toThrow(StatementParseException::class);
});

test('the header offset, the footer rows, the balance cells and the skip pattern are honoured', function (): void {
    $csv = "Opening balance;1000.00\nClosing balance;1010.50\nDate;Text;Amount\n2026-01-05;A;10.00\n2026-01-06;SUBTOTAL;999.00\n2026-01-07;B;0.50\nTotal;;10.50\n";

    [$statement] = parseTabular($csv, [
        'delimiter' => ';', 'header_row_index' => 2, 'skip_footer_rows' => 1, 'skip_row_pattern' => 'SUBTOTAL',
        'opening_balance_cell' => 'B1', 'closing_balance_cell' => 'B2',
        'column_mappings' => ['booking_date' => 'Date', 'description' => 'Text', 'amount' => 'Amount'],
    ]);

    expect($statement->lines)->toHaveCount(2)
        ->and($statement->openingBalance)->toBe('1000.0000')
        ->and($statement->closingBalance)->toBe('1010.5000')
        ->and(array_map(static fn ($line): string => $line->amount, $statement->lines))->toBe(['10.0000', '0.5000']);
});

test('a file without a header is addressed by column position', function (): void {
    [$statement] = parseTabular("2026-01-05,Coffee,-3.20\n2026-01-06,Salary,2500.00\n", [
        'header_row_index' => -1, 'column_mappings' => ['booking_date' => 0, 'description' => 1, 'amount' => 2],
    ]);

    expect($statement->lines)->toHaveCount(2)->and($statement->lines[1]->description)->toBe('Salary')->and($statement->lines[0]->amount)->toBe('-3.2000');
});

test('original currency and exchange rate columns are read together', function (): void {
    [$statement] = parseTabular("Date,Amount,Orig,OrigCcy,Rate\n2026-01-05,-92.50,100.00,USD,1.081\n", [
        'column_mappings' => ['booking_date' => 'Date', 'amount' => 'Amount', 'original_amount' => 'Orig', 'original_currency' => 'OrigCcy', 'exchange_rate' => 'Rate'],
    ]);

    expect($statement->lines[0]->originalAmount)->toBe('100.0000')->and($statement->lines[0]->originalCurrency)->toBe('USD')->and($statement->lines[0]->exchangeRate)->toBe('1.08100000');
});

test('the delimiter is detected and the visual mapper receives the raw rows with a proposed mapping', function (): void {
    $csv = "Account statement\n\nBuchungsdatum;Buchungstext;Betrag;Währung\n05.01.2026;Kaffee;-4.50;CHF\n06.01.2026;Lohn;2'500.00;CHF\n";
    $inspection = (new GridInspector(new FormatDetector, new TabularGridReader))->inspect($csv, 'export.csv');

    expect($inspection['tabular'])->toBeTrue()
        ->and($inspection['delimiter'])->toBe(';')
        ->and($inspection['encoding'])->toBe('UTF-8')
        ->and($inspection['rows'][3][1])->toBe('Kaffee')
        ->and($inspection['suggested']['header_row_index'])->toBe(2)
        ->and($inspection['suggested']['date_format'])->toBe('dd.MM.yyyy')
        ->and($inspection['suggested']['column_mappings'])->toMatchArray(['booking_date' => 'Buchungsdatum', 'description' => 'Buchungstext', 'amount' => 'Betrag', 'currency' => 'Währung']);

    expect((new GridInspector(new FormatDetector, new TabularGridReader))->inspect(":20:A\n:61:2601020102D5,00NTRFNONREF//B1\n", 'a.sta')['tabular'])->toBeFalse();
});
