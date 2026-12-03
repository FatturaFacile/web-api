<?php

declare(strict_types=1);

use Modules\PoolWellness\Domain\Enums\CalculationMode;
use Modules\PoolWellness\Domain\Enums\ChecklistStep;
use Modules\PoolWellness\Domain\Enums\ChemicalCode;
use Modules\PoolWellness\Domain\Enums\ComplianceStatus;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\DosingTarget;
use Modules\PoolWellness\Domain\Enums\ReadingParameter;
use Modules\PoolWellness\Domain\Enums\StandardProfile;
use Modules\PoolWellness\Domain\Enums\WaterBalanceState;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Domain\Services\CampaignPlanner;
use Modules\PoolWellness\Domain\Services\ComplianceEvaluator;
use Modules\PoolWellness\Domain\Services\DosingCalculator;
use Modules\PoolWellness\Domain\Services\LangelierSaturationCalculator;
use Modules\PoolWellness\Domain\Services\PhotometerPayloadParser;
use Modules\PoolWellness\Domain\Services\TdsEstimator;
use Modules\PoolWellness\Domain\ValueObjects\DosingRuleSpec;

/**
 * @return list<DosingRuleSpec>
 */
function pwRules(): array
{
    return array_map(
        static fn (array $rule): DosingRuleSpec => new DosingRuleSpec(null, $rule['chemical_code'], null, null, DosingTarget::from($rule['target']), CalculationMode::from($rule['mode']), $rule['amount_per_m3'], $rule['per_delta'], $rule['unit'], $rule['concentration'], $rule['priority']),
        (array) config('pool_wellness.dosing_rules'),
    );
}

/**
 * @return array<string, array<string, float|null>>
 */
function pwRanges(string $profile = 'NONE_PRIVATE'): array
{
    return (array) config('pool_wellness.standards.'.$profile.'.ranges');
}

/**
 * @param  array<string, float|null>  $overrides
 * @return array<string, float|null>
 */
function pwReadings(array $overrides = []): array
{
    $readings = array_fill_keys(ReadingParameter::values(), null);

    return array_merge($readings, ['ph' => 7.2, 'free_chlorine_mg_l' => 1.1, 'total_chlorine_mg_l' => 1.3, 'combined_chlorine_mg_l' => 0.2, 'cyanuric_acid_mg_l' => 40.0, 'total_alkalinity_tac_mg_l' => 100.0, 'calcium_hardness_th_mg_l' => 250.0, 'water_temperature_celsius' => 28.0], $overrides);
}

test('the Langelier index follows pHs = (9.3 + A + B) - (C + D) with the exact factors', function (): void {
    $result = (new LangelierSaturationCalculator)->calculate(7.4, 28, 1000, 250, 100);

    // A = (3 - 1) / 10, B = -13.12 * log10(301) + 34.55, C = log10(250) - 0.4, D = log10(100)
    expect($result->factors['a'])->toBe(0.2)
        ->and($result->factors['b'])->toBe(2.0312)
        ->and($result->factors['c'])->toBe(1.9979)
        ->and($result->factors['d'])->toBe(2.0)
        ->and($result->phSaturation)->toBe(7.53)
        ->and($result->value)->toBe(-0.13)
        ->and($result->state)->toBe(WaterBalanceState::BALANCED);
});

test('warm water, hard water and a high pH push the index towards scale and soft acid water towards corrosion', function (): void {
    $calculator = new LangelierSaturationCalculator;

    expect($calculator->calculate(7.9, 28, 1000, 250, 100)->state)->toBe(WaterBalanceState::SCALE_FORMING)
        ->and($calculator->calculate(6.8, 28, 1000, 250, 100)->state)->toBe(WaterBalanceState::CORROSIVE)
        ->and($calculator->calculate(7.4, 38, 1000, 250, 100)->value)->toBeGreaterThan($calculator->calculate(7.4, 18, 1000, 250, 100)->value)
        ->and($calculator->calculate(7.4, 28, 1000, 400, 100)->value)->toBeGreaterThan($calculator->calculate(7.4, 28, 1000, 100, 100)->value);
});

test('the water balance state limits belong to the balanced band', function (): void {
    $calculator = new LangelierSaturationCalculator;

    expect($calculator->classify(-0.3))->toBe(WaterBalanceState::BALANCED)
        ->and($calculator->classify(0.3))->toBe(WaterBalanceState::BALANCED)
        ->and($calculator->classify(-0.31))->toBe(WaterBalanceState::CORROSIVE)
        ->and($calculator->classify(0.31))->toBe(WaterBalanceState::SCALE_FORMING)
        ->and($calculator->classify(0.0))->toBe(WaterBalanceState::BALANCED);
});

