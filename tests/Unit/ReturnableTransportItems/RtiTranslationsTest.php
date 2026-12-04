<?php

declare(strict_types=1);

use Database\Seeders\Translations\EnglishFrontendTranslations;
use Database\Seeders\Translations\RtiTranslations;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;

test('every text exists in the four locales and is not empty', function (): void {
    foreach (RtiTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', $key.' locale '.$index);
        }
    }
});

test('the placeholders are the same in all four locales', function (): void {
    foreach (RtiTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect($sets[1])->toBe($sets[0], $key.' en')->and($sets[2])->toBe($sets[0], $key.' de')->and($sets[3])->toBe($sets[0], $key.' fr');
    }
});

test('the locales resolve and an unknown locale is refused', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(RtiTranslations::all($locale))->not->toBeEmpty();
    }

    expect(fn () => RtiTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('every error code of the module has a text', function (): void {
    $source = '';

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/100_ReturnableTransportItems/src'))) as $file) {
        if ($file->isFile() && $file->getExtension() === 'php') {
            $source .= file_get_contents($file->getPathname());
        }
    }

    preg_match_all("/because\('([A-Z_]+)'/", $source, $matches);
    $keys = array_keys(RtiTranslations::all('en'));

    foreach (array_unique($matches[1]) as $code) {
        if ($code === 'BLOCKED_') {
            continue;
        }

        expect($keys)->toContain('RTI.ERR.'.$code);
    }
});

test('every status that blocks a dispatch has a refusal text', function (): void {
    $keys = array_keys(RtiTranslations::all('it'));

    foreach (UnitStatus::cases() as $status) {
        if ($status->blocksDispatch()) {
            expect($keys)->toContain('RTI.ERR.BLOCKED_'.strtoupper($status->isRetired() ? 'retired' : $status->value));
        }
    }
});

test('every message key used by the controllers is defined', function (): void {
    $source = '';

    foreach (glob(base_path('modules/100_ReturnableTransportItems/src/Http/Controllers/*.php')) as $file) {
        $source .= file_get_contents($file);
    }

    preg_match_all("/message\('([a-z_]+)'\)/", $source, $matches);
    $keys = array_keys(RtiTranslations::all('en'));

    foreach (array_unique($matches[1]) as $message) {
        expect($keys)->toContain('RTI.MSG.'.$message);
    }
});

test('the module texts do not overlap with the keys of the main dictionary', function (): void {
    $main = array_keys(EnglishFrontendTranslations::all());

    foreach (array_keys(RtiTranslations::definitions()) as $key) {
        expect($main)->not->toContain($key);
    }
});
