<?php

declare(strict_types=1);

use Database\Seeders\Translations\PoolWellnessCatalogTranslations;
use Database\Seeders\Translations\PoolWellnessUiFrontendTranslations;
use Modules\PoolWellness\Domain\Enums\AssetType;
use Modules\PoolWellness\Domain\Enums\BillingStatus;
use Modules\PoolWellness\Domain\Enums\CalculationMode;
use Modules\PoolWellness\Domain\Enums\CampaignType;
use Modules\PoolWellness\Domain\Enums\ChecklistStep;
use Modules\PoolWellness\Domain\Enums\ChemicalCode;
use Modules\PoolWellness\Domain\Enums\CirculationType;
use Modules\PoolWellness\Domain\Enums\ComplianceStatus;
use Modules\PoolWellness\Domain\Enums\ContractStatus;
use Modules\PoolWellness\Domain\Enums\ContractTier;
use Modules\PoolWellness\Domain\Enums\ContractType;
use Modules\PoolWellness\Domain\Enums\CorrectiveAction;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\DosingTarget;
use Modules\PoolWellness\Domain\Enums\FilterMedia;
use Modules\PoolWellness\Domain\Enums\InstallationType;
use Modules\PoolWellness\Domain\Enums\InvoiceChannel;
use Modules\PoolWellness\Domain\Enums\LiningType;
use Modules\PoolWellness\Domain\Enums\PhotoKind;
use Modules\PoolWellness\Domain\Enums\ReadingParameter;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Domain\Enums\RegisterEntryType;
use Modules\PoolWellness\Domain\Enums\SpaFeature;
use Modules\PoolWellness\Domain\Enums\StandardProfile;
use Modules\PoolWellness\Domain\Enums\VisitFrequency;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Enums\VisitType;
use Modules\PoolWellness\Domain\Enums\WaterBalanceState;

const POOL_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value that is shown has a label in the four languages', function (): void {
    $enums = [
        InstallationType::class, LiningType::class, CirculationType::class, FilterMedia::class, DisinfectionSystem::class, StandardProfile::class, SpaFeature::class,
        AssetType::class, ContractType::class, ContractTier::class, ContractStatus::class, VisitFrequency::class, VisitType::class, VisitStatus::class,
        WaterBalanceState::class, ComplianceStatus::class, ReadingSource::class, RegisterEntryType::class, DosingTarget::class, CalculationMode::class,
        PhotoKind::class, BillingStatus::class, CampaignType::class, InvoiceChannel::class,
    ];

    foreach (POOL_LOCALES as $locale) {
        $texts = PoolWellnessCatalogTranslations::all($locale);
        $missing = [];

        foreach ($enums as $enum) {
            foreach ($enum::values() as $value) {
                if (trim((string) ($texts['POOL.V.'.$value] ?? '')) === '') {
                    $missing[] = $enum.'::'.$value;
                }
            }
        }

        expect($missing)->toBe([], "Enum labels missing in {$locale}");
    }
});

test('the parameters, chemicals, checklist steps, corrective actions, dosing instructions and skip reasons have a text', function (): void {
    foreach (POOL_LOCALES as $locale) {
        $texts = PoolWellnessCatalogTranslations::all($locale);
        $keys = [];

        foreach (ReadingParameter::values() as $value) {
            $keys[] = 'POOL.PARAM.'.$value;
        }

        foreach (ChemicalCode::values() as $value) {
            $keys[] = 'POOL.CHEM.'.$value;
        }

        foreach (ChecklistStep::values() as $value) {
            $keys[] = 'POOL.STEP.'.$value;
        }

        foreach (CorrectiveAction::values() as $value) {
            $keys[] = 'POOL.ACTION.'.$value;
        }

        foreach (DosingTarget::values() as $value) {
            $keys[] = 'POOL.DOSE.'.$value;
        }

        foreach (['NO_ACTIVE_CONTRACT', 'ALREADY_SCHEDULED', 'CONTRACT_EXCLUDES_VISIT', 'WINDOW_TOO_SHORT'] as $code) {
            $keys[] = 'POOL.SKIP.'.$code;
        }

        foreach (['G', 'ML', 'KG', 'L', 'PCS', 'IT', 'CH', 'CRITICAL'] as $code) {
            $keys[] = 'POOL.V.'.$code;
        }

        foreach (['kg', 'g', 'l', 'ml'] as $unit) {
            $keys[] = 'POOL.V.UNIT_'.strtoupper($unit);
        }

        $missing = array_values(array_filter($keys, static fn (string $key): bool => trim((string) ($texts[$key] ?? '')) === ''));

        expect($missing)->toBe([], "Catalogue texts missing in {$locale}");
    }
});

