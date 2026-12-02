<?php

declare(strict_types=1);

use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Parsers\Bai2Parser;
use Modules\UniversalBankStatementImporter\Domain\Parsers\FormatDetector;
use Modules\UniversalBankStatementImporter\Domain\Parsers\OfxQifParser;
use Modules\UniversalBankStatementImporter\Domain\Support\BalanceVerifier;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

function bsiContext(array $config = [], string $currency = 'EUR'): ParserContext
{
    return new ParserContext(ParserConfig::fromArray($config), $currency, null);
}

function bai2Sample(string $trailer = '49,1030000,5/'): string
{
    return "01,SENDER,RECEIVER,260115,1200,1,80,,2/\n02,RECEIVER,SENDER,1,260115,1200,USD,/\n03,0975312,USD,010,500000,,,015,512550,,/\n"
        ."16,195,15000,0,BANKREF1,CUSTREF1,Wire from ACME INV-100/\n88,continued text/\n16,455,2450,,BANKREF2,,Check paid/\n"
        .$trailer."\n98,1030000,1,8/\n99,1030000,1,10/\n";
}

test('a BAI2 file gives one statement per account with ledger balances, signed details and joined continuation records', function (): void {
    [$statement] = (new Bai2Parser)->parse(bai2Sample(), bsiContext());

    expect($statement->format)->toBe(FileFormat::BAI2)
        ->and($statement->currency)->toBe('USD')
        ->and($statement->openingBalance)->toBe('5000.0000')
        ->and($statement->closingBalance)->toBe('5125.5000')
        ->and($statement->periodFrom)->toBe('2026-01-15')
        ->and($statement->warnings)->toBe([])
        ->and($statement->lines)->toHaveCount(2);

    [$credit, $debit] = $statement->lines;

    expect($credit->amount)->toBe('150.0000')
        ->and($credit->bookingDate)->toBe('2026-01-15')
        ->and($credit->externalTxRef)->toBe('BANKREF1')
        ->and($credit->description)->toBe('Wire from ACME INV-100,continued text')
        ->and($credit->structuredRemittance['bai_type_code'])->toBe('195')
        ->and($debit->amount)->toBe('-24.5000')
        ->and(BalanceVerifier::verify($statement->openingBalance, $statement->closingBalance, $statement->lines)['verified'])->toBeTrue();
});

test('the account trailer control total and record count are verified', function (): void {
    [$wrongCount] = (new Bai2Parser)->parse(bai2Sample('49,1030000,9/'), bsiContext());
    [$wrongTotal] = (new Bai2Parser)->parse(bai2Sample('49,1000000,5/'), bsiContext());

    expect($wrongCount->warnings)->toBe(['bai2_record_count_mismatch'])->and($wrongTotal->warnings)->toBe(['bai2_control_total_mismatch']);
});

test('BAI2 amounts follow the minor units of the currency', function (): void {
    $yen = str_replace(['USD', '500000', '512550', '15000', '2450'], ['JPY', '5000', '5125', '150', '24'], bai2Sample('49,1030000,5/'));
    [$statement] = (new Bai2Parser)->parse($yen, bsiContext());

    expect($statement->openingBalance)->toBe('5000.0000')->and($statement->lines[0]->amount)->toBe('150.0000');
});

test('a file that is not BAI2 or has no account is refused', function (): void {
    expect(fn () => (new Bai2Parser)->parse("99,0,1,1/\n", bsiContext()))->toThrow(StatementParseException::class);
    expect(fn () => (new Bai2Parser)->parse("01,A,B,260115,1200,1,80,,2/\n02,B,A,1,260115,1200,USD,/\n", bsiContext()))->toThrow(StatementParseException::class);
});

function ofxSample(): string
{
    return "OFXHEADER:100\nDATA:OFXSGML\nVERSION:102\nCHARSET:1252\n\n<OFX>\n<BANKMSGSRSV1>\n<STMTTRNRS>\n<STMTRS>\n<CURDEF>CHF\n<BANKACCTFROM>\n<BANKID>0076\n<ACCTID>CH9300762011623852957\n<ACCTTYPE>CHECKING\n</BANKACCTFROM>\n"
        ."<BANKTRANLIST>\n<DTSTART>20260101\n<DTEND>20260131\n<STMTTRN>\n<TRNTYPE>DEBIT\n<DTPOSTED>20260105120000\n<TRNAMT>-45.90\n<FITID>2026010501\n<NAME>Migros Zurich\n<MEMO>Einkauf\n</STMTTRN>\n"
        ."<STMTTRN>\n<TRNTYPE>CREDIT\n<DTPOSTED>20260110\n<TRNAMT>1,250.00\n<FITID>2026011001\n<NAME>ACME AG\n</STMTTRN>\n</BANKTRANLIST>\n<LEDGERBAL>\n<BALAMT>1204.10\n<DTASOF>20260131\n</LEDGERBAL>\n</STMTRS>\n</STMTTRNRS>\n</BANKMSGSRSV1>\n</OFX>\n";
}

