<?php

declare(strict_types=1);

const MSP_LOCALES = ['en', 'it', 'de', 'fr'];

/**
 * @return array<string, string>
 */
function mspFlatten(array $tree, string $prefix = ''): array
{
    $flat = [];

    foreach ($tree as $key => $value) {
        is_array($value) ? $flat += mspFlatten($value, $prefix.$key.'.') : $flat[$prefix.$key] = (string) $value;
    }

    return $flat;
}

test('the backend dictionary has the same keys and a text in every language', function (): void {
    $reference = mspFlatten(require dirname(__DIR__, 3).'/lang/en/msp_operations.php');

    expect($reference)->not->toBeEmpty();

    foreach (MSP_LOCALES as $locale) {
        $texts = mspFlatten(require dirname(__DIR__, 3)."/lang/{$locale}/msp_operations.php");

        expect(array_keys($texts))->toEqualCanonicalizing(array_keys($reference), "keys of {$locale}");
        expect(array_filter($texts, static fn (string $text): bool => trim($text) === ''))->toBeEmpty();
    }
});

test('every domain error code raised by the module has its text in every language', function (): void {
    $codes = [];
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/95_SoftwareMspOperations/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            preg_match_all("/MspException::because\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $matches);
            $codes = array_merge($codes, $matches[1]);
        }
    }

    expect(array_unique($codes))->not->toBeEmpty();

    foreach (MSP_LOCALES as $locale) {
        $errors = (require dirname(__DIR__, 3)."/lang/{$locale}/msp_operations.php")['errors'];

        foreach (array_unique($codes) as $code) {
            expect($errors)->toHaveKey($code);
        }
    }
});

test('every api message used by the controllers exists in every language', function (): void {
    $keys = [];

    foreach (glob(dirname(__DIR__, 3).'/modules/95_SoftwareMspOperations/src/Http/Controllers/*.php') ?: [] as $file) {
        preg_match_all("/message\('([a-z_]+)'\)/", (string) file_get_contents($file), $matches);
        $keys = array_merge($keys, $matches[1]);
    }

    foreach (MSP_LOCALES as $locale) {
        $messages = (require dirname(__DIR__, 3)."/lang/{$locale}/msp_operations.php")['messages'];

        foreach (array_unique($keys) as $key) {
            expect($messages)->toHaveKey($key);
        }
    }
});
