<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\CustomsOriginCertificatesFrontendTranslations;

it('has the same keys and a text in every locale', function (): void {
    $keys = array_keys(CustomsOriginCertificatesFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(CustomsOriginCertificatesFrontendTranslations::all($locale)))->toBe($keys);
    }

    foreach (CustomsOriginCertificatesFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', "Empty text for {$key}");
        }
    }
});

it('covers the menu entry, the page, the actions and the certificate values', function (): void {
    $keys = array_keys(CustomsOriginCertificatesFrontendTranslations::all('en'));

    expect($keys)->toContain('NAV.CUSTOMS_ORIGIN_CERTIFICATES', 'CUSTOMS_CERT.PAGE', 'CUSTOMS_CERT.TAB')
        ->and($keys)->toContain('CUSTOMS_CERT.ACTION_NEW', 'CUSTOMS_CERT.ACTION_PDF', 'CUSTOMS_CERT.ACTION_REPLACE', 'CUSTOMS_CERT.ACTION_CANCEL', 'CUSTOMS_CERT.ACTION_ELIGIBILITY')
        ->and($keys)->toContain('RES.V.eur1', 'RES.V.eur_med', 'RES.V.atr');
});

it('rejects an unsupported locale', function (): void {
    expect(fn () => CustomsOriginCertificatesFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

it('is registered in the frontend translation seeder', function (): void {
    $source = (string) file_get_contents((new ReflectionClass(FrontendTranslationSeeder::class))->getFileName());

    expect($source)->toContain('CustomsOriginCertificatesFrontendTranslations::all($locale)');
});
