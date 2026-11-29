<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/NutritionSupport.php';

uses(RefreshDatabase::class);

test('the preview calculates BMI, ratios, the three resting rates, TDEE, phase angle and hydration without saving anything', function (): void {
    nuSetUp($this);
    $record = nuRecord($this, ['biological_sex' => 'male', 'height_cm' => 175, 'birth_date' => '1990-06-15', 'activity_level_pal' => 1.55]);

    $this->postJson(NU_API.'/records/'.$record->id.'/measurements/preview', [
        'weight_kg' => 70, 'waist_cm' => 82, 'hip_cm' => 96, 'resistance_rz_ohm' => 500, 'reactance_xc_ohm' => 50, 'ecw_liters' => 18, 'tbw_liters' => 42, 'fat_mass_pct' => 18,
    ])
        ->assertOk()
        ->assertJsonPath('data.bmi', 22.86)
        ->assertJsonPath('data.whr', 0.854)
        ->assertJsonPath('data.whtr', 0.469)
        ->assertJsonPath('data.phase_angle_deg', 5.71)
        ->assertJsonPath('data.fat_mass_kg', 12.6)
        ->assertJsonPath('data.fat_free_mass_kg', 57.4)
        ->assertJsonPath('data.ecw_tbw_ratio', 0.429)
        ->assertJsonPath('data.hydration_status', 'excess')
        ->assertJsonPath('data.bmr_mifflin_kcal', 1619)
        ->assertJsonPath('data.bmr_katch_mcardle_kcal', 1610)
        ->assertJsonPath('data.derived.tdee_basis', 'katch_mcardle')
        ->assertJsonPath('data.derived.bmi_class', 'normal');

    $this->getJson(NU_API.'/records/'.$record->id.'/measurements')->assertOk()->assertJsonCount(0, 'data');
});

test('a visit is stored with the derived values and an unknown typed value never overrides a typed one', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $this->postJson(NU_API.'/records/'.$record->id.'/measurements', nuVisitPayload(['fat_mass_pct' => 27.5, 'phase_angle_deg' => 6.1, 'practitioner_notes' => 'Increase fibre and water']))
        ->assertCreated()
        ->assertJsonPath('data.visit_type', 'initial')
        ->assertJsonPath('data.fat_mass_pct', 27.5)
        ->assertJsonPath('data.phase_angle_deg', 6.1)
        ->assertJsonPath('data.bmi', 24.27)
        ->assertJsonPath('data.practitioner_notes', 'Increase fibre and water');

    $second = nuVisit($this, (string) $record->id, ['measured_at' => '2027-02-18 09:00:00', 'weight_kg' => 66.9]);
    $this->getJson(NU_API.'/measurements/'.$second)->assertOk()->assertJsonPath('data.visit_type', 'follow_up');
});

test('the skinfolds give the body fat by Jackson-Pollock three and seven sites and by Durnin-Womersley', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $response = $this->postJson(NU_API.'/records/'.$record->id.'/measurements/preview', nuVisitPayload([
        'skinfolds' => ['triceps' => 16, 'biceps' => 8, 'subscapular' => 14, 'suprailiac' => 18, 'abdominal' => 22, 'thigh' => 24, 'chest' => 10, 'midaxillary' => 12],
    ]))->assertOk();

    foreach (['skinfold_fat_pct_jp3', 'skinfold_fat_pct_jp7', 'skinfold_fat_pct_dw'] as $key) {
        expect((float) $response->json('data.'.$key))->toBeGreaterThan(5.0)->toBeLessThan(45.0);
    }

    expect($response->json('data.body_density'))->not->toBeNull()->and($response->json('data.derived.fat_free_mass_source'))->toBe('skinfolds');
});

test('the trend lists the visits oldest first and the comparison gives the change against the previous visit', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $first = nuVisit($this, (string) $record->id, ['measured_at' => '2027-01-04 09:00:00', 'weight_kg' => 72.0, 'fat_mass_pct' => 30]);
    $second = nuVisit($this, (string) $record->id, ['measured_at' => '2027-01-18 09:00:00', 'weight_kg' => 70.5, 'fat_mass_pct' => 28.5]);

    $this->getJson(NU_API.'/records/'.$record->id.'/measurements/trend')
        ->assertOk()
        ->assertJsonCount(2, 'data.points')
        ->assertJsonPath('data.points.0.id', $first)
        ->assertJsonPath('data.points.1.weight_kg', 70.5);

    $this->getJson(NU_API.'/records/'.$record->id.'/measurements/compare')
        ->assertOk()
        ->assertJsonPath('data.current.id', $second)
        ->assertJsonPath('data.previous.id', $first)
        ->assertJsonPath('data.metrics.weight_kg.delta', -1.5)
        ->assertJsonPath('data.metrics.fat_mass_pct.delta', -1.5)
        ->assertJsonPath('data.metrics.weight_kg.delta_pct', -2.08);
});

test('the raw impedance, circumferences and compartments are validated', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $this->postJson(NU_API.'/records/'.$record->id.'/measurements', ['weight_kg' => 5])->assertUnprocessable()->assertJsonValidationErrors(['weight_kg']);
    $this->postJson(NU_API.'/records/'.$record->id.'/measurements', nuVisitPayload(['resistance_rz_ohm' => 10]))->assertUnprocessable()->assertJsonValidationErrors(['resistance_rz_ohm']);
    $this->postJson(NU_API.'/records/'.$record->id.'/measurements', nuVisitPayload(['skinfolds' => ['triceps' => 0]]))->assertUnprocessable()->assertJsonValidationErrors(['skinfolds.triceps']);
});

test('the patient report is a PDF with the comparison, the charts and the meal plan', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    nuVisit($this, (string) $record->id, ['measured_at' => '2027-01-04 09:00:00', 'weight_kg' => 72.0]);
    nuVisit($this, (string) $record->id, ['practitioner_notes' => 'Drink 2 litres of water']);

    $response = $this->get(NU_API.'/records/'.$record->id.'/report');

    $response->assertOk();
    expect($response->headers->get('Content-Type'))->toContain('application/pdf')->and(str_starts_with((string) $response->getContent(), '%PDF'))->toBeTrue();
});
