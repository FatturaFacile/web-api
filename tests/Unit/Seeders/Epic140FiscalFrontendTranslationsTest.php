<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\Epic140FiscalFrontendTranslations;
use Database\Seeders\Translations\FiscalEngineFrontendTranslations;
use Database\Seeders\TranslationSeeder;

test('every epic 140 key is translated in the four locales', function (): void {
    $definitions = Epic140FiscalFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', "Empty translation for {$key}");
        }
    }

    $keys = array_keys($definitions);

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(array_keys(Epic140FiscalFrontendTranslations::all($locale)))->toBe($keys);
    }
});

test('the epic 140 keys do not overlap with the other dictionaries', function (): void {
    $own = array_keys(Epic140FiscalFrontendTranslations::all('en'));

    $others = array_keys((new TranslationSeeder)->dictionary('en'));
    $others = array_merge($others, array_keys(FiscalEngineFrontendTranslations::all('en')));

    expect(array_intersect($own, $others))->toBe([]);

    // Registered in the seeder, so the keys are served by the API
    expect(FrontendTranslationSeeder::dictionary('de'))->toHaveKeys($own);
});
