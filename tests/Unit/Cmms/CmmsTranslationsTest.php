<?php

declare(strict_types=1);

use Database\Seeders\Translations\CmmsTranslations;
use Database\Seeders\Translations\CmmsUiTranslations;

/**
 * @return list<string> the contents of every PHP file of the module
 */
function cmmsSources(): array
{
    $sources = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/103_Cmms/src'), FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with((string) $file, '.php')) {
            $sources[] = (string) file_get_contents((string) $file);
        }
    }

    return $sources;
}

it('has every text in the four languages', function (): void {
    foreach (CmmsTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

it('keeps the placeholders of every text in all the languages', function (): void {
    foreach (CmmsTranslations::definitions() as $key => $tuple) {
        $reference = [];
        preg_match_all('/\{(\w+)\}/', $tuple[0], $reference);
        sort($reference[1]);

        foreach ([1, 2, 3] as $index) {
            $found = [];
            preg_match_all('/\{(\w+)\}/', $tuple[$index], $found);
            sort($found[1]);

            expect($found[1])->toBe($reference[1], "{$key} [{$index}]");
        }
    }
});

it('seeds an error for every rule violation of the module', function (): void {
    $errors = CmmsTranslations::errors();
    $codes = [];

    foreach (cmmsSources() as $source) {
        preg_match_all("/CmmsRuleViolation::because\('([A-Z_]+)'/", $source, $matches);
        array_push($codes, ...$matches[1]);
    }

    expect($codes)->not->toBeEmpty();

    foreach (array_unique($codes) as $code) {
        expect($errors)->toHaveKey('CMMS.ERR.'.$code);
    }
});

it('seeds every message the controllers answer with', function (): void {
    $messages = CmmsTranslations::messages();
    $keys = [];

    foreach (cmmsSources() as $source) {
        preg_match_all("/this->message\('([a-z_]+)'\)/", $source, $matches);
        array_push($keys, ...$matches[1]);
    }

    expect($keys)->not->toBeEmpty();

    foreach (array_unique($keys) as $key) {
        expect($messages)->toHaveKey('CMMS.MSG.'.$key);
    }
});

it('seeds the navigation and the screens of the Angular feature', function (): void {
    $ui = CmmsUiTranslations::definitions();

    expect(array_keys($ui))->toContain('NAV.CMMS');
    expect(array_filter(array_keys($ui), static fn (string $key): bool => str_starts_with($key, 'PAGE_TITLE.CMMS')))->not->toBeEmpty();

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(CmmsTranslations::all($locale))->toHaveKey('CMMS.ERR.ASSET_LEVEL_INVALID');
    }
});

it('serves the dictionary to the frontend and the API groups apart', function (): void {
    foreach (CmmsTranslations::definitions() as $key => $_) {
        expect($key)->toMatch('/^(CMMS\.|NAV\.CMMS|PAGE_TITLE\.CMMS)/');
    }
});
