<?php

declare(strict_types=1);

use Database\Seeders\Translations\EamCatalogTranslations;
use Database\Seeders\Translations\EamTranslations;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\CounterSource;
use Modules\IndustrialEam\Domain\Enums\CriticalityClass;
use Modules\IndustrialEam\Domain\Enums\HierarchyLevel;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\SpareHealth;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;
use Modules\IndustrialEam\Domain\Enums\TriggerType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderPriority;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Domain\Strategies\ChSuvaEkAsPrSGMacchineStrategy;
use Modules\IndustrialEam\Domain\Strategies\ItDlgs81AllegatoVIMacchineInailStrategy;

/**
 * @return list<string> the contents of every PHP file of the module
 */
function eamSources(): array
{
    $sources = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/107_IndustrialEam/src'), FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with((string) $file, '.php')) {
            $sources[] = (string) file_get_contents((string) $file);
        }
    }

    return $sources;
}

it('has every text in the four languages', function (): void {
    foreach (EamTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

it('keeps the placeholders of every text in all the languages', function (): void {
    foreach (EamTranslations::definitions() as $key => $tuple) {
        $reference = [];
        preg_match_all('/\{(\w+)\}/', $tuple[0], $reference);
        sort($reference[1]);

        foreach ([1, 2, 3] as $index) {
            $found = [];
            preg_match_all('/\{(\w+)\}/', $tuple[$index], $found);
            sort($found[1]);

            expect($found[1])->toBe($reference[1], $key);
        }
    }
});

it('serves the same keys in every language', function (): void {
    $italian = array_keys(EamTranslations::all('it'));

    foreach (['en', 'de', 'fr'] as $locale) {
        expect(array_keys(EamTranslations::all($locale)))->toBe($italian);
    }
});

it('refuses an unsupported language', function (): void {
    EamTranslations::all('es');
})->throws(InvalidArgumentException::class);

it('defines every business rule violation raised by the module', function (): void {
    $codes = [];

    foreach (eamSources() as $source) {
        preg_match_all("/EamRuleViolation::because\('([a-z_]+)'/", $source, $found);
        $codes = array_merge($codes, $found[1]);
    }

    expect($codes)->not->toBeEmpty();

    $keys = EamTranslations::all('en');

    foreach (array_unique($codes) as $code) {
        expect($keys)->toHaveKey('EAM.ERR.'.$code);
    }
});

it('defines every message and notification key used by the module', function (): void {
    $keys = EamTranslations::all('en');
    $used = [];

    foreach (eamSources() as $source) {
        preg_match_all("/->message\('([a-z_]+)'\)/", $source, $messages);
        preg_match_all("/'(EAM\.NOTIFY\.[A-Z_]+)'/", $source, $notify);
        $used = array_merge($used, array_map(static fn (string $key): string => 'EAM.MSG.'.$key, $messages[1]), $notify[1]);
    }

    expect($used)->not->toBeEmpty();

    foreach (array_unique($used) as $key) {
        expect($keys)->toHaveKey($key);
    }
});

it('labels every value of every enumeration of the catalog', function (): void {
    $keys = EamTranslations::all('en');
    $enums = [
        'ASSET_STATUS' => AssetStatus::values(), 'CRITICALITY' => CriticalityClass::values(), 'HIERARCHY_LEVEL' => HierarchyLevel::values(), 'TRIGGER_TYPE' => TriggerType::values(),
        'MAINTENANCE_TYPE' => MaintenanceType::values(), 'PRIORITY' => WorkOrderPriority::values(), 'WO_STATUS' => WorkOrderStatus::values(), 'JURISDICTION' => Jurisdiction::values(),
        'OUTCOME' => InspectionOutcome::values(), 'TAX_CREDIT' => TaxCreditProgram::values(), 'COUNTER_SOURCE' => CounterSource::values(), 'SPARE_HEALTH' => SpareHealth::values(),
    ];

    foreach ($enums as $name => $values) {
        foreach ($values as $value) {
            expect($keys)->toHaveKey("EAM.ENUM.{$name}.{$value}");
        }
    }
});

it('has a text for every ISO 14224 code and every checklist step of the seeded templates', function (): void {
    $keys = EamCatalogTranslations::definitions();
    $seeder = (string) file_get_contents(database_path('seeders/EamReferenceSeeder.php'));

    preg_match_all("/'((?:EQ|FM|FMC|FCS)-[A-Z]+)'/", $seeder, $codes);
    expect($codes[1])->not->toBeEmpty();

    foreach (array_unique($codes[1]) as $code) {
        expect($keys)->toHaveKey('EAM.FC.'.$code);
    }

    preg_match_all("/\['([A-Z_0-9]+)', Jurisdiction::\w+, '(?:loto|inspection)', (\d+)\]/", $seeder, $templates, PREG_SET_ORDER);
    expect($templates)->toHaveCount(4);

    foreach ($templates as [, $code, $steps]) {
        expect($keys)->toHaveKey("EAM.TPL.{$code}.TITLE");

        for ($step = 1; $step <= (int) $steps; $step++) {
            expect($keys)->toHaveKey("EAM.TPL.{$code}.S{$step}");
        }

        expect($keys)->not->toHaveKey("EAM.TPL.{$code}.S".((int) $steps + 1));
    }
});

it('labels the inspection types and the findings of the register', function (): void {
    $keys = EamTranslations::all('en');
    $strategies = [new ChSuvaEkAsPrSGMacchineStrategy, new ItDlgs81AllegatoVIMacchineInailStrategy];

    foreach ($strategies as $strategy) {
        foreach (array_keys($strategy->statutoryInspections()) as $type) {
            expect($keys)->toHaveKey('EAM.REG.TYPE.'.$type);
        }
    }

    expect($keys)->toHaveKeys(['EAM.REG.FINDING.missing_appraisal', 'EAM.REG.TYPE.safety_inspection', 'EAM.REG.TYPE.maintenance_intervention', 'EAM.REG.DUE_STATUS.overdue', 'EAM.REG.DUE_STATUS.due_soon', 'EAM.REG.DUE_STATUS.ok']);
});
