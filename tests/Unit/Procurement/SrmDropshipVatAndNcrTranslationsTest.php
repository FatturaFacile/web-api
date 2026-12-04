<?php

declare(strict_types=1);

use Database\Seeders\Translations\SrmDropshipVatAndNcrFrontendTranslations;
use Modules\Procurement\Enums\DropshipVatScheme;
use Modules\Procurement\Services\DropshipVatSchemeResolver;

it('translates every entry in the four locales', function (): void {
    foreach (SrmDropshipVatAndNcrFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    $it = SrmDropshipVatAndNcrFrontendTranslations::all('it');

    foreach (['en', 'de', 'fr'] as $locale) {
        expect(array_keys(SrmDropshipVatAndNcrFrontendTranslations::all($locale)))->toBe(array_keys($it));
    }
});

it('has a label for every VAT scheme and for every annotation key the resolver can return', function (): void {
    $keys = array_keys(SrmDropshipVatAndNcrFrontendTranslations::all('en'));
    $resolver = new DropshipVatSchemeResolver;

    foreach (DropshipVatScheme::cases() as $scheme) {
        expect($keys)->toContain('purchases.dropship.vat.schemes.'.$scheme->value);

        foreach (['IT', 'CH', 'DE'] as $buyer) {
            foreach ($resolver->forScheme($scheme, $buyer, 'DE', 'FR', 'FR')->annotationKeys as $annotation) {
                expect($keys)->toContain($annotation);
            }
        }
    }
});

it('rejects an unsupported locale', function (): void {
    expect(fn () => SrmDropshipVatAndNcrFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});
