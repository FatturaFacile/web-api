<?php

declare(strict_types=1);

use Database\Seeders\Translations\StatisticalSurveysCatalogTranslations;
use Database\Seeders\Translations\StatisticalSurveysUiFrontendTranslations;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\CheckSeverity;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Domain\Enums\FieldUnit;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\ObligationStatus;
use Modules\StatisticalSurveys\Domain\Enums\Periodicity;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;
use Modules\StatisticalSurveys\Domain\Enums\RoundingRule;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\Services\SurveyPlausibilityValidatorService;

const SS_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        Authority::class, SurveyCode::class, Periodicity::class, ObligationStatus::class, ExportFormat::class, PlausibilityStatus::class, CheckSeverity::class,
        SourceDomain::class, AggregationMethod::class, RoundingRule::class, LineageKind::class, FieldUnit::class,
    ];

    foreach (SS_LOCALES as $locale) {
        $texts = StatisticalSurveysCatalogTranslations::all($locale);

        foreach ($enums as $enum) {
            foreach ($enum::cases() as $case) {
                expect($texts)->toHaveKey($case->labelKey());
                expect(trim($texts[$case->labelKey()]))->not->toBe('');
            }
        }
    }
});

test('every section and field of every survey has a label in the four languages', function (): void {
    $catalog = new SurveyCatalog;

    foreach (SS_LOCALES as $locale) {
        $texts = StatisticalSurveysCatalogTranslations::all($locale);

        foreach (SurveyCode::cases() as $survey) {
            foreach ($catalog->sections($survey) as $section) {
                expect($texts)->toHaveKey('STATSURVEY.SECTION.'.$section);
            }

            foreach ($catalog->fields($survey) as $field) {
                expect($texts)->toHaveKey($field->labelKey());
            }
        }
    }
});

test('every plausibility check has a passed text, a failed text and a hint in the four languages', function (): void {
    $validator = new SurveyPlausibilityValidatorService;
    $catalog = new SurveyCatalog;
    $codes = [];

    foreach (SurveyCode::cases() as $survey) {
        $values = [];

        foreach ($catalog->fields($survey) as $field) {
            $values[$field->field] = 1.0;
        }

        foreach ($validator->validate($survey, $values) as $result) {
            $codes[$result->code] = true;
        }
    }

    expect(array_keys($codes))->toContain('FTE_HOURS', 'LABOR_COST_PER_FTE', 'VALUE_ADDED', 'FIXED_ASSETS_ROLLFORWARD', 'GEO_SPLIT_TURNOVER', 'VACANCY_RATE', 'VACANCY_NEGATIVE', 'NEGATIVE_VALUES');

    foreach (SS_LOCALES as $locale) {
        $texts = StatisticalSurveysCatalogTranslations::all($locale);

        foreach (array_keys($codes) as $code) {
            foreach (['OK', 'FAIL', 'HINT'] as $suffix) {
                expect($texts)->toHaveKey("STATSURVEY.PLAUS.{$code}.{$suffix}");
            }
        }
    }
});

test('the drill-down columns and source formulas are translated', function (): void {
    $texts = StatisticalSurveysCatalogTranslations::all('en');

    foreach (['posting_date', 'voucher', 'account_code', 'employee_number', 'invoice_number', 'order_number', 'asset_number', 'guest', 'receipt_number', 'amount'] as $column) {
        expect($texts)->toHaveKey('STATSURVEY.COL.'.$column);
    }

    foreach (SourceDomain::cases() as $domain) {
        expect($texts)->toHaveKey('STATSURVEY.FORMULA.'.$domain->value);
    }

    expect($texts)->toHaveKey('STATSURVEY.FORMULA.DERIVED');
});

test('the API messages and errors of the language files are part of the dictionary in the four languages', function (): void {
    $reference = require lang_path('it/statistical_surveys.php');

    foreach (SS_LOCALES as $locale) {
        $lang = require lang_path($locale.'/statistical_surveys.php');
        $texts = StatisticalSurveysCatalogTranslations::all($locale);

        expect(array_keys($lang['messages']))->toBe(array_keys($reference['messages']))
            ->and(array_keys($lang['errors']))->toBe(array_keys($reference['errors']));

        foreach ($lang['messages'] as $code => $text) {
            expect($texts['STATSURVEY.MSG.'.$code])->toBe($text);
        }

        foreach ($lang['errors'] as $code => $text) {
            expect($texts['STATSURVEY.ERR.'.$code])->toBe($text);
        }
    }
});

test('the placeholders are the same in every language of a text', function (): void {
    foreach (StatisticalSurveysCatalogTranslations::definitions() as $key => $tuple) {
        $placeholders = static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return array_unique($matches[1]);
        };

        foreach ([1, 2, 3] as $index) {
            expect($placeholders($tuple[$index]))->toBe($placeholders($tuple[0]), $key);
        }
    }
});

test('the UI dictionary has every text in the four languages and does not overlap the catalog', function (): void {
    $catalog = StatisticalSurveysCatalogTranslations::definitions();

    foreach (StatisticalSurveysUiFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4)
            ->and(array_key_exists($key, $catalog))->toBeFalse()
            ->and(preg_match('/^(NAV\.STATSURVEYS|PAGE_TITLE\.STATSURVEYS|STATSURVEY\.UI\.)/', $key))->toBe(1);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('');
        }
    }

    foreach (SS_LOCALES as $locale) {
        expect(StatisticalSurveysUiFrontendTranslations::all($locale))->not->toBeEmpty();
    }
});

test('an unsupported language is refused', function (): void {
    StatisticalSurveysCatalogTranslations::all('xx');
})->throws(InvalidArgumentException::class);