test('the index cannot be computed from a non positive TDS, hardness or alkalinity', function (): void {
    $calculator = new LangelierSaturationCalculator;

    expect(fn () => $calculator->calculate(7.4, 28, 0, 250, 100))->toThrow(InvalidArgumentException::class)
        ->and(fn () => $calculator->calculate(7.4, 28, 1000, 0, 100))->toThrow(InvalidArgumentException::class)
        ->and(fn () => $calculator->calculate(7.4, 28, 1000, 250, -1))->toThrow(InvalidArgumentException::class);
});

test('a missing TDS is estimated from hardness, alkalinity, stabiliser and salt', function (): void {
    $estimator = new TdsEstimator((array) config('pool_wellness.lsi.tds_estimation'));

    // 250 + 0.6 * 250 + 0.8 * 100
    expect($estimator->estimate(['calcium_hardness_th_mg_l' => 250.0, 'total_alkalinity_tac_mg_l' => 100.0]))->toBe(480.0)
        ->and($estimator->estimate(['calcium_hardness_th_mg_l' => 250.0, 'total_alkalinity_tac_mg_l' => 100.0, 'cyanuric_acid_mg_l' => 40.0, 'salinity_g_l' => 4.0]))->toBe(4520.0);
});

test('every parameter inside the limits of the profile is compliant', function (): void {
    $result = (new ComplianceEvaluator)->evaluate(pwReadings(), pwRanges(), StandardProfile::NONE_PRIVATE);

    expect($result['status'])->toBe(ComplianceStatus::COMPLIANT)
        ->and($result['corrective_actions'])->toBe([])
        ->and(collect($result['parameters'])->pluck('status')->unique()->all())->toBe(['COMPLIANT']);
});

test('outside the limits a parameter is a warning and beyond the critical limits the water is critical', function (): void {
    $evaluator = new ComplianceEvaluator;
    $warning = $evaluator->evaluate(pwReadings(['ph' => 7.7]), pwRanges(), StandardProfile::NONE_PRIVATE);
    $critical = $evaluator->evaluate(pwReadings(['ph' => 8.2]), pwRanges(), StandardProfile::NONE_PRIVATE);

    expect($warning['status'])->toBe(ComplianceStatus::WARNING)
        ->and(collect($warning['corrective_actions'])->pluck('code')->all())->toBe(['ADJUST_PH_DOWN'])
        ->and($critical['status'])->toBe(ComplianceStatus::NON_COMPLIANT_CRITICAL)
        ->and($critical['corrective_actions'][0]['severity'])->toBe('CRITICAL');
});

test('a combined chlorine above 0.4 mg/L calls for a breakpoint chlorination at ten times its value', function (): void {
    $result = (new ComplianceEvaluator)->evaluate(pwReadings(['free_chlorine_mg_l' => 1.0, 'total_chlorine_mg_l' => 1.5, 'combined_chlorine_mg_l' => 0.5]), pwRanges(), StandardProfile::NONE_PRIVATE);
    $action = collect($result['corrective_actions'])->firstWhere('code', 'BREAKPOINT_CHLORINATION');

    expect($result['status'])->toBe(ComplianceStatus::WARNING)
        ->and($action['params'])->toBe(['combined' => 0.5, 'target_free' => 5.0]);
});

test('a cyanuric acid above 75 mg/L calls for a partial water replacement of the excess share', function (): void {
    $result = (new ComplianceEvaluator)->evaluate(pwReadings(['cyanuric_acid_mg_l' => 100.0]), pwRanges(), StandardProfile::NONE_PRIVATE);
    $action = collect($result['corrective_actions'])->firstWhere('code', 'PARTIAL_WATER_DILUTION');

    // (100 - 75) / 100 = 25% of the water
    expect($action['params']['percent'])->toBe(25)
        ->and($action['params']['limit'])->toBe(75.0);
});

