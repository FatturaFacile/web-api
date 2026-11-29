<?php

declare(strict_types=1);

use Modules\NutritionPractice\Domain\Enums\BiologicalSex;
use Modules\NutritionPractice\Domain\Enums\BmiClass;
use Modules\NutritionPractice\Domain\Enums\HydrationStatus;
use Modules\NutritionPractice\Domain\Enums\RiskLevel;
use Modules\NutritionPractice\Domain\Enums\ServiceKind;
use Modules\NutritionPractice\Domain\Services\AnthropometryCalculator;
use Modules\NutritionPractice\Domain\Services\MealPlanMath;
use Modules\NutritionPractice\Domain\Services\MeasurementDerivation;
use Modules\NutritionPractice\Domain\Services\NutritionBillingCalculator;
use Modules\NutritionPractice\Domain\Services\SwissMedicalInvoiceXml;
use Modules\NutritionPractice\Domain\Services\TrendChartSvg;

const NU_ECW = ['balanced_from' => 0.36, 'borderline_from' => 0.39, 'excess_from' => 0.40];
const NU_STAMP = ['threshold_cents' => 7747, 'amount_cents' => 200];

test('the BMI follows the WHO classes at the class boundaries', function (): void {
    $calculator = new AnthropometryCalculator;

    expect($calculator->bmi(70, 175))->toBe(22.86)->and($calculator->bmi(0, 175))->toBeNull()->and($calculator->bmi(70, 0))->toBeNull();

    foreach ([[18.49, BmiClass::UNDERWEIGHT], [18.5, BmiClass::NORMAL], [24.99, BmiClass::NORMAL], [25.0, BmiClass::OVERWEIGHT], [30.0, BmiClass::OBESE_I], [35.0, BmiClass::OBESE_II], [40.0, BmiClass::OBESE_III]] as [$bmi, $class]) {
        expect($calculator->bmiClass($bmi))->toBe($class);
    }
});

test('the waist ratios have sex specific risk thresholds', function (): void {
    $calculator = new AnthropometryCalculator;

    expect($calculator->whr(90, 100))->toBe(0.9)->and($calculator->whr(0, 100))->toBeNull()
        ->and($calculator->whrRisk(0.89, BiologicalSex::MALE))->toBe(RiskLevel::LOW)
        ->and($calculator->whrRisk(0.95, BiologicalSex::MALE))->toBe(RiskLevel::MODERATE)
        ->and($calculator->whrRisk(1.0, BiologicalSex::MALE))->toBe(RiskLevel::HIGH)
        ->and($calculator->whrRisk(0.84, BiologicalSex::FEMALE))->toBe(RiskLevel::MODERATE)
        ->and($calculator->whrRisk(0.85, BiologicalSex::FEMALE))->toBe(RiskLevel::HIGH)
        ->and($calculator->whtr(82, 175))->toBe(0.469)
        ->and($calculator->whtrRisk(0.49))->toBe(RiskLevel::LOW)
        ->and($calculator->whtrRisk(0.5))->toBe(RiskLevel::MODERATE)
        ->and($calculator->whtrRisk(0.6))->toBe(RiskLevel::HIGH);
});

test('the three resting metabolic rate equations and the TDEE', function (): void {
    $calculator = new AnthropometryCalculator;

    expect($calculator->bmrMifflinStJeor(70, 175, 30, BiologicalSex::MALE))->toBe(1649)
        ->and($calculator->bmrMifflinStJeor(60, 165, 30, BiologicalSex::FEMALE))->toBe(1320)
        ->and($calculator->bmrHarrisBenedict(70, 175, 30, BiologicalSex::MALE))->toBe(1696)
        ->and($calculator->bmrHarrisBenedict(60, 165, 30, BiologicalSex::FEMALE))->toBe(1384)
        ->and($calculator->bmrKatchMcArdle(60))->toBe(1666)
        ->and($calculator->tdee(1650, 1.55))->toBe(2558);
});

test('the skinfold equations give the body density and the body fat of the references', function (): void {
    $calculator = new AnthropometryCalculator;
    $density = $calculator->bodyDensityJacksonPollock(['chest' => 10, 'abdominal' => 20, 'thigh' => 15], 30, BiologicalSex::MALE, 3);

    expect($density)->toBe(1.0677)->and($calculator->bodyFatFromDensity((float) $density))->toBe(13.61)
        ->and($calculator->bodyFatFromDensity($calculator->bodyDensityDurninWomersley(['biceps' => 6, 'triceps' => 12, 'subscapular' => 14, 'suprailiac' => 16], 30, BiologicalSex::MALE) ?? 0.0))->toBe(21.11)
        ->and($calculator->bodyDensityJacksonPollock(['chest' => 10, 'abdominal' => 20], 30, BiologicalSex::MALE, 3))->toBeNull()
        ->and($calculator->bodyDensityJacksonPollock(['chest' => 10], 30, BiologicalSex::MALE, 5))->toBeNull()
        ->and($calculator->bodyDensityDurninWomersley(['biceps' => 6, 'triceps' => 12, 'subscapular' => 14, 'suprailiac' => 0], 30, BiologicalSex::MALE))->toBeNull()
        ->and($calculator->bodyFatFromDensity(0))->toBeNull();
});