test('every text the module reads from the dictionary exists in the four languages', function (): void {
    $keys = [];
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/93_PoolWellness/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (preg_match_all("/'(POOL\.(?:REPORT|ERR|MSG|SKIP)\.[A-Z0-9_]+)'/", (string) file_get_contents($file->getPathname()), $matches)) {
            array_push($keys, ...$matches[1]);
        }
    }

    expect($keys)->not->toBeEmpty();

    foreach (POOL_LOCALES as $locale) {
        $texts = PoolWellnessCatalogTranslations::all($locale);

        foreach (array_unique($keys) as $key) {
            expect(trim((string) ($texts[$key] ?? '')))->not->toBe('', "{$locale} {$key}");
        }
    }
});

test('the corrective actions use only the placeholders their parameters provide', function (): void {
    $params = [
        'BREAKPOINT_CHLORINATION' => ['combined', 'target_free'],
        'PARTIAL_WATER_DILUTION' => ['cyanuric_acid', 'limit', 'percent'],
        'ADJUST_PH_DOWN' => ['ph', 'target'],
        'ADJUST_PH_UP' => ['ph', 'target'],
        'RAISE_FREE_CHLORINE' => ['free_chlorine', 'target'],
        'WAIT_FREE_CHLORINE_DROP' => ['free_chlorine', 'max'],
        'RAISE_TAC' => ['tac', 'target'],
        'RAISE_CALCIUM' => ['calcium', 'target'],
        'DILUTE_FOR_CALCIUM' => ['calcium', 'max'],
        'CHECK_REDOX_PROBE' => ['redox', 'min'],
        'CHECK_SALINITY' => ['salinity'],
        'CHECK_TEMPERATURE' => ['temperature', 'max'],
    ];

    foreach (POOL_LOCALES as $locale) {
        $texts = PoolWellnessCatalogTranslations::all($locale);

        foreach (CorrectiveAction::values() as $code) {
            preg_match_all('/\{([a-z_]+)\}/', $texts['POOL.ACTION.'.$code], $found);

            expect($found[1])->toEqualCanonicalizing($params[$code] ?? [], "{$locale} {$code}");
        }

        foreach (DosingTarget::values() as $target) {
            preg_match_all('/\{([a-z_]+)\}/', $texts['POOL.DOSE.'.$target], $found);

            expect($found[1])->toContain('amount', 'unit', 'product', 'volume');
        }
    }
});

test('every API message and error code has a text for the client in each language', function (): void {
    foreach (POOL_LOCALES as $locale) {
        $lang = require lang_path($locale.'/pool_wellness.php');
        $texts = PoolWellnessCatalogTranslations::all($locale);

        foreach (array_keys($lang['messages']) as $code) {
            expect(trim((string) ($texts['POOL.MSG.'.$code] ?? '')))->not->toBe('', "{$locale} message {$code}");
        }

        foreach (array_keys($lang['errors']) as $code) {
            expect(trim((string) ($texts['POOL.ERR.'.$code] ?? '')))->not->toBe('', "{$locale} error {$code}");
        }
    }
});

test('every code of the domain errors is declared in the language files', function (): void {
    $codes = [];
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/93_PoolWellness/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (preg_match_all("/PoolWellnessException::because\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $matches)) {
            array_push($codes, ...$matches[1]);
        }
    }

    $lang = require lang_path('en/pool_wellness.php');

    expect(array_values(array_diff(array_unique($codes), array_keys($lang['errors']))))->toBe([]);
});

test('the backend language files have the same codes and the same placeholders in all languages', function (): void {
    $reference = require lang_path('it/pool_wellness.php');

    foreach (['en', 'de', 'fr'] as $locale) {
        $lang = require lang_path($locale.'/pool_wellness.php');

        foreach (['messages', 'errors'] as $group) {
            expect(array_keys($lang[$group]))->toBe(array_keys($reference[$group]), "{$locale} {$group}");

            foreach ($reference[$group] as $code => $text) {
                preg_match_all('/:[a-z_]+/', $text, $expected);
                preg_match_all('/:[a-z_]+/', $lang[$group][$code], $actual);
                expect($actual[0])->toEqualCanonicalizing($expected[0], "{$locale} {$group}.{$code} placeholders");
            }
        }
    }
});