test('an OFX 1 SGML statement with unclosed leaf tags is read with its closing balance and no opening balance', function (): void {
    [$statement] = (new OfxQifParser)->parse(ofxSample(), bsiContext());

    expect($statement->format)->toBe(FileFormat::OFX)
        ->and($statement->currency)->toBe('CHF')
        ->and($statement->accountIban)->toBe('CH9300762011623852957')
        ->and($statement->openingBalance)->toBeNull()
        ->and($statement->closingBalance)->toBe('1204.1000')
        ->and($statement->periodFrom)->toBe('2026-01-01')
        ->and($statement->periodTo)->toBe('2026-01-31')
        ->and($statement->lines)->toHaveCount(2)
        ->and($statement->lines[0]->amount)->toBe('-45.9000')
        ->and($statement->lines[0]->bookingDate)->toBe('2026-01-05')
        ->and($statement->lines[0]->externalTxRef)->toBe('2026010501')
        ->and($statement->lines[0]->description)->toBe('Migros Zurich - Einkauf')
        ->and($statement->lines[0]->counterpartyName)->toBe('Migros Zurich')
        ->and($statement->lines[1]->amount)->toBe('1250.0000');
});

test('an OFX 2 XML credit card statement is read too', function (): void {
    $xml = '<?xml version="1.0"?><OFX><CREDITCARDMSGSRSV1><CCSTMTTRNRS><CCSTMTRS><CURDEF>USD</CURDEF><CCACCTFROM><ACCTID>4111111111111111</ACCTID></CCACCTFROM>'
        .'<BANKTRANLIST><STMTTRN><TRNTYPE>DEBIT</TRNTYPE><DTPOSTED>20260203</DTPOSTED><TRNAMT>-19.99</TRNAMT><FITID>A1</FITID><NAME>Shop &amp; Co</NAME></STMTTRN></BANKTRANLIST>'
        .'<LEDGERBAL><BALAMT>-19.99</BALAMT><DTASOF>20260203</DTASOF></LEDGERBAL></CCSTMTRS></CCSTMTTRNRS></CREDITCARDMSGSRSV1></OFX>';

    [$statement] = (new OfxQifParser)->parse($xml, bsiContext());

    expect($statement->currency)->toBe('USD')->and($statement->lines[0]->counterpartyName)->toBe('Shop & Co')->and($statement->lines[0]->amount)->toBe('-19.9900')->and($statement->accountIban)->toBeNull();
});

test('a QIF file is read with the opening balance entry, the apostrophe years and the profile date format', function (): void {
    $qif = "!Type:Bank\nD12/31/2025\nT500.00\nPOpening Balance\n^\nD01/05/2026\nT-45.90\nPMigros\nMGroceries\nN1001\n^\nD01/10/2026\nT1,250.00\nPACME AG\n^\n";

    [$us] = (new OfxQifParser)->parse($qif, bsiContext());
    [$eu] = (new OfxQifParser)->parse($qif, bsiContext(['date_format' => 'dd/MM/yyyy']));
    [$apostrophe] = (new OfxQifParser)->parse("!Type:CCard\nD1/ 5'26\nT-3.00\nPCafe\n^\n", bsiContext());

    expect($us->format)->toBe(FileFormat::QIF)
        ->and($us->openingBalance)->toBe('500.0000')
        ->and($us->lines)->toHaveCount(2)
        ->and($us->lines[0]->bookingDate)->toBe('2026-01-05')
        ->and($us->lines[0]->description)->toBe('Migros - Groceries')
        ->and($us->lines[0]->externalTxRef)->toBe('1001')
        ->and($us->lines[1]->amount)->toBe('1250.0000')
        ->and($eu->lines[0]->bookingDate)->toBe('2026-05-01')
        ->and($apostrophe->lines[0]->bookingDate)->toBe('2026-01-05');
});

test('an OFX file without a statement and a QIF entry without an amount are refused', function (): void {
    expect(fn () => (new OfxQifParser)->parse('<OFX><SIGNONMSGSRSV1></SIGNONMSGSRSV1></OFX>', bsiContext()))->toThrow(StatementParseException::class);
    expect(fn () => (new OfxQifParser)->parse("!Type:Bank\nD01/05/2026\nPNo amount\n^\n", bsiContext()))->toThrow(StatementParseException::class);
});

test('the format is detected from the content before the extension', function (): void {
    $detector = new FormatDetector;

    expect($detector->detect(":20:X\n:25:CH93\n", 'export.txt'))->toBe(FileFormat::MT940)
        ->and($detector->detect(":20:X\n:34F:EURD0,\n", 'export.txt'))->toBe(FileFormat::MT942)
        ->and($detector->detect('{1:F01BANK}{2:I940BANK}{4:'."\n:20:X\n-}", 'a.sta'))->toBe(FileFormat::MT940)
        ->and($detector->detect(bai2Sample(), 'a.dat'))->toBe(FileFormat::BAI2)
        ->and($detector->detect(ofxSample(), 'a.txt'))->toBe(FileFormat::OFX)
        ->and($detector->detect("!Type:Bank\nD01/05/2026\n", 'a.txt'))->toBe(FileFormat::QIF)
        ->and($detector->detect("Date;Amount\n05.01.2026;1,00\n", 'a.csv'))->toBe(FileFormat::CSV)
        ->and($detector->detect("PK\x03\x04binary", 'a.bin'))->toBe(FileFormat::XLSX);

    expect(fn () => $detector->detect('   ', 'a.csv'))->toThrow(StatementParseException::class);
});
