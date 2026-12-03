<?php

declare(strict_types=1);

use Database\Seeders\Translations\ManufacturingCostingFrontendTranslations;
use Modules\ManufacturingCosting\Domain\Enums\AllocationMethod;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;
use Modules\ManufacturingCosting\Domain\Enums\LedgerStatus;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;
use Modules\ManufacturingCosting\Domain\Enums\RollupStatus;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;
use Modules\ManufacturingCosting\Domain\Services\VarianceCalculator;

const MFC_LOCALES = ['it', 'en', 'de', 'fr'];

test('the four languages define exactly the same UI keys and no empty text', function (): void {
    $reference = array_keys(ManufacturingCostingFrontendTranslations::definitions());

    expect($reference)->not->toBe([]);

    foreach (MFC_LOCALES as $locale) {
        $texts = ManufacturingCostingFrontendTranslations::all($locale);

        expect(array_keys($texts))->toBe($reference)
            ->and(array_filter($texts, static fn (string $text): bool => trim($text) === ''))->toBe([]);
    }
});

test('every entry is a tuple of four texts', function (): void {
    foreach (ManufacturingCostingFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, "Entry {$key} must be [it, en, de, fr]");
    }
});

test('every enumeration value of the module has a UI label in the four languages', function (): void {
    $families = [
        'manufacturing.costing.enum.version_status.' => RollupStatus::class,
        'manufacturing.costing.enum.standard.' => ValuationStandard::class,
        'manufacturing.costing.enum.valuation_method.' => CostValuationMethod::class,
        'manufacturing.costing.enum.ledger_status.' => LedgerStatus::class,
        'manufacturing.costing.enum.entry_type.' => LedgerEntryType::class,
        'manufacturing.costing.enum.allocation_method.' => AllocationMethod::class,
        'manufacturing.costing.enum.product_type.' => ProductType::class,
    ];

    foreach (MFC_LOCALES as $locale) {
        $texts = ManufacturingCostingFrontendTranslations::all($locale);
        $missing = [];

        foreach ($families as $prefix => $enum) {
            foreach ($enum::cases() as $case) {
                if (trim($texts[$prefix.$case->value] ?? '') === '') {
                    $missing[] = $prefix.$case->value;
                }
            }
        }

        foreach (VarianceCalculator::VarianceColumns as $column) {
            if (trim($texts['manufacturing.costing.variance.'.$column] ?? '') === '') {
                $missing[] = 'manufacturing.costing.variance.'.$column;
            }
        }

        expect($missing)->toBe([], "Labels missing in {$locale}");
    }
});

test('the placeholders of a text are the same in every language', function (): void {
    foreach (ManufacturingCostingFrontendTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect(array_unique(array_map('json_encode', $sets)))->toHaveCount(1, "Placeholders differ in {$key}");
    }
});

test('the German texts use the Swiss costing wording and never the sharp s', function (): void {
    $de = ManufacturingCostingFrontendTranslations::all('de');
    $joined = implode(' ', $de);

    foreach (['Herstellkosten', 'Abweichung', 'Standardkosten', 'Fremdbearbeitung', 'kalkulation'] as $term) {
        expect($joined)->toContain($term);
    }

    expect($joined)->not->toContain('ß');
});

test('the statutory acronyms stay untranslated in every language', function (): void {
    foreach (MFC_LOCALES as $locale) {
        $texts = ManufacturingCostingFrontendTranslations::all($locale);

        expect($texts['manufacturing.costing.enum.standard.italian_oic13_tuir'])->toContain('OIC 13')->toContain('TUIR')
            ->and($texts['manufacturing.costing.enum.standard.swiss_co_fer17'])->toContain('CO')->toContain('FER 17')
            ->and($texts['manufacturing.costing.wip.col.wip_balance'])->toContain('WIP');
    }
});

test('no other frontend dictionary defines a key of the module', function (): void {
    $own = realpath(database_path('seeders/Translations/ManufacturingCostingFrontendTranslations.php'));
    $keys = array_keys(ManufacturingCostingFrontendTranslations::definitions());
    $clashes = [];

    $files = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(database_path('seeders'), FilesystemIterator::SKIP_DOTS));

    foreach ($files as $file) {
        if ($file->getExtension() !== 'php' || $file->getRealPath() === $own) {
            continue;
        }

        $source = (string) file_get_contents($file->getRealPath());

        foreach ($keys as $key) {
            if (str_contains($source, "'{$key}'")) {
                $clashes[] = $key.' in '.$file->getFilename();
            }
        }
    }

    expect($clashes)->toBe([]);
});

test('the module dictionaries are served by the frontend translation seeder', function (): void {
    $seeder = (string) file_get_contents(database_path('seeders/FrontendTranslationSeeder.php'));

    expect($seeder)->toContain('ManufacturingCostingFrontendTranslations::all($locale)');
});
