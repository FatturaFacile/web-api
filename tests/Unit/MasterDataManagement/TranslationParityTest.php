<?php

declare(strict_types=1);

use Database\Seeders\Translations\MasterDataManagementFrontendTranslations;
use Illuminate\Support\Arr;

test('every master data UI string exists in the four locales with the same placeholders', function (): void {
    $definitions = MasterDataManagementFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', "{$key} [{$index}] is empty");
            expect($placeholders[$index])->toBe($placeholders[0], "{$key} [{$index}] changes the placeholders");
        }
    }
});

test('the four locale maps expose the same keys', function (): void {
    $it = MasterDataManagementFrontendTranslations::all('it');

    foreach (['en', 'de', 'fr'] as $locale) {
        expect(array_keys(MasterDataManagementFrontendTranslations::all($locale)))->toBe(array_keys($it));
    }

    expect(fn () => MasterDataManagementFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the master data keys do not overlap with the other frontend dictionaries', function (): void {
    $own = array_keys(MasterDataManagementFrontendTranslations::definitions());

    foreach (glob(__DIR__.'/../../../database/seeders/Translations/*FrontendTranslations.php') ?: [] as $file) {
        $class = 'Database\\Seeders\\Translations\\'.basename($file, '.php');
        if ($class === MasterDataManagementFrontendTranslations::class || ! method_exists($class, 'all')) {
            continue;
        }

        try {
            $other = array_keys($class::all('en'));
        } catch (Throwable) {
            continue;
        }

        expect(array_intersect($own, $other))->toBe([], "keys shared with {$class}");
    }
});

test('the backend language files of the module have the same keys in the four locales', function (): void {
    $keys = static fn (string $locale): array => array_keys(Arr::dot(require lang_path("{$locale}/mdm.php")));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect($keys($locale))->toBe($keys('en'));
    }
});
