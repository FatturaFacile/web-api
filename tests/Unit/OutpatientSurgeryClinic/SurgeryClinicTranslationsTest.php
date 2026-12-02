<?php

declare(strict_types=1);

use Database\Seeders\Translations\SurgeryClinicCatalogTranslations;
use Database\Seeders\Translations\SurgeryClinicReferenceData;
use Database\Seeders\Translations\SurgeryClinicUiFrontendTranslations;
use Modules\OutpatientSurgeryClinic\Domain\Enums\CareSetting;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ClaimStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\DrugRoute;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRuleType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FlowType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\RoomType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\StaffRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\TariffSystem;

const SC_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        'ROOM_TYPE' => RoomType::class, 'STAFF_ROLE' => StaffRole::class, 'KIT_STATUS' => KitStatus::class, 'PROCEDURE_STATUS' => ProcedureStatus::class,
        'CHECKLIST_PHASE' => ChecklistPhase::class, 'CHECKLIST_STATUS' => ChecklistStatus::class, 'TARIFF_SYSTEM' => TariffSystem::class, 'CARE_SETTING' => CareSetting::class,
        'PAYER_TYPE' => PayerType::class, 'CLAIM_STATUS' => ClaimStatus::class, 'FLOW_TYPE' => FlowType::class, 'JURISDICTION' => Jurisdiction::class,
        'FEE_ROLE' => FeeRole::class, 'FEE_RULE_TYPE' => FeeRuleType::class, 'FEE_STATUS' => FeeStatus::class, 'DRUG_ROUTE' => DrugRoute::class,
    ];

    foreach (SC_LOCALES as $locale) {
        $texts = SurgeryClinicCatalogTranslations::all($locale);
        $missing = [];

        foreach ($enums as $name => $enum) {
            foreach ($enum::values() as $value) {
                if (trim($texts['SURGERY.V.'.$name.'.'.$value] ?? '') === '') {
                    $missing[] = $name.'.'.$value;
                }
            }
        }

        expect($missing)->toBe([], "Enumeration labels missing in {$locale}");
    }
});

test('every WHO checklist item, board block kind and sample tariff code is labelled in the four languages', function (): void {
    foreach (SC_LOCALES as $locale) {
        $texts = SurgeryClinicCatalogTranslations::all($locale);

        foreach (SurgeryClinicReferenceData::checklistItems() as $phase => $items) {
            foreach (array_keys($items) as $item) {
                expect(trim($texts['SURGERY.CHECKLIST.'.$phase.'.'.$item] ?? ''))->not->toBe('', "{$phase}.{$item} in {$locale}");
            }
        }

        foreach (['prep', 'surgery', 'turnover', 'sanitization', 'recovery'] as $kind) {
            expect(trim($texts['SURGERY.BLOCK.'.$kind] ?? ''))->not->toBe('', "block {$kind} in {$locale}");
        }

        foreach (SurgeryClinicReferenceData::tariffs() as [$system, $code]) {
            expect(trim($texts[SurgeryClinicReferenceData::tariffKey($system, $code)] ?? ''))->not->toBe('', "{$system} {$code} in {$locale}");
        }
    }
});

test('the three WHO phases have the mandatory items of the WHO checklist', function (): void {
    $items = SurgeryClinicReferenceData::checklistItems();

    expect(array_keys($items))->toBe(['sign_in', 'time_out', 'sign_out']);

    foreach ($items as $phase => $phaseItems) {
        expect(array_filter($phaseItems, static fn (array $item): bool => $item[0]))->not->toBeEmpty("{$phase} has no mandatory item");
    }

    expect($items['sign_out'])->toHaveKey('counts_complete')->and($items['sign_out']['counts_complete'][0])->toBeTrue();
});

test('the API messages and errors exist in the four languages with the same placeholders', function (): void {
    $dictionaries = [];

    foreach (SC_LOCALES as $locale) {
        /** @var array{messages: array<string, string>, errors: array<string, string>} $lang */
        $lang = require lang_path($locale.'/outpatient_surgery_clinic.php');
        $dictionaries[$locale] = $lang;
    }

    foreach (['messages', 'errors'] as $group) {
        foreach ($dictionaries['en'][$group] as $code => $text) {
            preg_match_all('/:([a-z_]+)/', $text, $reference);

            foreach (SC_LOCALES as $locale) {
                expect($dictionaries[$locale][$group])->toHaveKey($code);
                preg_match_all('/:([a-z_]+)/', $dictionaries[$locale][$group][$code], $found);
                expect($found[1])->toEqualCanonicalizing($reference[1], "placeholders of {$group}.{$code} in {$locale}");
            }
        }
    }
});

test('every error code thrown by the module has a text', function (): void {
    $codes = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/95_OutpatientSurgeryClinic/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            preg_match_all("/ClinicException::because\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $matches);
            array_push($codes, ...$matches[1]);
        }
    }

    /** @var array{messages: array<string, string>, errors: array<string, string>} $en */
    $en = require lang_path('en/outpatient_surgery_clinic.php');

    expect(array_values(array_diff(array_unique($codes), array_keys($en['errors']))))->toBe([]);
});

test('the interface texts exist in the four languages and carry the SURGERY prefix', function (): void {
    $definitions = SurgeryClinicUiFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect(count($tuple))->toBe(4, $key)
            ->and(str_contains($key, 'SURGERY'))->toBeTrue($key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    // The two catalogue files never define the same key.
    expect(array_intersect_key($definitions, SurgeryClinicCatalogTranslations::definitions()))->toBe([]);
});
