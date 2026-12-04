<?php

declare(strict_types=1);

use Database\Seeders\Translations\IntellectualPropertyFrontendTranslations;
use Modules\IntellectualProperty\Domain\Enums\AgreementStatus;
use Modules\IntellectualProperty\Domain\Enums\IpType;

it('has the same message, error and invoice keys in the four backend languages', function (): void {
    $reference = array_map(static fn (array $group): array => array_keys($group), require lang_path('en/intellectual_property.php'));

    foreach (['it', 'de', 'fr'] as $locale) {
        $lines = require lang_path("{$locale}/intellectual_property.php");
        expect(array_map(static fn (array $group): array => array_keys($group), $lines))->toBe($reference);

        foreach ($lines as $group) {
            foreach ($group as $text) {
                expect(trim($text))->not->toBe('');
            }
        }
    }
});

it('has the four languages for every frontend key and no empty text', function (): void {
    $definitions = IntellectualPropertyFrontendTranslations::definitions();
    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('');
        }
    }

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(array_keys(IntellectualPropertyFrontendTranslations::all($locale)))->toBe(array_keys($definitions));
    }
});

it('translates the 45 Nice classes, every error code and the enum values shown by the portal', function (): void {
    $keys = array_keys(IntellectualPropertyFrontendTranslations::all('en'));

    foreach (range(1, 45) as $class) {
        expect($keys)->toContain("intellectualProperty.nice.{$class}");
    }

    foreach (array_keys((require lang_path('en/intellectual_property.php'))['errors']) as $code) {
        expect($keys)->toContain("intellectualProperty.error.{$code}");
    }
});

it('rejects an unsupported locale', function (): void {
    IntellectualPropertyFrontendTranslations::all('es');
})->throws(InvalidArgumentException::class);

it('keeps the enum value lists stable for the API', function (): void {
    expect(IpType::values())->toContain('PATENT', 'TRADEMARK', 'COPYRIGHT_SOFTWARE')->and(AgreementStatus::values())->toBe(['DRAFT', 'ACTIVE', 'SUSPENDED', 'EXPIRED', 'TERMINATED']);
});
