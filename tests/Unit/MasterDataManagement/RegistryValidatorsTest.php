<?php

declare(strict_types=1);

use Modules\MasterDataManagement\Domain\Validators\ItalianFiscalCodeValidator;
use Modules\MasterDataManagement\Domain\Validators\ItalianVatValidator;
use Modules\MasterDataManagement\Domain\Validators\SwissUidValidator;

test('a Swiss UID is normalised to CHE-xxx.xxx.xxx and its modulo 11 check digit is verified', function (): void {
    expect(SwissUidValidator::normalize('che116281710'))->toBe('CHE-116.281.710')
        ->and(SwissUidValidator::normalize(' CHE-116.281.710 '))->toBe('CHE-116.281.710')
        ->and(SwissUidValidator::normalize('CHE 116 281 710'))->toBe('CHE-116.281.710')
        ->and(SwissUidValidator::isValid('CHE-116.281.711'))->toBeFalse()
        ->and(SwissUidValidator::isValid('CHE-116.281'))->toBeFalse()
        ->and(SwissUidValidator::isValid('IT-116.281.710'))->toBeFalse()
        ->and(SwissUidValidator::isValid(null))->toBeFalse();
});

test('the check digit uses the weights 5 4 3 2 7 6 5 4 and never issues a ten', function (): void {
    // 1*5 + 1*4 + 6*3 + 2*2 + 8*7 + 1*6 + 7*5 + 1*4 = 132 = 12 * 11, so 11 - 0 = 11, which stands for 0.
    expect(SwissUidValidator::checkDigit('11628171'))->toBe(0)
        ->and(SwissUidValidator::checkDigit('00000001'))->toBe(7)
        ->and(SwissUidValidator::checkDigit('00000010'))->toBe(6)
        // 3*4 = 12 = 1 mod 11, so the check digit would be 10, which is never issued: no UID can carry it.
        ->and(SwissUidValidator::checkDigit('00000003'))->toBeNull()
        ->and(SwissUidValidator::isValid('CHE-000.000.030'))->toBeFalse()
        ->and(SwissUidValidator::checkDigit('abc'))->toBeNull();
});

test('a Swiss VAT number is a valid UID followed by MWST, TVA or IVA', function (): void {
    expect(SwissUidValidator::isValidVat('CHE-116.281.710 MWST'))->toBeTrue()
        ->and(SwissUidValidator::isValidVat('CHE-116.281.710 TVA'))->toBeTrue()
        ->and(SwissUidValidator::isValidVat('CHE-116.281.710 IVA'))->toBeTrue()
        ->and(SwissUidValidator::isValidVat('CHE-116.281.710'))->toBeFalse()
        ->and(SwissUidValidator::isValidVat('CHE-116.281.711 MWST'))->toBeFalse()
        ->and(SwissUidValidator::normalize('CHE-116.281.710 MWST'))->toBe('CHE-116.281.710');
});

test('an Italian Partita IVA needs eleven digits and the Luhn variant check digit', function (): void {
    expect(ItalianVatValidator::isValid('00743110157'))->toBeTrue()
        ->and(ItalianVatValidator::normalize('IT 007.4311.0157'))->toBe('00743110157')
        ->and(ItalianVatValidator::isValid('00743110158'))->toBeFalse()
        ->and(ItalianVatValidator::isValid('0074311015'))->toBeFalse()
        ->and(ItalianVatValidator::isValid('0000000000A'))->toBeFalse()
        ->and(ItalianVatValidator::isValid('00000000000'))->toBeFalse();
});

test('an Italian Codice Fiscale is checked for a person (check letter) and for an entity (eleven digits)', function (): void {
    expect(ItalianFiscalCodeValidator::isValid('RSSMRA85T10A562S'))->toBeTrue()
        ->and(ItalianFiscalCodeValidator::normalize('rssmra85t10a562s'))->toBe('RSSMRA85T10A562S')
        ->and(ItalianFiscalCodeValidator::isValid('RSSMRA85T10A562X'))->toBeFalse()
        ->and(ItalianFiscalCodeValidator::isValid('RSSMRA85T10A562'))->toBeFalse()
        ->and(ItalianFiscalCodeValidator::isValid('00743110157'))->toBeTrue()
        ->and(ItalianFiscalCodeValidator::isValid('00743110158'))->toBeFalse()
        ->and(ItalianFiscalCodeValidator::isEntityCode('00743110157'))->toBeTrue()
        ->and(ItalianFiscalCodeValidator::isEntityCode('RSSMRA85T10A562S'))->toBeFalse()
        ->and(ItalianFiscalCodeValidator::looksLikeFiscalCode('RSSMRA85T10A562X'))->toBeTrue();
});
