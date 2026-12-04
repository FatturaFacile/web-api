<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\WmsVlmFrontendTranslations;

it('has the same keys and a text in every locale', function (): void {
    $keys = array_keys(WmsVlmFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(WmsVlmFrontendTranslations::all($locale)))->toBe($keys);
    }

    foreach (WmsVlmFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', "Empty text for {$key}");
        }
    }
});

it('covers the menu entry, the page, the tabs and every label the page uses', function (): void {
    $keys = array_keys(WmsVlmFrontendTranslations::all('en'));

    expect($keys)->toContain('NAV.WMS_VLM', 'PAGE_TITLE.WMS_VLM', 'VLM.PAGE', 'VLM.TAB_DEVICES', 'VLM.TAB_REQUESTS')
        ->and($keys)->toContain('RES.V.modula', 'RES.V.kardex', 'RES.V.haenel', 'RES.V.put_away', 'RES.V.inventory');
});

it('rejects an unsupported locale', function (): void {
    expect(fn () => WmsVlmFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

it('is registered in the frontend translation seeder', function (): void {
    $source = (string) file_get_contents((new ReflectionClass(FrontendTranslationSeeder::class))->getFileName());

    expect($source)->toContain('WmsVlmFrontendTranslations::all($locale)');
});
