<?php

declare(strict_types=1);

use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;
use Modules\BulkOperations\Services\Processing\FieldValueParser;
use Modules\BulkOperations\Services\Quality\Checksums;
use Modules\BulkOperations\Services\Quality\FieldNormalizer;

test('the IBAN checksum accepts valid Swiss and Italian IBANs and rejects a changed digit', function (): void {
    expect(Checksums::iban('CH9300762011623852957'))->toBeTrue()
        ->and(Checksums::iban('CH93 0076 2011 6238 5295 7'))->toBeTrue()
        ->and(Checksums::iban('IT60X0542811101000000123456'))->toBeTrue()
        ->and(Checksums::iban('CH9300762011623852958'))->toBeFalse()
        ->and(Checksums::iban('not an iban'))->toBeFalse();
});

test('the Italian partita IVA, codice fiscale and Swiss UID check digits are verified', function (): void {
    expect(Checksums::italianVat('01234567897'))->toBeTrue()
        ->and(Checksums::italianVat('01234567890'))->toBeFalse()
        ->and(Checksums::italianVat('123'))->toBeFalse()
        ->and(Checksums::italianFiscalCode('RSSMRA80A01H501U'))->toBeTrue()
        ->and(Checksums::italianFiscalCode('RSSMRA80A01H501X'))->toBeFalse()
        ->and(Checksums::swissUid('123456788'))->toBeTrue()
        ->and(Checksums::swissUid('123456789'))->toBeFalse();
});

test('the normalizers format identifiers, phone numbers and postal codes', function (): void {
    $normalizer = new FieldNormalizer;
    $all = array_fill_keys(['trim', 'collapse_spaces', 'title_case_names', 'uppercase_codes', 'lowercase_email', 'iban', 'vat', 'fiscal_code', 'phone', 'postal_code'], true);
    $field = static fn (string $name, BulkFieldType $type): BulkFieldDefinition => new BulkFieldDefinition($name, $type);

    expect($normalizer->normalize($field('iban', BulkFieldType::Iban), ' ch93 0076 2011 6238 5295 7 ', $all))->toBe('CH9300762011623852957')
        ->and($normalizer->normalize($field('vat_number', BulkFieldType::Vat), '01234567897', $all))->toBe('IT01234567897')
        ->and($normalizer->normalize($field('uid_number', BulkFieldType::Vat), 'che 123.456.788 mwst', $all))->toBe('CHE-123.456.788 MWST')
        ->and($normalizer->normalize($field('fiscal_code', BulkFieldType::FiscalCode), ' rssmra80a01 h501u', $all))->toBe('RSSMRA80A01H501U')
        ->and($normalizer->normalize($field('email', BulkFieldType::Email), ' Info@Acme.IT ', $all))->toBe('info@acme.it')
        ->and($normalizer->normalize($field('phone', BulkFieldType::Phone), '091 123 45 67', $all, 'CH'))->toBe('+41911234567')
        ->and($normalizer->normalize($field('phone', BulkFieldType::Phone), '0039 02 1234567', $all, 'IT'))->toBe('+39021234567')
        ->and($normalizer->normalize($field('phone', BulkFieldType::Phone), '02 1234567', $all, 'IT'))->toBe('+39021234567')
        ->and($normalizer->normalize($field('postal_code', BulkFieldType::PostalCode), '123', $all, 'IT'))->toBe('00123')
        ->and($normalizer->normalize($field('postal_code', BulkFieldType::PostalCode), '690', $all, 'CH'))->toBe('0690')
        ->and($normalizer->normalize($field('first_name', BulkFieldType::String), 'ANNA   MARIA', $all))->toBe('Anna Maria')
        ->and($normalizer->normalize($field('last_name', BulkFieldType::String), 'McDonald', $all))->toBe('McDonald')
        ->and($normalizer->normalize($field('country', BulkFieldType::String), ' ch ', $all))->toBe('CH')
        ->and($normalizer->normalize($field('name', BulkFieldType::String), '   ', $all))->toBeNull();
});

test('a normalizer that is switched off leaves the value as it is', function (): void {
    $normalizer = new FieldNormalizer;

    expect($normalizer->normalize(new BulkFieldDefinition('email', BulkFieldType::Email), 'Info@Acme.IT', ['trim' => true]))->toBe('Info@Acme.IT');
});

test('numbers are parsed from Swiss, Italian and English notation', function (): void {
    $parser = new FieldValueParser;

    expect($parser->decimalString("1'234.50"))->toBe('1234.50')
        ->and($parser->decimalString('1.234,50'))->toBe('1234.50')
        ->and($parser->decimalString('1,234.50'))->toBe('1234.50')
        ->and($parser->decimalString('12,5'))->toBe('12.5')
        ->and($parser->decimalString('1.234.567'))->toBe('1234567')
        ->and($parser->decimalString('abc'))->toBeNull();
});

test('values are converted to the type of the field or rejected with a code', function (): void {
    $parser = new FieldValueParser;
    $decimal = new BulkFieldDefinition('price', BulkFieldType::Decimal, min: 0, max: 100);

    expect($parser->parse($decimal, '12,50'))->toBe(['ok' => true, 'value' => '12.50'])
        ->and($parser->parse($decimal, '-1')['code'] ?? null)->toBe('out_of_range')
        ->and($parser->parse($decimal, 'x')['code'] ?? null)->toBe('invalid_number')
        ->and($parser->parse(new BulkFieldDefinition('days', BulkFieldType::Integer), '30'))->toBe(['ok' => true, 'value' => 30])
        ->and($parser->parse(new BulkFieldDefinition('days', BulkFieldType::Integer), '30.5')['code'] ?? null)->toBe('invalid_number')
        ->and($parser->parse(new BulkFieldDefinition('flag', BulkFieldType::Boolean), 'Sì'))->toBe(['ok' => true, 'value' => true])
        ->and($parser->parse(new BulkFieldDefinition('flag', BulkFieldType::Boolean), 'nein'))->toBe(['ok' => true, 'value' => false])
        ->and($parser->parse(new BulkFieldDefinition('flag', BulkFieldType::Boolean), 'maybe')['code'] ?? null)->toBe('invalid_boolean')
        ->and($parser->parse(new BulkFieldDefinition('d', BulkFieldType::Date), '31.12.2026'))->toBe(['ok' => true, 'value' => '2026-12-31'])
        ->and($parser->parse(new BulkFieldDefinition('d', BulkFieldType::Date), '2026-02-30')['code'] ?? null)->toBe('invalid_date')
        ->and($parser->parse(new BulkFieldDefinition('type', BulkFieldType::Enum, acceptedValues: ['asset', 'expense']), 'ASSET'))->toBe(['ok' => true, 'value' => 'asset'])
        ->and($parser->parse(new BulkFieldDefinition('type', BulkFieldType::Enum, acceptedValues: ['asset']), 'cash')['code'] ?? null)->toBe('invalid_enum')
        ->and($parser->parse(new BulkFieldDefinition('email', BulkFieldType::Email), 'nope')['code'] ?? null)->toBe('invalid_email')
        ->and($parser->parse(new BulkFieldDefinition('code', BulkFieldType::String, maxLength: 3), 'abcd')['code'] ?? null)->toBe('too_long');
});