test('the phase angle, its percentile and the hydration balance', function (): void {
    $calculator = new AnthropometryCalculator;

    expect($calculator->phaseAngle(500, 50))->toBe(5.71)->and($calculator->phaseAngle(0, 50))->toBeNull()
        ->and($calculator->phaseAnglePercentile(7.9, 25, BiologicalSex::MALE))->toBe(50.0)
        ->and($calculator->phaseAnglePercentile(7.9, 25, BiologicalSex::MALE))->toBeGreaterThan($calculator->phaseAnglePercentile(6.5, 25, BiologicalSex::MALE))
        ->and($calculator->bmiPercentile(24, 16, BiologicalSex::MALE))->toBeNull()
        ->and($calculator->bmiPercentile(26.5, 40, BiologicalSex::MALE))->toBe(50.0)
        ->and($calculator->ecwTbwRatio(16, 42))->toBe(0.381)
        ->and($calculator->hydrationStatus(0.35, NU_ECW))->toBe(HydrationStatus::LOW)
        ->and($calculator->hydrationStatus(0.38, NU_ECW))->toBe(HydrationStatus::BALANCED)
        ->and($calculator->hydrationStatus(0.395, NU_ECW))->toBe(HydrationStatus::BORDERLINE)
        ->and($calculator->hydrationStatus(0.43, NU_ECW))->toBe(HydrationStatus::EXCESS)
        ->and($calculator->ageOn('1990-06-15', '2027-01-18'))->toBe(36)
        ->and($calculator->ageOn('1990-06-15', '2027-06-15'))->toBe(37);
});

test('the derivation completes the compartments and keeps what the practitioner typed', function (): void {
    $derived = (new MeasurementDerivation)->derive(
        ['weight_kg' => 70, 'height_cm' => 175, 'waist_cm' => 82, 'hip_cm' => 96, 'resistance_rz_ohm' => 500, 'reactance_xc_ohm' => 50, 'ecw_liters' => 18, 'tbw_liters' => 42, 'fat_mass_pct' => 18, 'phase_angle_deg' => 6.4],
        BiologicalSex::MALE,
        30,
        1.55,
        NU_ECW,
    );

    expect($derived['bmi'])->toBe(22.86)
        ->and($derived['phase_angle_deg'])->toBe(6.4)
        ->and($derived['fat_mass_kg'])->toBe(12.6)
        ->and($derived['fat_free_mass_kg'])->toBe(57.4)
        ->and($derived['icw_liters'])->toBe(24.0)
        ->and($derived['tbw_pct'])->toBe(60.0)
        ->and($derived['ecw_pct'])->toBe(42.86)
        ->and($derived['hydration_status'])->toBe('excess')
        ->and($derived['bmr_katch_mcardle_kcal'])->toBe(1610)
        ->and($derived['tdee_kcal'])->toBe(2496)
        ->and($derived['derived']['tdee_basis'])->toBe('katch_mcardle');
});

test('without any body composition the TDEE falls back to Mifflin-St Jeor', function (): void {
    $derived = (new MeasurementDerivation)->derive(['weight_kg' => 70, 'height_cm' => 175], BiologicalSex::MALE, 30, 1.2, NU_ECW);

    expect($derived['bmr_katch_mcardle_kcal'])->toBeNull()->and($derived['tdee_kcal'])->toBe(1979)->and($derived['derived']['tdee_basis'])->toBe('mifflin_st_jeor')
        ->and($derived['whr'])->toBeNull()->and($derived['hydration_status'])->toBeNull();
});

test('the meal math scales the nutrients of a food to the quantity', function (): void {
    $chicken = ['kcal_per_100g' => 165, 'proteins_per_100g' => 31, 'carbs_per_100g' => 0, 'fats_per_100g' => 3.6, 'fiber_per_100g' => 0];

    expect((new MealPlanMath)->nutrients($chicken, 150))->toBe(['kcal' => 247.5, 'proteins_g' => 46.5, 'carbs_g' => 0.0, 'fats_g' => 5.4, 'fiber_g' => 0.0]);
});