test('the Swiss profile admits no cyanuric acid and a public profile closes the pool to bathers when critical', function (): void {
    $evaluator = new ComplianceEvaluator;
    $swiss = $evaluator->evaluate(pwReadings(['free_chlorine_mg_l' => 0.4, 'total_chlorine_mg_l' => 0.5, 'combined_chlorine_mg_l' => 0.1, 'redox_potential_mv' => 780.0, 'cyanuric_acid_mg_l' => 10.0]), pwRanges('SIA_385_9'), StandardProfile::SIA_385_9);
    $hotel = $evaluator->evaluate(pwReadings(['redox_potential_mv' => 600.0]), pwRanges('UNI_10637_CLASS_A'), StandardProfile::UNI_10637_CLASS_A);
    $private = $evaluator->evaluate(pwReadings(['redox_potential_mv' => 400.0]), pwRanges(), StandardProfile::NONE_PRIVATE);

    expect($swiss['status'])->toBe(ComplianceStatus::WARNING)
        ->and(collect($swiss['parameters'])->firstWhere('key', 'cyanuric_acid_mg_l')['status'])->toBe('WARNING')
        ->and(collect($hotel['corrective_actions'])->pluck('code')->first())->toBe('CLOSE_TO_BATHERS')
        ->and($hotel['status'])->toBe(ComplianceStatus::NON_COMPLIANT_CRITICAL)
        ->and($private['status'])->toBe(ComplianceStatus::NON_COMPLIANT_CRITICAL)
        ->and(collect($private['corrective_actions'])->pluck('code')->all())->not->toContain('CLOSE_TO_BATHERS');
});

test('salinity is judged only for salt electrolysis and chlorine only for chlorine based systems', function (): void {
    $evaluator = new ComplianceEvaluator;
    $readings = pwReadings(['salinity_g_l' => 9.0, 'free_chlorine_mg_l' => 0.1, 'total_chlorine_mg_l' => 0.1, 'combined_chlorine_mg_l' => 0.0]);
    $salt = $evaluator->evaluate($readings, pwRanges(), StandardProfile::NONE_PRIVATE, DisinfectionSystem::SALT_ELECTROLYSIS);
    $oxygen = $evaluator->evaluate($readings, pwRanges(), StandardProfile::NONE_PRIVATE, DisinfectionSystem::ACTIVE_OXYGEN);

    expect(collect($salt['parameters'])->pluck('key')->all())->toContain('salinity_g_l', 'free_chlorine_mg_l')
        ->and(collect($salt['corrective_actions'])->pluck('code')->all())->toContain('CHECK_SALINITY')
        ->and(collect($oxygen['parameters'])->pluck('key')->all())->not->toContain('salinity_g_l', 'free_chlorine_mg_l', 'combined_chlorine_mg_l');
});

test('the Langelier state adds an advice but does not change the compliance of a sound sample', function (): void {
    $result = (new ComplianceEvaluator)->evaluate(pwReadings(), pwRanges(), StandardProfile::NONE_PRIVATE, null, WaterBalanceState::CORROSIVE);

    expect($result['status'])->toBe(ComplianceStatus::COMPLIANT)
        ->and(collect($result['corrective_actions'])->pluck('code')->all())->toBe(['CORROSIVE_WATER_ADJUST']);
});

test('1.40 kg of pH Minus lower 50 m3 from pH 7.6 to 7.2', function (): void {
    $dosing = (new DosingCalculator)->calculate(50, pwReadings(['ph' => 7.6]), pwRanges(), pwRules());

    expect($dosing)->toHaveCount(1)
        ->and($dosing[0]['target'])->toBe('PH_DOWN')
        ->and($dosing[0]['chemical_code'])->toBe('PH_MINUS_GRANULES')
        ->and($dosing[0]['amount'])->toBe(1400.0)
        ->and($dosing[0]['unit'])->toBe('G')
        ->and($dosing[0]['display_amount'])->toBe(1.4)
        ->and($dosing[0]['display_unit'])->toBe('kg')
        ->and($dosing[0]['params'])->toBe(['amount' => 1.4, 'unit' => 'kg', 'from' => 7.6, 'to' => 7.2, 'volume' => 50.0, 'delta' => 0.4]);
});

