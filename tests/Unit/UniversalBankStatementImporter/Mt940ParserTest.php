<?php

declare(strict_types=1);

use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Parsers\Mt940InformationParser;
use Modules\UniversalBankStatementImporter\Domain\Parsers\Mt940Parser;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

function mt940Context(): ParserContext
{
    return new ParserContext(new ParserConfig, 'EUR', null);
}

function mt940Sample(): string
{
    return ":20:STMT0001\n:25:CH9300762011623852957\n:28C:00001/001\n:60F:C260101EUR1000,00\n"
        .":61:2601020102D250,00NTRFNONREF//BANKREF1\n:86:?00Überweisung?20EREF+E2E123?21SVWZ+Rechnung 2026-001?32Mustermann AG?31CH9300762011623852957\n"
        .":61:2601050105C1500,50NTRFINV55//BR2\n:86:SVWZ+Payment invoice INV-77 EREF+X1 IBAN+DE89370400440532013000\n"
        .":62F:C260131EUR2250,50\n";
}

test('an MT940 statement is read with balances, dates, signed amounts and the structured information field', function (): void {
    [$statement] = (new Mt940Parser)->parse(mt940Sample(), mt940Context());

    expect($statement->format)->toBe(FileFormat::MT940)
        ->and($statement->statementNumber)->toBe('00001/001')
        ->and($statement->accountIban)->toBe('CH9300762011623852957')
        ->and($statement->currency)->toBe('EUR')
        ->and($statement->openingBalance)->toBe('1000.0000')
        ->and($statement->closingBalance)->toBe('2250.5000')
        ->and($statement->periodFrom)->toBe('2026-01-01')
        ->and($statement->periodTo)->toBe('2026-01-31')
        ->and($statement->lines)->toHaveCount(2);

    [$debit, $credit] = $statement->lines;

    expect($debit->amount)->toBe('-250.0000')
        ->and($debit->bookingDate)->toBe('2026-01-02')
        ->and($debit->externalTxRef)->toBe('BANKREF1')
        ->and($debit->description)->toBe('Rechnung 2026-001')
        ->and($debit->counterpartyName)->toBe('Mustermann AG')
        ->and($debit->counterpartyIban)->toBe('CH9300762011623852957')
        ->and($debit->structuredRemittance['tags']['EREF'])->toBe('E2E123')
        ->and($debit->structuredRemittance['booking_text'])->toBe('Überweisung')
        ->and($credit->amount)->toBe('1500.5000')
        ->and($credit->externalTxRef)->toBe('BR2')
        ->and($credit->description)->toBe('Payment invoice INV-77')
        ->and($credit->counterpartyIban)->toBe('DE89370400440532013000')
        ->and($credit->structuredRemittance['tags']['EREF'])->toBe('X1');
});

test('the SWIFT message envelope and the end marker are accepted', function (): void {
    $wrapped = "{1:F01BANKBEBBAXXX0000000000}{2:I940BANKDEFFXXXXN}{4:\r\n".str_replace("\n", "\r\n", mt940Sample()).'-}';

    $statements = (new Mt940Parser)->parse($wrapped, mt940Context());

    expect($statements)->toHaveCount(1)->and($statements[0]->lines)->toHaveCount(2)->and($statements[0]->closingBalance)->toBe('2250.5000');
});

test('a file with several statements gives one statement per :20: block', function (): void {
    $content = ":20:A\n:25:DE89370400440532013000\n:60F:C261230EUR10,00\n:61:2612310102D5,00NTRFNONREF//B1\n:86:Free text narrative line one\nline two\n:62F:D261231EUR5,00\n"
        .":20:B\n:25:DE89370400440532013000\n:60F:C261231EUR5,00\n:61:261231C1,00NMSCX1\n:62F:C261231EUR6,00\n";

    $statements = (new Mt940Parser)->parse($content, mt940Context());

    expect($statements)->toHaveCount(2)
        ->and($statements[0]->closingBalance)->toBe('-5.0000')
        ->and($statements[0]->lines[0]->description)->toBe('Free text narrative line one line two')
        ->and($statements[1]->openingBalance)->toBe('5.0000')
        ->and($statements[1]->lines[0]->externalTxRef)->toBe('X1');
});