test('the dictionaries have the same keys in all languages, no empty text, and their placeholders survive', function (): void {
    foreach ([PoolWellnessCatalogTranslations::class, PoolWellnessUiFrontendTranslations::class] as $class) {
        $reference = array_keys($class::all('it'));

        foreach (['en', 'de', 'fr'] as $locale) {
            expect(array_keys($class::all($locale)))->toBe($reference, "{$class} {$locale}");
        }

        foreach (POOL_LOCALES as $locale) {
            $empty = array_keys(array_filter($class::all($locale), static fn (string $text): bool => trim($text) === ''));

            expect($empty)->toBe([], "{$class} {$locale} has empty texts");
        }

        foreach ($class::definitions() as $key => $tuple) {
            preg_match_all('/\{[a-zA-Z_]+\}/', $tuple[0], $expected);

            foreach ([1, 2, 3] as $index) {
                preg_match_all('/\{[a-zA-Z_]+\}/', $tuple[$index], $actual);
                expect($actual[0])->toEqualCanonicalizing($expected[0], "{$class} {$key} placeholders");
            }
        }
    }
});

test('the interface dictionary uses only its own namespaces and keeps clear of the catalogue keys', function (): void {
    $ui = array_keys(PoolWellnessUiFrontendTranslations::all('en'));
    $catalogue = array_keys(PoolWellnessCatalogTranslations::all('en'));

    foreach ($ui as $key) {
        expect(preg_match('/^(POOL\.UI\.|NAV\.POOL_WELLNESS|PAGE_TITLE\.POOL_WELLNESS)/', $key))->toBe(1, "Unexpected namespace of {$key}");
    }

    expect(array_intersect($ui, $catalogue))->toBe([]);
});

test('the legal acronyms and the electronic invoicing names stay untranslated', function (): void {
    foreach (POOL_LOCALES as $locale) {
        $texts = PoolWellnessCatalogTranslations::all($locale);

        expect($texts['POOL.V.UNI_10637_CLASS_A'])->toContain('UNI 10637')
            ->and($texts['POOL.V.UNI_10637_CLASS_B'])->toContain('UNI 10637')
            ->and($texts['POOL.V.UNI_10637_CLASS_C'])->toContain('UNI 10637')
            ->and($texts['POOL.V.SIA_385_9'])->toContain('SIA 385/9')
            ->and($texts['POOL.V.FATTURAPA'])->toContain('FatturaPA')
            ->and($texts['POOL.V.QR_BILL'])->toContain('QR')
            ->and($texts['POOL.PARAM.total_alkalinity_tac_mg_l'])->toContain('TAC')
            ->and($texts['POOL.PARAM.calcium_hardness_th_mg_l'])->toContain('TH')
            ->and($texts['POOL.PARAM.redox_potential_mv'])->toContain('ORP')
            ->and($texts['POOL.REPORT.LSI'])->toContain('LSI');
    }
});

test('the validation attributes name every field of the form requests of the vertical in the four languages', function (): void {
    $fields = [];

    foreach (glob(dirname(__DIR__, 3).'/modules/93_PoolWellness/src/Http/Requests/*Request.php') ?: [] as $path) {
        if (preg_match('/function rules\(\)[^{]*\{(.*?)\n    \}/s', (string) file_get_contents($path), $body)) {
            preg_match_all("/^\s*'([A-Za-z0-9_.*]+)'\s*=>/m", $body[1], $keys);

            foreach ($keys[1] as $key) {
                $leaf = substr($key, (int) strrpos('.'.$key, '.'));

                if ($leaf !== '*') {
                    $fields[$leaf] = true;
                }
            }
        }
    }

    foreach (POOL_LOCALES as $locale) {
        $attributes = require lang_path($locale.'/validation_attributes.php');
        $missing = array_values(array_filter(array_keys($fields), static fn (string $field): bool => trim((string) ($attributes[$field] ?? '')) === ''));

        expect($missing)->toBe([], "Validation attributes missing in {$locale}");
    }
});
