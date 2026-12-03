<?php

declare(strict_types=1);

use Database\Seeders\Translations\QualityInspectionFrontendTranslations;
use Database\Seeders\Translations\QualityInspectionUiFrontendTranslations;
use Modules\QualityInspection\Domain\Enums\ActionKind;
use Modules\QualityInspection\Domain\Enums\ActionStatus;
use Modules\QualityInspection\Domain\Enums\CheckType;
use Modules\QualityInspection\Domain\Enums\EightDDiscipline;
use Modules\QualityInspection\Domain\Enums\EightDStatus;
use Modules\QualityInspection\Domain\Enums\FishboneCategory;
use Modules\QualityInspection\Domain\Enums\InspectionResult;
use Modules\QualityInspection\Domain\Enums\InspectionStatus;
use Modules\QualityInspection\Domain\Enums\NcrDisposition;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrSource;
use Modules\QualityInspection\Domain\Enums\NcrStatus;
use Modules\QualityInspection\Domain\Enums\SamplingMethod;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Domain\Enums\VerificationOutcome;

test('every enumeration value has a label in the four languages', function (): void {
    $values = collect([
        TriggerStage::values(), SamplingMethod::values(), CheckType::values(), InspectionStatus::values(), InspectionResult::values(),
        NcrSource::values(), NcrSeverity::values(), NcrDisposition::values(), NcrStatus::values(), EightDStatus::values(), ActionKind::values(),
        ActionStatus::values(), FishboneCategory::values(), VerificationOutcome::values(),
    ])->flatten()->unique();

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = QualityInspectionFrontendTranslations::all($locale);

        foreach ($values as $value) {
            expect($texts)->toHaveKey('QI.V.'.$value);
        }

        foreach (EightDDiscipline::values() as $discipline) {
            expect($texts)->toHaveKey('QI.DISCIPLINE.'.$discipline);
        }
    }
});

test('every error code the services raise has a text in the four languages', function (): void {
    $codes = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/103_QualityInspection/src'))) as $file) {
        if ($file->isFile() && $file->getExtension() === 'php') {
            preg_match_all("/because\('([a-z0-9_]+)'/", (string) file_get_contents($file->getPathname()), $matches);
            array_push($codes, ...$matches[1]);
        }
    }

    expect($codes)->not->toBeEmpty();

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = QualityInspectionFrontendTranslations::all($locale);

        foreach (array_unique($codes) as $code) {
            expect($texts)->toHaveKey('QI.ERR.'.$code);
        }
    }
});

test('the navigation, the page titles and the certificate texts exist in the four languages with the same keys', function (): void {
    $reference = array_keys(QualityInspectionFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(QualityInspectionFrontendTranslations::all($locale)))->toBe($reference);
    }

    $texts = QualityInspectionFrontendTranslations::all('de');

    foreach (['NAV.QI_CONTROL_PLANS', 'NAV.QI_COPQ', 'PAGE_TITLE.QI_EIGHT_D', 'QI.PDF.TITLE_31', 'QI.PDF.STATEMENT_21', 'QI.CERT_TYPE.31'] as $key) {
        expect($texts)->toHaveKey($key);
    }

    foreach (QualityInspectionFrontendTranslations::definitions() as $key => $tuple) {
        expect(count(array_filter($tuple, static fn (string $text): bool => trim($text) !== '')))->toBe(4, $key);
    }
});

test('the screen texts have the same keys in the four languages and never repeat a key of the enumeration texts', function (): void {
    $reference = array_keys(QualityInspectionUiFrontendTranslations::all('en'));

    expect($reference)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(QualityInspectionUiFrontendTranslations::all($locale)))->toBe($reference);
    }

    expect(array_intersect($reference, array_keys(QualityInspectionFrontendTranslations::all('en'))))->toBe([]);

    foreach (QualityInspectionUiFrontendTranslations::definitions() as $key => $tuple) {
        expect(count(array_filter($tuple, static fn (string $text): bool => trim($text) !== '')))->toBe(4, $key);
    }
});
