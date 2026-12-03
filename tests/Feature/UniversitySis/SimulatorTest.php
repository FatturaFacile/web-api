<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

test('the simulator adds hypothetical exams to the booklet and projects the averages and the graduation score', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    uniPass($this, $career['id'], $c['a1']['id'], 28);

    $result = $this->postJson(UNI_API."/careers/{$career['id']}/simulate-gpa", ['exams' => [['cfu_ects' => 6, 'expected_grade' => 30, 'cum_laude' => true]]])->assertOk()->json('data');

    expect($result['scale'])->toBe('IT_30_110')
        ->and($result['current'])->toEqual(['arithmetic_gpa' => 28.0, 'weighted_gpa' => 28.0, 'credits' => 12, 'graduation_base' => 104.67, 'final_estimate' => ['numeric' => 105.0, 'display' => '105/110']])
        ->and($result['projected']['weighted_gpa'])->toEqual(28.667)
        ->and($result['projected']['arithmetic_gpa'])->toEqual(29.0)
        ->and($result['projected']['credits'])->toBe(18)
        ->and($result['projected']['graduation_base'])->toEqual(107.31)
        ->and($result['projected']['final_estimate'])->toEqual(['numeric' => 107.0, 'display' => '107/110'])
        ->and($result['required_credits'])->toBe(30)
        ->and($result['credits_missing'])->toBe(12)
        ->and($result['ignored_indexes'])->toBe([]);
});

test('a hypothetical exam below the pass mark does not count and is reported', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    uniPass($this, $career['id'], $c['a1']['id'], 28);

    $result = $this->postJson(UNI_API."/careers/{$career['id']}/simulate-gpa", ['exams' => [['cfu_ects' => 6, 'expected_grade' => 15], ['cfu_ects' => 6, 'expected_grade' => 24]]])->assertOk()->json('data');

    expect($result['ignored_indexes'])->toBe([0])
        ->and($result['projected']['credits'])->toBe(18)
        ->and($result['projected']['weighted_gpa'])->toBe(round((28 * 12 + 24 * 6) / 18, 3));
});

test('the simulator never stores anything and starts from an empty booklet', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);

    $empty = $this->postJson(UNI_API."/careers/{$career['id']}/simulate-gpa", ['exams' => []])->assertOk()->json('data');
    $first = $this->postJson(UNI_API."/careers/{$career['id']}/simulate-gpa", ['exams' => [['cfu_ects' => 9, 'expected_grade' => 27]]])->assertOk()->json('data');

    expect($empty['current']['weighted_gpa'])->toBeNull()
        ->and($empty['projected']['graduation_base'])->toBeNull()
        ->and($first['projected']['weighted_gpa'])->toEqual(27.0)
        ->and($this->getJson(UNI_API."/careers/{$career['id']}")->json('data.career.weighted_gpa'))->toBeNull();
});

test('a grade that does not exist on the scale is refused', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id']);
    $path = UNI_API."/careers/{$career['id']}/simulate-gpa";

    $this->postJson($path, ['exams' => [['cfu_ects' => 6, 'expected_grade' => 27.5]]])->assertUnprocessable()->assertJsonPath('code', 'invalid_grade');
    $this->postJson($path, ['exams' => [['cfu_ects' => 6, 'expected_grade' => 27, 'cum_laude' => true]]])->assertUnprocessable()->assertJsonPath('code', 'invalid_grade');
    $this->postJson($path, ['exams' => [['cfu_ects' => 0, 'expected_grade' => 27]]])->assertUnprocessable()->assertJsonValidationErrors(['exams.0.cfu_ects']);
    $this->postJson($path, [])->assertUnprocessable()->assertJsonValidationErrors(['exams']);
});

test('the Swiss simulation rounds the final estimate to quarter steps', function (): void {
    uniSetUp($this);
    $program = uniSwissProgram($this);
    $course = uniCourse($this, $program['id'], 'C1', 6, 'CORE');
    $career = uniEnroll($this, $program['id'], ['tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'TI', 'isee_u_value' => null]);
    uniPass($this, $career['id'], $course['id'], 5.5);

    $result = $this->postJson(UNI_API."/careers/{$career['id']}/simulate-gpa", ['exams' => [['cfu_ects' => 6, 'expected_grade' => 6.0], ['cfu_ects' => 6, 'expected_grade' => 4.75]]])->assertOk()->json('data');

    expect($result['scale'])->toBe('CH_1_6')
        ->and($result['projected']['weighted_gpa'])->toEqual(5.417)
        ->and($result['projected']['final_estimate'])->toEqual(['numeric' => 5.5, 'display' => '5.5']);
});