test('the aggregation gives the totals per slot and per day and the average over the days that have meals', function (): void {
    $aggregate = (new MealPlanMath)->aggregate([
        ['day_of_week' => 1, 'meal_slot' => 'lunch', 'kcal' => 500, 'proteins_g' => 30, 'carbs_g' => 50, 'fats_g' => 15, 'fiber_g' => 5],
        ['day_of_week' => 1, 'meal_slot' => 'lunch', 'kcal' => 100, 'proteins_g' => 1, 'carbs_g' => 20, 'fats_g' => 0, 'fiber_g' => 3],
        ['day_of_week' => 3, 'meal_slot' => 'dinner', 'kcal' => 700, 'proteins_g' => 40, 'carbs_g' => 60, 'fats_g' => 25, 'fiber_g' => 6],
    ]);

    expect($aggregate['days_with_items'])->toBe(2)
        ->and($aggregate['days'][1]['slots']['lunch']['kcal'])->toBe(600.0)
        ->and($aggregate['days'][1]['totals']['proteins_g'])->toBe(31.0)
        ->and($aggregate['weekly_total']['kcal'])->toBe(1300.0)
        ->and($aggregate['daily_average']['kcal'])->toBe(650.0)
        ->and((new MealPlanMath)->aggregate([])['daily_average']['kcal'])->toBe(0.0);
});

test('the macro split is the energy share of protein, carbohydrate and fat', function (): void {
    $math = new MealPlanMath;

    expect($math->macroSplit(['proteins_g' => 100, 'carbs_g' => 100, 'fats_g' => 100]))->toBe(['proteins_pct' => 23.5, 'carbs_pct' => 23.5, 'fats_pct' => 52.9])
        ->and($math->macroSplit([]))->toBe(['proteins_pct' => 0.0, 'carbs_pct' => 0.0, 'fats_pct' => 0.0])
        ->and($math->dominantMacro(['proteins_g' => 46.5, 'carbs_g' => 0, 'fats_g' => 5.4]))->toBe('proteins_g')
        ->and($math->dominantMacro(['proteins_g' => 2, 'carbs_g' => 10, 'fats_g' => 1]))->toBe('carbs_g');
});

test('the isocaloric substitution matches the energy or the dominant macronutrient and refuses an impossible one', function (): void {
    $math = new MealPlanMath;
    $chicken = ['quantity_grams' => 150, 'kcal' => 247.5, 'proteins_g' => 46.5, 'carbs_g' => 0, 'fats_g' => 5.4];
    $tofu = ['kcal_per_100g' => 76, 'proteins_per_100g' => 8, 'carbs_per_100g' => 1.9, 'fats_per_100g' => 4.8, 'fiber_per_100g' => 0.3];

    $byEnergy = $math->substitution($chicken, $tofu);
    expect($byEnergy['grams'])->toBe(325.7)->and($byEnergy['factor'])->toBe(2.171)->and($byEnergy['nutrients']['kcal'])->toBe(247.5);

    $byMacro = $math->substitution($chicken, $tofu, 'macro');
    expect($byMacro['basis'])->toBe('macro')->and($byMacro['grams'])->toBe(581.3);

    expect(fn () => $math->substitution($chicken, ['kcal_per_100g' => 884, 'proteins_per_100g' => 0], 'macro'))->toThrow(InvalidArgumentException::class);
});

test('the shopping list sums the foods case insensitively, groups them by category and counts the whole units', function (): void {
    $list = (new MealPlanMath)->shoppingList([
        ['food_name' => 'Apple', 'food_category' => 'produce', 'quantity_grams' => 180, 'unit_grams' => 180],
        ['food_name' => 'apple', 'food_category' => 'produce', 'quantity_grams' => 90],
        ['food_name' => 'Rice', 'food_category' => 'grains_legumes', 'quantity_grams' => 80],
        ['food_name' => 'Olive oil', 'food_category' => 'fats_oils', 'quantity_grams' => 10],
    ], [' RICE ']);

    expect($list['items'])->toHaveCount(2)
        ->and($list['items'][0]['food_name'])->toBe('Olive oil')
        ->and($list['items'][1])->toBe(['food_name' => 'Apple', 'category' => 'produce', 'grams' => 270.0, 'units' => 2, 'checked' => false])
        ->and($list['groups'])->toBe(['fats_oils' => ['Olive oil'], 'produce' => ['Apple']])
        ->and($list['total_weight_grams'])->toBe(280.0)
        ->and($list['total_units'])->toBe(2);
});