test('the pH dose scales with the alkalinity of the water within the clamp', function (): void {
    $calculator = new DosingCalculator;
    $base = $calculator->calculate(50, pwReadings(['ph' => 7.6, 'total_alkalinity_tac_mg_l' => 100.0]), pwRanges(), pwRules())[0]['amount'];
    $buffered = $calculator->calculate(50, pwReadings(['ph' => 7.6, 'total_alkalinity_tac_mg_l' => 150.0]), pwRanges(), pwRules())[0]['amount'];
    $clamped = $calculator->calculate(50, pwReadings(['ph' => 7.6, 'total_alkalinity_tac_mg_l' => 900.0]), pwRanges(), pwRules())[0]['amount'];
    $floor = $calculator->calculate(50, pwReadings(['ph' => 7.6, 'total_alkalinity_tac_mg_l' => 10.0]), pwRanges(), pwRules())[0]['amount'];

    expect($buffered)->toBe(round($base * 1.5, 1))
        ->and($clamped)->toBe(round($base * 2, 1))
        ->and($floor)->toBe(round($base * 0.5, 1));
});

test('a low pH is raised with pH Plus towards the middle of the window', function (): void {
    $dosing = (new DosingCalculator)->calculate(100, pwReadings(['ph' => 6.9]), pwRanges(), pwRules());

    // delta 0.3 = 3 steps of 10 g per m3 on 100 m3
    expect($dosing[0]['target'])->toBe('PH_UP')
        ->and($dosing[0]['amount'])->toBe(3000.0)
        ->and($dosing[0]['display_unit'])->toBe('kg')
        ->and($dosing[0]['params']['to'])->toBe(7.2);
});

test('free chlorine is dosed on the active content in milliliters of a 12% solution', function (): void {
    $dosing = (new DosingCalculator)->calculate(100, pwReadings(['free_chlorine_mg_l' => 0.6, 'total_chlorine_mg_l' => 0.6, 'combined_chlorine_mg_l' => 0.0]), pwRanges(), pwRules());

    // 0.5 mg/L * 100 m3 = 50 g of chlorine = 416.7 ml of a 12% w/v solution
    expect($dosing)->toHaveCount(1)
        ->and($dosing[0]['target'])->toBe('FREE_CHLORINE_UP')
        ->and($dosing[0]['unit'])->toBe('ML')
        ->and($dosing[0]['amount'])->toBe(416.7)
        ->and($dosing[0]['display_unit'])->toBe('ml');
});

test('a combined chlorine above the limit is shocked to breakpoint instead of the normal chlorine dose', function (): void {
    $dosing = (new DosingCalculator)->calculate(100, pwReadings(['free_chlorine_mg_l' => 0.8, 'total_chlorine_mg_l' => 1.4, 'combined_chlorine_mg_l' => 0.6]), pwRanges(), pwRules());

    // breakpoint 6.0 mg/L, 5.2 mg/L to add: 520 g of chlorine = 742.9 g of calcium hypochlorite 70%
    expect(collect($dosing)->pluck('target')->all())->toBe(['SHOCK_CHLORINATION'])
        ->and($dosing[0]['amount'])->toBe(742.9)
        ->and($dosing[0]['unit'])->toBe('G')
        ->and($dosing[0]['params']['to'])->toBe(6.0);
});

test('a low alkalinity and a low calcium hardness are raised with bicarbonate and calcium chloride', function (): void {
    $dosing = collect((new DosingCalculator)->calculate(100, pwReadings(['total_alkalinity_tac_mg_l' => 60.0, 'calcium_hardness_th_mg_l' => 100.0]), pwRanges(), pwRules()))->keyBy('target');

    // TAC 60 -> 100: 40 mg/L * 1.7 g * 100 m3 = 6.8 kg; TH 100 -> 225: 125 mg/L * 1.47 g * 100 m3 = 18.375 kg
    expect($dosing['TAC_UP']['amount'])->toBe(6800.0)
        ->and($dosing['TAC_UP']['display_amount'])->toBe(6.8)
        ->and($dosing['CALCIUM_UP']['amount'])->toBe(18375.0)
        ->and($dosing['CALCIUM_UP']['display_amount'])->toBe(18.38);
});

test('flocculant is dosed when asked for and the algaecide also when the chlorine fell below its critical limit', function (): void {
    $calculator = new DosingCalculator;
    $asked = collect($calculator->calculate(50, pwReadings(), pwRanges(), pwRules(), null, ['FLOCCULANT']))->keyBy('target');
    $algae = collect($calculator->calculate(50, pwReadings(['free_chlorine_mg_l' => 0.1, 'total_chlorine_mg_l' => 0.1, 'combined_chlorine_mg_l' => 0.0]), pwRanges(), pwRules()))->pluck('target')->all();

    // 5 ml per m3 on 50 m3
    expect($asked['FLOCCULANT']['amount'])->toBe(250.0)
        ->and($asked['FLOCCULANT']['unit'])->toBe('ML')
        ->and($algae)->toContain('ALGAECIDE', 'FREE_CHLORINE_UP');
});

