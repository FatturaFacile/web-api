<?php

declare(strict_types=1);

use Database\Seeders\Translations\ElectronicsRepairFrontendTranslations;

/**
 * @return array<string, mixed>
 */
function erepairLang(string $locale): array
{
    /** @var array<string, mixed> $lang */
    $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/erepair.php';

    return $lang;
}

/**
 * @param  array<string, mixed>  $lang
 * @return array<string, string>
 */
function erepairFlatten(array $lang, string $prefix = ''): array
{
    $flat = [];

    foreach ($lang as $key => $value) {
        if (is_array($value)) {
            $flat += erepairFlatten($value, $prefix.$key.'.');
        } else {
            $flat[$prefix.$key] = (string) $value;
        }
    }

    return $flat;
}

/**
 * @return list<string>
 */
function erepairPlaceholders(string $text): array
{
    preg_match_all('/(?::|\{)([a-z_]+)/i', $text, $matches);
    $names = array_values(array_unique($matches[1]));
    sort($names);

    return $names;
}

test('the backend dictionary has the same keys and placeholders in the four languages', function (): void {
    $reference = erepairFlatten(erepairLang('en'));
    expect($reference)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        $flat = erepairFlatten(erepairLang($locale));
        expect(array_keys($flat))->toEqualCanonicalizing(array_keys($reference));

        foreach ($flat as $key => $text) {
            expect(trim($text))->not->toBe('', $locale.' '.$key);
            expect(erepairPlaceholders($text))->toBe(erepairPlaceholders($reference[$key]), $locale.' '.$key);
        }
    }
});

test('every error code raised by the module has a message in each language', function (): void {
    $codes = [];
    $root = dirname(__DIR__, 3).'/modules/92_ElectronicsRepair/src';

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator($root, FilesystemIterator::SKIP_DOTS)) as $file) {
        if ($file->isFile() && $file->getExtension() === 'php') {
            preg_match_all('/RepairException::because\(\s*\'([a-z_]+)\'/', (string) file_get_contents($file->getPathname()), $matches);
            $codes = array_merge($codes, $matches[1]);
        }
    }

    expect(array_unique($codes))->not->toBeEmpty();

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $errors = erepairLang($locale)['errors'];

        foreach (array_unique($codes) as $code) {
            expect($errors)->toHaveKey($code);
        }
    }
});

test('every frontend text is seeded in the four languages with the same placeholders', function (): void {
    $definitions = ElectronicsRepairFrontendTranslations::definitions();
    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $texts) {
        expect($texts)->toHaveCount(4);

        foreach ($texts as $index => $text) {
            expect(trim($text))->not->toBe('', $key.' #'.$index);
            expect(erepairPlaceholders($text))->toBe(erepairPlaceholders($texts[1]), $key.' #'.$index);
        }
    }
});
