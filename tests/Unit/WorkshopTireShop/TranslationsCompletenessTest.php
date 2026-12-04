<?php

declare(strict_types=1);

use Illuminate\Support\Arr;

/**
 * @return array<string, string> dotted key => text
 */
function wtsLang(string $locale): array
{
    /** @var array<string, mixed> $lines */
    $lines = require dirname(__DIR__, 3).'/lang/'.$locale.'/workshop_tire_shop.php';

    return array_map(static fn (mixed $text): string => (string) $text, Arr::dot($lines));
}

/**
 * @return list<string> the placeholders (":name") of a text, sorted
 */
function wtsPlaceholders(string $text): array
{
    preg_match_all('/:([a-z_]+)/', $text, $matches);
    $names = array_unique($matches[1]);
    sort($names);

    return array_values($names);
}

test('the four locales of the vertical define exactly the same keys', function (): void {
    $reference = array_keys(wtsLang('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        $keys = array_keys(wtsLang($locale));

        expect(array_values(array_diff($reference, $keys)))->toBe([], "missing in {$locale}")
            ->and(array_values(array_diff($keys, $reference)))->toBe([], "extra in {$locale}");
    }
});

test('every text is filled and uses the same placeholders in every locale', function (): void {
    $english = wtsLang('en');

    foreach (['en', 'it', 'de', 'fr'] as $locale) {
        foreach (wtsLang($locale) as $key => $text) {
            expect(trim($text))->not->toBe('', "{$locale}.{$key} is empty");

            if ($locale !== 'en') {
                expect(wtsPlaceholders($text))->toBe(wtsPlaceholders($english[$key]), "{$locale}.{$key} placeholders differ");
            }
        }
    }
});

test('every enum value, rule and error code the code can emit has a text', function (): void {
    $english = wtsLang('en');
    $root = dirname(__DIR__, 3).'/modules/117_WorkshopTireShop/src';

    foreach (['SeasonType' => 'season', 'RimType' => 'rim', 'TireCategory' => 'tire_category'] as $enum => $group) {
        $class = 'Modules\\WorkshopTireShop\\Domain\\Enums\\'.$enum;

        foreach ($class::cases() as $case) {
            expect($english)->toHaveKey($group.'.'.$case->value);
        }
    }

    // Static keys: every "workshop_tire_shop.<key>" literal of the sources exists.
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator($root, FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (! str_ends_with($file->getFilename(), '.php')) {
            continue;
        }

        preg_match_all("/workshop_tire_shop\\.([a-z_]+(?:\\.[a-z_]+)+)(?=['\"])/", (string) file_get_contents($file->getPathname()), $matches);

        foreach ($matches[1] as $key) {
            expect($english)->toHaveKey($key, $file->getFilename().' uses a missing key');
        }
    }
});