test('the rule with the lowest priority number wins for a target', function (): void {
    $rules = [
        ...pwRules(),
        new DosingRuleSpec('company', 'PH_MINUS_LIQUID_ACID', 'product-1', 'House acid', DosingTarget::PH_DOWN, CalculationMode::PER_DELTA, 5.0, 0.1, 'ML', 15.0, -1),
    ];
    $dosing = (new DosingCalculator)->calculate(50, pwReadings(['ph' => 7.6]), pwRanges(), $rules);

    // 4 steps * 5 ml * 50 m3 = 1000 ml = 1 l
    expect($dosing[0]['rule_id'])->toBe('company')
        ->and($dosing[0]['product_name'])->toBe('House acid')
        ->and($dosing[0]['product_id'])->toBe('product-1')
        ->and($dosing[0]['display_amount'])->toBe(1.0)
        ->and($dosing[0]['display_unit'])->toBe('l');
});

test('nothing is dosed for a water inside its operating windows and the volume must be positive', function (): void {
    $calculator = new DosingCalculator;

    expect($calculator->calculate(50, pwReadings(), pwRanges(), pwRules()))->toBe([])
        ->and(fn () => $calculator->calculate(0, pwReadings(), pwRanges(), pwRules()))->toThrow(InvalidArgumentException::class);
});

test('amounts are shown in g or kg for solids and ml or l for liquids', function (): void {
    $calculator = new DosingCalculator;

    expect($calculator->display(999.94, 'G'))->toBe(['amount' => 999.9, 'unit' => 'G', 'display_amount' => 1.0, 'display_unit' => 'kg'])
        ->and($calculator->display(999.4, 'G'))->toBe(['amount' => 999.4, 'unit' => 'G', 'display_amount' => 999.0, 'display_unit' => 'g'])
        ->and($calculator->display(1000.0, 'G')['display_unit'])->toBe('kg')
        ->and($calculator->display(2500.0, 'ML'))->toBe(['amount' => 2500.0, 'unit' => 'ML', 'display_amount' => 2.5, 'display_unit' => 'l'])
        ->and($calculator->display(7.25, 'ML')['display_amount'])->toBe(7.3);
});

test('an opening campaign fills the working days a crew can serve and keeps the zones together', function (): void {
    $installations = array_map(static fn (int $i): array => ['id' => 'i'.$i, 'zone' => $i <= 7 ? 'A' : 'B'], range(1, 14));
    $plan = (new CampaignPlanner)->spread($installations, new DateTimeImmutable('2027-03-05'), new DateTimeImmutable('2027-03-12'), 6, [1, 2, 3, 4, 5]);

    // Friday the 5th takes 6, Monday the 8th takes 6, Tuesday the 9th the last 2
    expect(array_count_values(array_column($plan['scheduled'], 'date')))->toBe(['2027-03-05' => 6, '2027-03-08' => 6, '2027-03-09' => 2])
        ->and($plan['overflow'])->toBe([])
        ->and($plan['scheduled'][0]['id'])->toBe('i1');
});

test('the installations that do not fit the window overflow instead of being scheduled outside it', function (): void {
    $installations = array_map(static fn (int $i): array => ['id' => 'i'.$i, 'zone' => 'A'], range(1, 5));
    $plan = (new CampaignPlanner)->spread($installations, new DateTimeImmutable('2027-03-06'), new DateTimeImmutable('2027-03-08'), 2, [1, 2, 3, 4, 5]);

    // Saturday and Sunday are skipped: only Monday the 8th remains, with room for 2
    expect(array_column($plan['scheduled'], 'date'))->toBe(['2027-03-08', '2027-03-08'])
        ->and($plan['overflow'])->toBe(['i3', 'i4', 'i5']);
});

test('zones take the working days in turn and weekly visits repeat on that weekday up to the visits sold', function (): void {
    $planner = new CampaignPlanner;
    $zones = ['Lago', 'Como Nord', 'Lugano', 'Lago'];

    expect($planner->weekdayOfZone('Como Nord', $zones, [1, 2, 3, 4, 5]))->toBe(1)
        ->and($planner->weekdayOfZone('Lago', $zones, [1, 2, 3, 4, 5]))->toBe(2)
        ->and($planner->weekdayOfZone('Lugano', $zones, [1, 2, 3, 4, 5]))->toBe(3)
        ->and($planner->recurringDates(new DateTimeImmutable('2027-03-03'), new DateTimeImmutable('2027-03-31'), false, 2, 3))->toBe(['2027-03-09', '2027-03-16', '2027-03-23'])
        ->and($planner->recurringDates(new DateTimeImmutable('2027-03-03'), new DateTimeImmutable('2027-03-31'), true, 2, 10))->toBe(['2027-03-16', '2027-03-30'])
        ->and($planner->weekStart(new DateTimeImmutable('2027-03-07'))->format('Y-m-d'))->toBe('2027-03-01');
});