test('the Italian bill adds ENPAB to the fee, exempts healthcare from VAT and charges the stamp duty above the threshold', function (): void {
    $bill = (new NutritionBillingCalculator)->italian([['description' => 'Visit', 'amount_cents' => 10000]], ServiceKind::HEALTHCARE, 4.0, 22.0, NU_STAMP, true);

    expect($bill['net_cents'])->toBe(10000)->and($bill['social_security_cents'])->toBe(400)->and($bill['vat_cents'])->toBe(0)->and($bill['vat_nature'])->toBe('N4')
        ->and($bill['exempt_base_cents'])->toBe(10400)->and($bill['stamp_duty_cents'])->toBe(200)->and($bill['stamp_duty_charged'])->toBeTrue()->and($bill['total_cents'])->toBe(10600)
        ->and($bill['lines'])->toHaveCount(2);
});

test('the stamp duty is due strictly above 77.47 and stays with the professional when it is not charged', function (): void {
    $calculator = new NutritionBillingCalculator;

    $at = $calculator->italian([['description' => 'Visit', 'amount_cents' => 7747]], ServiceKind::HEALTHCARE, 0.0, 22.0, NU_STAMP, true);
    $above = $calculator->italian([['description' => 'Visit', 'amount_cents' => 7748]], ServiceKind::HEALTHCARE, 0.0, 22.0, NU_STAMP, true);
    $absorbed = $calculator->italian([['description' => 'Visit', 'amount_cents' => 10000]], ServiceKind::HEALTHCARE, 0.0, 22.0, NU_STAMP, false);

    expect($at['stamp_duty_cents'])->toBe(0)->and($above['stamp_duty_cents'])->toBe(200)
        ->and($absorbed['stamp_duty_cents'])->toBe(200)->and($absorbed['stamp_duty_charged'])->toBeFalse()->and($absorbed['total_cents'])->toBe(10000);
});

test('the wellness bill carries the VAT on the fee and the contribution and no stamp duty', function (): void {
    $bill = (new NutritionBillingCalculator)->italian([['description' => 'Coaching', 'amount_cents' => 5000]], ServiceKind::WELLNESS, 2.0, 22.0, NU_STAMP, true);

    expect($bill['social_security_cents'])->toBe(100)->and($bill['vat_cents'])->toBe(1122)->and($bill['vat_nature'])->toBeNull()->and($bill['stamp_duty_cents'])->toBe(0)->and($bill['total_cents'])->toBe(6222);
});

test('the Swiss bill is tax points times the tax point value, VAT exempt', function (): void {
    $bill = (new NutritionBillingCalculator)->swiss([
        ['code' => '590.10', 'description' => 'Initial', 'units' => 12, 'quantity' => 1],
        ['code' => '590.20', 'description' => 'Follow-up', 'units' => 6, 'quantity' => 2],
    ], 1.1);

    expect($bill['total_units'])->toBe(24)->and($bill['net_cents'])->toBe(2640)->and($bill['vat_cents'])->toBe(0)->and($bill['lines'][1]['tax_points'])->toBe(12)->and($bill['lines'][1]['amount_cents'])->toBe(1320);
});

test('the Swiss medical invoice XML names the provider, the patient and the tariff 590 records', function (): void {
    $xml = (new SwissMedicalInvoiceXml)->generate([
        'invoice_number' => 'F-1', 'date' => '2027-01-18', 'currency' => 'CHF', 'namespace' => 'http://www.forum-datenaustausch.ch/invoice',
        'provider' => ['name' => 'Studio Rossi & Co', 'zsr' => 'A123456', 'gln' => '7601000123456', 'canton' => 'TI'],
        'patient' => ['name' => 'Giulia Rossi', 'birth_date' => '1990-06-15', 'sex' => 'female'],
        'services' => [['code' => '590.10', 'description' => 'Initial consultation', 'quantity' => 1, 'tax_points' => 12, 'tax_point_value' => 1.1, 'amount' => 13.2]],
        'total' => 13.2,
    ]);

    $document = simplexml_load_string($xml);
    expect($document)->not->toBeFalse()->and($xml)->toContain('tariff_type="590"')->toContain('amount="13.20"')->toContain('zsr="A123456"')->toContain('Studio Rossi &amp; Co')->toContain('invoice_number="F-1"');
});

test('the trend chart is valid SVG, leaves gaps for missing values and survives an empty series', function (): void {
    $charts = new TrendChartSvg;
    $svg = $charts->line('Weight & BMI', ['2027-01-01', '2027-02-01', '2027-03-01'], [['name' => 'Weight', 'color' => '#2563eb', 'values' => [70.0, null, 68.5]]]);

    expect(simplexml_load_string($svg))->not->toBeFalse()->and($svg)->toContain('Weight &amp; BMI')->toContain('<circle')
        ->and(substr_count($svg, '<circle'))->toBe(2)
        ->and(simplexml_load_string($charts->line('Empty', [], [])))->not->toBeFalse()
        ->and(simplexml_load_string($charts->line('One', ['2027-01-01'], [['name' => 'a', 'color' => '#000000', 'values' => [5.0]]])))->not->toBeFalse();
});
