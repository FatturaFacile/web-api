<?php

declare(strict_types=1);

use Modules\SandboxProvisioning\Seeding\Domains\ProjectsDemoSeeder;
use Modules\SandboxProvisioning\Seeding\Domains\Support\Identifiers;

it('computes the modulo 10 recursive check digit of a QR reference', function (): void {
    // The sample reference of the Swiss implementation guidelines: 21 00000 00003 13947 14300 09017.
    expect(Identifiers::mod10Recursive('21000000000313947143000901'))->toBe(7)
        ->and(Identifiers::isValidQrr('210000000003139471430009017'))->toBeTrue()
        ->and(Identifiers::isValidQrr('210000000003139471430009018'))->toBeFalse();
});

it('builds a 27 digit QRR reference with a valid check digit', function (): void {
    $reference = Identifiers::qrrReference('990012', '0003202600012');

    expect($reference)->toHaveLength(27)
        ->and(ctype_digit($reference))->toBeTrue()
        ->and(Identifiers::isValidQrr($reference))->toBeTrue();
});

it('rejects a QR reference body that is empty or too long', function (): void {
    expect(fn () => Identifiers::qrrReference('', ''))->toThrow(InvalidArgumentException::class)
        ->and(fn () => Identifiers::qrrReference(str_repeat('1', 20), str_repeat('2', 10)))->toThrow(InvalidArgumentException::class);
});

it('builds creditor references ISO 11649 with valid check digits', function (): void {
    expect(Identifiers::scorReference('539007547034'))->toBe('RF18539007547034')
        ->and(Identifiers::isValidScor('RF18539007547034'))->toBeTrue()
        ->and(Identifiers::isValidScor('RF19539007547034'))->toBeFalse();

    $generated = Identifiers::scorReference('02202600031');
    expect(Identifiers::isValidScor($generated))->toBeTrue();
});

it('validates and generates IBANs', function (): void {
    expect(Identifiers::isValidIban('CH9300762011623852957'))->toBeTrue()
        ->and(Identifiers::isValidIban('CH4431999123000889012'))->toBeTrue()
        ->and(Identifiers::isValidIban('IT60X0542811101000000123456'))->toBeTrue()
        ->and(Identifiers::isValidIban('IT60X0542811101000000123457'))->toBeFalse()
        ->and(Identifiers::isValidIban(Identifiers::swissIban('00762', '123456789012')))->toBeTrue()
        ->and(Identifiers::isValidIban(Identifiers::italianIban('03069', '09400', '400000007919')))->toBeTrue();
});

it('computes the Italian CIN of the sample IBAN', function (): void {
    expect(Identifiers::italianCin('0542811101000000123456'))->toBe('X');
});

it('generates Swiss UIDs and AHV numbers with valid check digits', function (): void {
    foreach ([1, 7_000_000, 7_037_913, 99_999_999] as $body) {
        expect(Identifiers::isValidSwissUid(Identifiers::swissUid($body)))->toBeTrue();
    }
    foreach ([1_000_000, 1_037_717, 123_456_789] as $body) {
        $number = Identifiers::avsNumber($body);
        expect($number)->toStartWith('756.')->and(Identifiers::isValidAvsNumber($number))->toBeTrue();
    }
    expect(Identifiers::isValidAvsNumber('756.1234.5678.98'))->toBeFalse();
});

it('generates partite IVA and codici fiscali with valid control digits', function (): void {
    expect(Identifiers::isValidPartitaIva('01234567897'))->toBeTrue()
        ->and(Identifiers::isValidPartitaIva('01234567890'))->toBeFalse()
        ->and(Identifiers::isValidPartitaIva(Identifiers::partitaIva(7_037_913, 101)))->toBeTrue();

    // The classic textbook example.
    expect(Identifiers::codiceFiscale('Rossi', 'Mario', '1985-12-10', 'M', 'A562'))->toBe('RSSMRA85T10A562S');
    $female = Identifiers::codiceFiscale('Beretta', 'Sara', '1990-03-14', 'F', 'F205');
    expect(Identifiers::isValidCodiceFiscale($female))->toBeTrue()
        ->and(substr($female, 9, 2))->toBe('54');
});

it('derives CIG and CUP codes of the right shape from a stable key', function (): void {
    $cig = ProjectsDemoSeeder::cig('customer-1');
    $cup = ProjectsDemoSeeder::cup('customer-1');

    expect($cig)->toMatch('/^[A-Z0-9]{10}$/')
        ->and($cup)->toMatch('/^J[A-Z0-9]{14}$/')
        ->and(ProjectsDemoSeeder::cig('customer-1'))->toBe($cig)
        ->and(ProjectsDemoSeeder::cig('customer-2'))->not->toBe($cig);
});