test('a PoolLab payload is read through its measurement list and the unknown fields are reported', function (): void {
    $parser = new PhotometerPayloadParser((array) config('pool_wellness.ingestion.aliases'));
    $parsed = $parser->parse('POOLLAB', ['timestamp' => '2027-05-01T09:00:00Z', 'measurements' => [
        ['parameter' => 'Free Chlorine', 'value' => 1.1, 'unit' => 'mg/L'], ['parameter' => 'pH', 'value' => '7.3'], ['parameter' => 'Total Alkalinity', 'value' => 95], ['parameter' => 'Mystery', 'value' => 3],
    ]]);

    expect($parsed['readings'])->toBe(['free_chlorine_mg_l' => 1.1, 'ph' => 7.3, 'total_alkalinity_tac_mg_l' => 95.0])
        ->and($parsed['measured_at'])->toBe('2027-05-01T09:00:00Z')
        ->and($parsed['unmatched'])->toBe(['Mystery']);
});

test('a Lovibond payload and the telemetry of a controller are read with their own field names', function (): void {
    $parser = new PhotometerPayloadParser((array) config('pool_wellness.ingestion.aliases'));

    expect($parser->parse('LOVIBOND', ['results' => [['test' => 'CYA', 'result' => 35], ['test' => 'Calcium Hardness', 'result' => 220]]])['readings'])->toBe(['cyanuric_acid_mg_l' => 35.0, 'calcium_hardness_th_mg_l' => 220.0])
        ->and($parser->parse('CONTROLLER', ['readings' => ['ph' => 7.2, 'redox_mv' => 730, 'temperature_c' => 27.5]])['readings'])->toBe(['ph' => 7.2, 'redox_potential_mv' => 730.0, 'water_temperature_celsius' => 27.5])
        ->and($parser->parse('CONTROLLER', ['ORP' => 710, 'Salinity' => 4.1])['readings'])->toBe(['redox_potential_mv' => 710.0, 'salinity_g_l' => 4.1]);
});

test('a payload without a known parameter is refused with a stable code', function (): void {
    $parser = new PhotometerPayloadParser((array) config('pool_wellness.ingestion.aliases'));
    $code = null;

    try {
        $parser->parse('POOLLAB', ['measurements' => [['parameter' => 'Mystery', 'value' => 1]]]);
    } catch (PoolWellnessException $exception) {
        $code = $exception->errorCode();
    }

    expect($code)->toBe('unrecognized_payload');
});

test('the configuration is consistent with the enumerations', function (): void {
    foreach ((array) config('pool_wellness.dosing_rules') as $rule) {
        expect(ChemicalCode::tryFrom($rule['chemical_code']))->not->toBeNull()
            ->and(DosingTarget::tryFrom($rule['target']))->not->toBeNull()
            ->and(CalculationMode::tryFrom($rule['mode']))->not->toBeNull()
            ->and($rule['unit'])->toBeIn(['G', 'ML']);
    }

    foreach (StandardProfile::values() as $profile) {
        $ranges = (array) config('pool_wellness.standards.'.$profile.'.ranges');

        expect(array_keys($ranges))->toContain('ph', 'free_chlorine_mg_l', 'combined_chlorine_mg_l', 'cyanuric_acid_mg_l', 'total_alkalinity_tac_mg_l', 'calcium_hardness_th_mg_l', 'redox_potential_mv', 'salinity_g_l', 'water_temperature_celsius');
    }

    foreach ((array) config('pool_wellness.checklists') as $steps) {
        foreach ($steps as $step) {
            expect(ChecklistStep::tryFrom($step))->not->toBeNull();
        }
    }

    expect((array) config('pool_wellness.standards.SIA_385_9'))->toHaveKey('region', 'CH')
        ->and((array) config('pool_wellness.standards.UNI_10637_CLASS_A'))->toHaveKey('region', 'IT');
});
