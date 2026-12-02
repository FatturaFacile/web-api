<?php

declare(strict_types=1);

use Database\Seeders\Translations\MultiBranchTranslations;
use Database\Seeders\Translations\MultiBranchUiTranslations;

/** Every PHP file of the module (sources only). */
function mbModuleSources(): string
{
    $source = '';
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/99_MultiBranch/src'), FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            $source .= (string) file_get_contents($file->getPathname())."\n";
        }
    }

    return $source;
}

test('every text exists in the four locales and is not empty', function (): void {
    foreach (MultiBranchTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', $key.' locale '.$index);
        }
    }
});

test('the placeholders are the same in all four locales', function (): void {
    foreach (MultiBranchTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect($sets[1])->toBe($sets[0], $key)->and($sets[2])->toBe($sets[0], $key)->and($sets[3])->toBe($sets[0], $key);
    }
});

test('the dictionary resolves each locale and rejects an unknown one', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(MultiBranchTranslations::all($locale))->toHaveKey('BRANCH.ERR.chronological_order_violated');
    }

    expect(fn () => MultiBranchTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the screens dictionary is part of the module dictionary and is not translated by copy', function (): void {
    expect(array_diff_key(MultiBranchUiTranslations::definitions(), MultiBranchTranslations::definitions()))->toBe([]);

    $untranslated = 0;

    foreach (MultiBranchUiTranslations::definitions() as $tuple) {
        // A text that is the same in the four languages is allowed only for short labels and acronyms.
        if (count(array_unique($tuple)) === 1 && mb_strlen($tuple[0]) > 24) {
            $untranslated++;
        }
    }

    expect($untranslated)->toBe(0);
});

test('every error code raised by the module has a text', function (): void {
    $source = mbModuleSources();
    $keys = array_keys(MultiBranchTranslations::definitions());

    preg_match_all("/because\('([a-z0-9_]+)'/", $source, $raised);
    preg_match_all("/'code' => '([a-z0-9_]+)'/", $source, $issues);
    preg_match_all("/BRANCH\.ERR\.([a-z0-9_]+)/", $source, $direct);

    $codes = array_unique(array_merge($raised[1], $issues[1], $direct[1]));

    expect($codes)->not->toBeEmpty();

    foreach ($codes as $code) {
        if ($code === 'code') {
            continue;
        }

        expect($keys)->toContain('BRANCH.ERR.'.$code);
    }
});

test('every API message used by the controllers has a text', function (): void {
    $keys = array_keys(MultiBranchTranslations::definitions());

    preg_match_all("/message\('([a-z_]+)'\)/", mbModuleSources(), $messages);

    foreach (array_unique($messages[1]) as $message) {
        expect($keys)->toContain('BRANCH.MSG.'.$message);
    }
});

test('the navigation and page title keys of the screens are served by the dictionary', function (): void {
    $keys = array_keys(MultiBranchTranslations::all('en'));
    $navigation = array_filter($keys, static fn (string $key): bool => str_starts_with($key, 'NAV.MULTI_BRANCH'));
    $titles = array_filter($keys, static fn (string $key): bool => str_starts_with($key, 'PAGE_TITLE.MULTI_BRANCH'));

    expect($navigation)->not->toBeEmpty()->and($titles)->not->toBeEmpty();
});
