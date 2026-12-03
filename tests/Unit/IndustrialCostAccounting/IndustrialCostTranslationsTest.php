<?php

declare(strict_types=1);

use Database\Seeders\IndustrialCostDriverSeeder;
use Database\Seeders\Translations\IndustrialCostAccountingFrontendTranslations;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Enums\ActivityType;
use Modules\IndustrialCostAccounting\Domain\Enums\AllocationMethod;
use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterCategory;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverSource;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverType;
use Modules\IndustrialCostAccounting\Domain\Enums\RunStatus;
use Modules\IndustrialCostAccounting\Domain\Enums\WipItemType;

const ICA_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value of the module has a UI label in the four languages', function (): void {
    $families = [
        'ica.category.' => CostCenterCategory::class, 'ica.standard.' => AccountingStandard::class, 'ica.method.' => AllocationMethod::class,
        'ica.status.' => RunStatus::class, 'ica.source.' => DriverSource::class, 'ica.driverType.' => DriverType::class,
        'ica.activity.' => ActivityType::class, 'ica.itemType.' => WipItemType::class,
    ];

    foreach (ICA_LOCALES as $locale) {
        $texts = IndustrialCostAccountingFrontendTranslations::all($locale);
        $missing = [];

        foreach ($families as $prefix => $enum) {
            foreach ($enum::values() as $value) {
                if (trim($texts[$prefix.$value] ?? '') === '') {
                    $missing[] = $prefix.$value;
                }
            }
        }

        expect($missing)->toBe([], "Enumeration labels missing in {$locale}");
    }
});

test('the four languages define exactly the same UI keys and no empty text', function (): void {
    $reference = array_keys(IndustrialCostAccountingFrontendTranslations::definitions());

    foreach (ICA_LOCALES as $locale) {
        $texts = IndustrialCostAccountingFrontendTranslations::all($locale);

        expect(array_keys($texts))->toBe($reference)
            ->and(array_filter($texts, static fn (string $text): bool => trim($text) === ''))->toBe([]);
    }
});

test('the Swiss wording of the German texts uses the BAB terminology', function (): void {
    $de = IndustrialCostAccountingFrontendTranslations::all('de');
    $joined = implode(' ', $de);

    foreach (['Betriebsabrechnungsbogen', 'Herstellkosten', 'Selbstkosten', 'Kalkulatorische Kosten'] as $term) {
        expect($joined)->toContain($term);
    }
});

test('the placeholders of a text are the same in every language', function (): void {
    foreach (IndustrialCostAccountingFrontendTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect(array_unique(array_map('json_encode', $sets)))->toHaveCount(1, "Placeholders differ in {$key}");
    }
});

test('every default driver has a name in the four languages', function (): void {
    foreach (IndustrialCostDriverSeeder::drivers() as $driver) {
        foreach (ICA_LOCALES as $locale) {
            expect(trim(IndustrialCostAccountingFrontendTranslations::all($locale)['ica.driverName.'.$driver['code']] ?? ''))->not->toBe('');
        }
    }
});

test('the backend dictionaries have the same keys in the four languages', function (): void {
    $flatten = static function (array $lines, string $prefix = '') use (&$flatten): array {
        $keys = [];

        foreach ($lines as $key => $value) {
            is_array($value) ? $keys = [...$keys, ...$flatten($value, $prefix.$key.'.')] : $keys[] = $prefix.$key;
        }

        return $keys;
    };

    $reference = $flatten(require lang_path('it/industrial_costing.php'));

    foreach (['en', 'de', 'fr'] as $locale) {
        expect($flatten(require lang_path("{$locale}/industrial_costing.php")))->toBe($reference);
    }
});
