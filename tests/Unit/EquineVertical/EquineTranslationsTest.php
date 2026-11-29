<?php

declare(strict_types=1);

use Database\Seeders\Translations\EquineCatalogTranslations;
use Database\Seeders\Translations\EquineUiFrontendTranslations;
use Modules\EquineVertical\Domain\Enums\AdministrationRoute;
use Modules\EquineVertical\Domain\Enums\AiType;
use Modules\EquineVertical\Domain\Enums\BoxStatus;
use Modules\EquineVertical\Domain\Enums\BoxZone;
use Modules\EquineVertical\Domain\Enums\BreedingContractType;
use Modules\EquineVertical\Domain\Enums\ComplianceKey;
use Modules\EquineVertical\Domain\Enums\ComplianceStatus;
use Modules\EquineVertical\Domain\Enums\CryoAction;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Domain\Enums\FarrierServiceType;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Domain\Enums\HospitalizationStatus;
use Modules\EquineVertical\Domain\Enums\InvoiceChannel;
use Modules\EquineVertical\Domain\Enums\LfgStatus;
use Modules\EquineVertical\Domain\Enums\Limb;
use Modules\EquineVertical\Domain\Enums\LotLocation;
use Modules\EquineVertical\Domain\Enums\PassportAuthority;
use Modules\EquineVertical\Domain\Enums\PpeStage;
use Modules\EquineVertical\Domain\Enums\PpeStatus;
use Modules\EquineVertical\Domain\Enums\PpeSuitability;
use Modules\EquineVertical\Domain\Enums\RevChannel;
use Modules\EquineVertical\Domain\Enums\RevStatus;
use Modules\EquineVertical\Domain\Enums\Sex;
use Modules\EquineVertical\Domain\Enums\ShipmentStatus;
use Modules\EquineVertical\Domain\Enums\SubstanceCategory;
use Modules\EquineVertical\Domain\Enums\VisitType;
use Modules\EquineVertical\Domain\Services\PpeProtocol;

const EQ_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        FoodChainStatus::class, PassportAuthority::class, Limb::class, VisitType::class, HospitalizationStatus::class, Sex::class, ComplianceStatus::class, ComplianceKey::class,
        SubstanceCategory::class, AdministrationRoute::class, RevStatus::class, RevChannel::class, LotLocation::class, FarrierServiceType::class, BreedingContractType::class,
        LfgStatus::class, AiType::class, BoxZone::class, BoxStatus::class, ExpenseSource::class, ShipmentStatus::class, PpeStatus::class, PpeSuitability::class, CryoAction::class,
        PpeStage::class, InvoiceChannel::class,
    ];

    foreach (EQ_LOCALES as $locale) {
        $texts = EquineCatalogTranslations::all($locale);
        $missing = [];

        foreach ($enums as $enum) {
            foreach ($enum::values() as $value) {
                if (trim((string) ($texts['EQUINE.V.'.$value] ?? '')) === '') {
                    $missing[] = $enum.'::'.$value;
                }
            }
        }

        expect($missing)->toBe([], "Enum labels missing in {$locale}");
    }
});

test('the catalogues have a text for every substance, flexion test, radiographic projection, grade and PPE stage', function (): void {
    foreach (EQ_LOCALES as $locale) {
        $texts = EquineCatalogTranslations::all($locale);
        $keys = [];

        foreach ((array) config('equine_vertical.substances') as $substance) {
            $keys[] = 'EQUINE.SUBSTANCE.'.$substance['code'];
        }

        foreach ((array) config('equine_vertical.ppe.flexion_tests') as $test) {
            $keys[] = 'EQUINE.PPE.FLEXION.'.$test['code'];
        }

        foreach (app(PpeProtocol::class)->projectionCodes() as $code) {
            $keys[] = 'EQUINE.PPE.PROJECTION.'.$code;
        }

        foreach (range(0, 5) as $grade) {
            $keys[] = 'EQUINE.LAMENESS.'.$grade;
            $keys[] = 'EQUINE.EDEMA.'.$grade;
        }

        foreach (range(1, 5) as $stage) {
            $keys[] = 'EQUINE.PPE.STAGE_'.$stage;
            $keys[] = 'EQUINE.PPE.STAGE_'.$stage.'_DESC';
        }

        foreach ((array) config('equine_vertical.ppe.laryngeal_grades') as $grade) {
            $keys[] = 'EQUINE.V.LARYNGEAL_'.$grade;
        }

        $missing = array_values(array_filter($keys, static fn (string $key): bool => trim((string) ($texts[$key] ?? '')) === ''));

        expect($missing)->toBe([], "Catalogue texts missing in {$locale}");
    }
});

test('every API message and error code has a text for the client in each language', function (): void {
    foreach (EQ_LOCALES as $locale) {
        $lang = require lang_path($locale.'/equine_vertical.php');
        $texts = EquineCatalogTranslations::all($locale);

        foreach (array_keys($lang['messages']) as $code) {
            expect(trim((string) ($texts['EQUINE.MSG.'.$code] ?? '')))->not->toBe('', "{$locale} message {$code}");
        }

        foreach (array_keys($lang['errors']) as $code) {
            expect(trim((string) ($texts['EQUINE.ERR.'.$code] ?? '')))->not->toBe('', "{$locale} error {$code}");
        }
    }
});

test('the backend language files have the same codes and the same placeholders in all languages', function (): void {
    $reference = require lang_path('it/equine_vertical.php');

    foreach (['en', 'de', 'fr'] as $locale) {
        $lang = require lang_path($locale.'/equine_vertical.php');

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

test('the dictionaries have the same keys in all languages and their placeholders survive', function (): void {
    foreach ([EquineCatalogTranslations::class, EquineUiFrontendTranslations::class] as $class) {
        $reference = array_keys($class::all('it'));

        foreach (['en', 'de', 'fr'] as $locale) {
            expect(array_keys($class::all($locale)))->toBe($reference, "{$class} {$locale}");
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
    $ui = array_keys(EquineUiFrontendTranslations::all('en'));
    $catalogue = array_keys(EquineCatalogTranslations::all('en'));

    foreach ($ui as $key) {
        expect(preg_match('/^(EQUINE\.UI\.|NAV\.EQUINE|PAGE_TITLE\.EQUINE)/', $key))->toBe(1, "Unexpected namespace of {$key}");
    }

    expect(array_intersect($ui, $catalogue))->toBe([]);
});

test('the legal acronyms stay untranslated', function (): void {
    foreach (EQ_LOCALES as $locale) {
        $texts = EquineCatalogTranslations::all($locale);

        expect($texts['EQUINE.V.DPA'])->toContain('DPA')
            ->and($texts['EQUINE.V.NON_DPA'])->toContain('DPA')
            ->and($texts['EQUINE.V.PRE_PURCHASE_EXAM_PPE'])->toContain('PPE')
            ->and($texts['EQUINE.V.FEI'])->toBe('FEI');
    }
});
