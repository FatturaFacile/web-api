<?php

declare(strict_types=1);

use Database\Seeders\Translations\FleetFiscalFrontendTranslations;

it('defines every Mod 110 frontend key in all four locales without blanks', function (): void {
    foreach (FleetFiscalFrontendTranslations::definitions() as $key => $values) {
        expect($values)->toHaveCount(4);

        foreach ($values as $value) {
            expect(trim($value))->not->toBe('', "Empty translation for {$key}");
        }
    }
});

it('serves the same key set for it, en, de and fr', function (): void {
    $keys = array_keys(FleetFiscalFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(FleetFiscalFrontendTranslations::all($locale)))->toBe($keys);
    }
});

it('keeps interpolation placeholders identical across locales', function (): void {
    foreach (FleetFiscalFrontendTranslations::definitions() as $key => $values) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z]+\}/', $text, $matches);
            sort($matches[0]);

            return $matches[0];
        }, $values);

        expect($placeholders[1])->toBe($placeholders[0], "{$key} it/en")
            ->and($placeholders[2])->toBe($placeholders[0], "{$key} it/de")
            ->and($placeholders[3])->toBe($placeholders[0], "{$key} it/fr");
    }
});

it('uses the NAV and PAGE_TITLE keys the Fleet routes reference', function (): void {
    $keys = FleetFiscalFrontendTranslations::all('en');

    foreach (['REGISTRY', 'COMPLIANCE', 'EXPENSES', 'FRINGE', 'POOL'] as $page) {
        expect($keys)->toHaveKey("NAV.FLEET_FISCAL_{$page}")->toHaveKey("PAGE_TITLE.FLEET_FISCAL_{$page}");
    }
});