test('the entry date takes the year of the value date that is closest, across the year end', function (): void {
    [$statement] = (new Mt940Parser)->parse(":20:A\n:60F:C261230EUR10,00\n:61:2612310102D5,00NTRFNONREF//B1\n:62F:C261231EUR5,00\n", mt940Context());

    expect($statement->lines[0]->valueDate)->toBe('2026-12-31')->and($statement->lines[0]->bookingDate)->toBe('2027-01-02');
});

test('reversals flip the direction: RC is a debit and RD a credit', function (): void {
    [$statement] = (new Mt940Parser)->parse(":20:A\n:60F:C260101EUR100,00\n:61:2601020102RC10,00NTRFNONREF//X1\n:61:2601030103RD4,50NTRFNONREF//X2\n:62F:C260131EUR94,50\n", mt940Context());

    expect($statement->lines[0]->amount)->toBe('-10.0000')
        ->and($statement->lines[1]->amount)->toBe('4.5000')
        ->and($statement->lines[0]->structuredRemittance['is_reversal'])->toBeTrue();
});

test('an MT942 interim report has no balances and is recognised by its floor limit field', function (): void {
    [$statement] = (new Mt940Parser)->parse(":20:IR1\n:25:CH9300762011623852957\n:34F:EURD0,\n:13D:2601151200+0100\n:61:2601150115C20,00NTRFNONREF//T1\n:86:Interim credit\n:90C:1EUR20,00\n", mt940Context());

    expect($statement->format)->toBe(FileFormat::MT942)
        ->and($statement->openingBalance)->toBeNull()
        ->and($statement->closingBalance)->toBeNull()
        ->and($statement->lines)->toHaveCount(1);
});

test('a malformed entry or balance is refused with its code', function (): void {
    expect(fn () => (new Mt940Parser)->parse(":20:A\n:61:NOT A DATE\n", mt940Context()))->toThrow(StatementParseException::class);
    expect(fn () => (new Mt940Parser)->parse(":20:A\n:60F:X260101EUR1,00\n", mt940Context()))->toThrow(StatementParseException::class);
    expect(fn () => (new Mt940Parser)->parse('nothing here', mt940Context()))->toThrow(StatementParseException::class);
});

test('the information field is read as ZKA sub-fields, SEPA tags or free text', function (): void {
    $zka = Mt940InformationParser::parse('166?00SEPA Credit?10931?20EREF+NOTPROVIDED?21KREF+K1?22SVWZ+Invoice 2026-5?30COBADEFF?31DE89370400440532013000?32ACME GMBH');

    expect($zka['gvc'])->toBe('166')
        ->and($zka['booking_text'])->toBe('SEPA Credit')
        ->and($zka['primanota'])->toBe('931')
        ->and($zka['description'])->toBe('Invoice 2026-5')
        ->and($zka['counterparty_name'])->toBe('ACME GMBH')
        ->and($zka['counterparty_iban'])->toBe('DE89370400440532013000')
        ->and($zka['counterparty_bic'])->toBe('COBADEFF')
        ->and($zka['tags']['KREF'])->toBe('K1');

    $plain = Mt940InformationParser::parse("Payment of invoice\n4711 thank you");
    expect($plain['structured'])->toBeFalse()->and($plain['description'])->toBe('Payment of invoice 4711 thank you');

    $sepa = Mt940InformationParser::parse('EREF+E1 MREF+M1 CRED+DE98ZZZ09999999999 SVWZ+Rent January ABWA+Landlord Ltd');
    expect($sepa['tags'])->toHaveKeys(['EREF', 'MREF', 'CRED', 'SVWZ', 'ABWA'])
        ->and($sepa['description'])->toBe('Rent January')
        ->and($sepa['counterparty_name'])->toBe('Landlord Ltd');
});
