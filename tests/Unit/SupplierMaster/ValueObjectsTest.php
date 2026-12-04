<?php

declare(strict_types=1);

use Modules\SupplierMaster\Domain\Enums\RatingTier;
use Modules\SupplierMaster\Domain\ValueObjects\CodiceFiscale;
use Modules\SupplierMaster\Domain\ValueObjects\Iban;
use Modules\SupplierMaster\Domain\ValueObjects\PartitaIva;
use Modules\SupplierMaster\Domain\ValueObjects\SwissUid;

test('a Swiss UID is validated by the modulo 11 check digit and keeps the VAT suffix', function (): void {
    $uid = SwissUid::tryFrom('che-123.456.788 mwst');

    expect($uid)->not->toBeNull()
        ->and($uid->number)->toBe('CHE-123.456.788')
        ->and($uid->vatSuffix)->toBe('MWST')
        ->and($uid->withSuffix())->toBe('CHE-123.456.788 MWST')
        ->and($uid->digits())->toBe('123456788')
        ->and(SwissUid::isValid('CHE-100.000.006'))->toBeTrue()
        ->and(SwissUid::isValid('CHE123456788 IVA'))->toBeTrue()
        ->and(SwissUid::isValid('CHE-123.456.789'))->toBeFalse() // wrong check digit
        ->and(SwissUid::isValid('CHE-123.456.788 XYZ'))->toBeFalse()
        ->and(SwissUid::isValid('123.456.788'))->toBeFalse();
});

test('a Swiss IBAN is recognised and a QR-IBAN is told apart by the institution identifier 30000-31999', function (): void {
    $normal = Iban::tryFrom('CH93 0076 2011 6238 5295 7');
    $qr = Iban::tryFrom('CH4431999123000889012');

    expect($normal)->not->toBeNull()
        ->and($normal->isSwiss())->toBeTrue()
        ->and($normal->institutionId())->toBe('00762')
        ->and($normal->isQrIban())->toBeFalse()
        ->and($qr)->not->toBeNull()
        ->and($qr->institutionId())->toBe('31999')
        ->and($qr->isQrIban())->toBeTrue()
        ->and($qr->formatted())->toBe('CH44 3199 9123 0008 8901 2');
});

test('the IBAN checks the length of the country, the mod 97 check and the Italian CIN letter', function (): void {
    expect(Iban::isValid('IT60X0542811101000000123456'))->toBeTrue()
        ->and(Iban::isValid('IT60X0542811101000000123457'))->toBeFalse() // mod 97 fails
        ->and(Iban::isValid('IT60X054281110100000012345'))->toBeFalse() // 26 characters
        ->and(Iban::isValid('CH9300762011623852958'))->toBeFalse()
        ->and(Iban::isValid('not an iban'))->toBeFalse();

    // Same BBAN with a wrong CIN letter but a recomputed IBAN check: the national CIN rule rejects it.
    expect(Iban::isValid('IT64Y0542811101000000123456'))->toBeFalse();
});

test('a partita IVA is checked with the Luhn-style check digit and may carry the IT prefix', function (): void {
    expect(PartitaIva::tryFrom('IT 12345678903')?->value)->toBe('12345678903')
        ->and(PartitaIva::tryFrom('12345678903')?->withCountry())->toBe('IT12345678903')
        ->and(PartitaIva::isValid('12345678904'))->toBeFalse()
        ->and(PartitaIva::isValid('1234567890'))->toBeFalse()
        ->and(PartitaIva::isValid('00000000000'))->toBeFalse();
});

test('a codice fiscale is either a 16 character personal code with the check letter or an 11 digit company number', function (): void {
    expect(CodiceFiscale::isValid('RSSMRA85T10A562S'))->toBeTrue()
        ->and(CodiceFiscale::isValid('rssmra85t10a562s'))->toBeTrue()
        ->and(CodiceFiscale::isValid('RSSMRA85T10A562X'))->toBeFalse()
        ->and(CodiceFiscale::isValid('RSSMRA85T10A562'))->toBeFalse()
        ->and(CodiceFiscale::tryFrom('12345678903')?->isCompany())->toBeTrue()
        ->and(CodiceFiscale::isValid('12345678904'))->toBeFalse();
});

test('the rating tier follows the configured thresholds', function (): void {
    expect(RatingTier::fromScore(95, 90, 75, 60))->toBe(RatingTier::A)
        ->and(RatingTier::fromScore(90, 90, 75, 60))->toBe(RatingTier::A)
        ->and(RatingTier::fromScore(80, 90, 75, 60))->toBe(RatingTier::B)
        ->and(RatingTier::fromScore(60, 90, 75, 60))->toBe(RatingTier::C)
        ->and(RatingTier::fromScore(59.99, 90, 75, 60))->toBe(RatingTier::D);
});
