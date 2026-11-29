<?php

declare(strict_types=1);

use Database\Seeders\Translations\NutritionCatalogTranslations;
use Database\Seeders\Translations\NutritionFoodData;
use Database\Seeders\Translations\NutritionUiFrontendTranslations;
use Modules\NutritionPractice\Domain\Enums\AdherenceStatus;
use Modules\NutritionPractice\Domain\Enums\BillingDocumentKind;
use Modules\NutritionPractice\Domain\Enums\BiologicalSex;
use Modules\NutritionPractice\Domain\Enums\BmiClass;
use Modules\NutritionPractice\Domain\Enums\FoodCategory;
use Modules\NutritionPractice\Domain\Enums\HydrationStatus;
use Modules\NutritionPractice\Domain\Enums\Jurisdiction;
use Modules\NutritionPractice\Domain\Enums\MealSlot;
use Modules\NutritionPractice\Domain\Enums\PackageStatus;
use Modules\NutritionPractice\Domain\Enums\PhysiologicalState;
use Modules\NutritionPractice\Domain\Enums\PlanStatus;
use Modules\NutritionPractice\Domain\Enums\PractitionerCategory;
use Modules\NutritionPractice\Domain\Enums\RecordStatus;
use Modules\NutritionPractice\Domain\Enums\ReminderChannel;
use Modules\NutritionPractice\Domain\Enums\RiskLevel;
use Modules\NutritionPractice\Domain\Enums\ServiceKind;
use Modules\NutritionPractice\Domain\Enums\TransmissionStatus;
use Modules\NutritionPractice\Domain\Enums\VisitType;

const NU_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        'PRACTITIONER_CATEGORY' => PractitionerCategory::class, 'BIOLOGICAL_SEX' => BiologicalSex::class, 'PHYSIOLOGICAL_STATE' => PhysiologicalState::class,
        'RECORD_STATUS' => RecordStatus::class, 'VISIT_TYPE' => VisitType::class, 'MEAL_SLOT' => MealSlot::class, 'PLAN_STATUS' => PlanStatus::class,
        'ADHERENCE_STATUS' => AdherenceStatus::class, 'REMINDER_CHANNEL' => ReminderChannel::class, 'PACKAGE_STATUS' => PackageStatus::class,
        'FOOD_CATEGORY' => FoodCategory::class, 'JURISDICTION' => Jurisdiction::class, 'SERVICE_KIND' => ServiceKind::class,
        'TRANSMISSION_STATUS' => TransmissionStatus::class, 'BMI_CLASS' => BmiClass::class, 'RISK_LEVEL' => RiskLevel::class,
        'HYDRATION_STATUS' => HydrationStatus::class, 'DOC_KIND' => BillingDocumentKind::class,
    ];

    foreach (NU_LOCALES as $locale) {
        $texts = NutritionCatalogTranslations::all($locale);
        $missing = [];

        foreach ($enums as $name => $enum) {
            foreach ($enum::values() as $value) {
                if (trim($texts['NUTRITION.V.'.$name.'.'.$value] ?? '') === '') {
                    $missing[] = $name.'.'.$value;
                }
            }
        }

        expect($missing)->toBe([], "Enumeration labels missing in {$locale}");
    }
});

test('the weekdays, the activity levels, the skinfold sites and the tariff 590 services are labelled', function (): void {
    $keys = [];

    foreach (range(1, 7) as $day) {
        $keys[] = 'NUTRITION.DAY.'.$day;
    }

    foreach (array_keys((array) config('nutrition_practice.clinical.pal_levels')) as $level) {
        $keys[] = 'NUTRITION.PAL.'.$level;
    }

    foreach (['triceps', 'biceps', 'subscapular', 'suprailiac', 'abdominal', 'thigh', 'calf', 'chest', 'midaxillary'] as $site) {
        $keys[] = 'NUTRITION.SKINFOLD.'.$site;
    }

    foreach ((array) config('nutrition_practice.switzerland.tariff_590') as $service) {
        $keys[] = 'NUTRITION.TARIFF.'.$service['label'];
    }

    foreach (NU_LOCALES as $locale) {
        $texts = NutritionCatalogTranslations::all($locale);

        expect(array_values(array_filter($keys, static fn (string $key): bool => trim($texts[$key] ?? '') === '')))->toBe([], "Texts missing in {$locale}");
    }
});

test('every reference food has a name in the four languages and a unique slug', function (): void {
    $slugs = array_map(NutritionFoodData::slug(...), array_keys(NutritionFoodData::foods()));

    expect(array_unique($slugs))->toHaveCount(count($slugs));

    foreach (NU_LOCALES as $locale) {
        $texts = NutritionCatalogTranslations::all($locale);

        foreach ($slugs as $slug) {
            expect(trim($texts['NUTRITION.FOOD.'.$slug] ?? ''))->not->toBe('', "NUTRITION.FOOD.{$slug} in {$locale}");
        }
    }

    foreach (NutritionFoodData::foods() as $name => $food) {
        expect(FoodCategory::tryFrom($food[0]))->not->toBeNull("Category of {$name}")->and($food[1])->toBeGreaterThanOrEqual(0.0);
    }
});

test('the report headings used by the PDF exist in the four languages', function (): void {
    $view = (string) file_get_contents(dirname(__DIR__, 3).'/modules/94_NutritionPractice/resources/views/report.blade.php');
    preg_match_all("/\\\$t\('([A-Z_]+)'\)/", $view, $used);
    preg_match_all("/\['([A-Z_]+)', '[a-z_]+', \d\]/", $view, $rows);
    $keys = array_unique([...$used[1], ...$rows[1]]);

    expect($keys)->not->toBeEmpty();

    foreach (NU_LOCALES as $locale) {
        $texts = NutritionCatalogTranslations::all($locale);

        expect(array_values(array_filter($keys, static fn (string $key): bool => trim($texts['NUTRITION.REPORT.'.$key] ?? '') === '')))->toBe([], "Report headings missing in {$locale}");
    }
});

test('the API messages and errors are part of the dictionary with the placeholders of the clients', function (): void {
    foreach (NU_LOCALES as $locale) {
        $texts = NutritionCatalogTranslations::all($locale);

        expect($texts)->toHaveKey('NUTRITION.MSG.invoice_created')->toHaveKey('NUTRITION.ERR.package_exhausted')->and($texts['NUTRITION.ERR.tariff_code_unknown'])->toContain('{code}')->not->toContain(':code');
    }
});

test('the interface texts exist in the four languages for every key', function (): void {
    $definitions = NutritionUiFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    // The two catalogue files never define the same key.
    expect(array_intersect_key($definitions, NutritionCatalogTranslations::definitions()))->toBe([]);
});
