<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TranscriptRecord;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $c
 * @return array<string, mixed>
 */
function uniOla(array $c): array
{
    return [
        'start_date' => '2026-09-01', 'end_date' => '2027-01-31',
        'host_courses' => [['code' => 'H-MATH', 'name' => 'Calculus', 'ects' => 6], ['code' => 'H-PHY', 'name' => 'Physics', 'ects' => 6]],
        'mappings' => [['host_code' => 'H-MATH', 'home_course_id' => $c['a1']['id']], ['host_code' => 'H-PHY', 'home_course_id' => $c['b1']['id']]],
    ];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniProposal(array $c, array $overrides = []): array
{
    return array_merge(['programme' => 'ERASMUS_PLUS', 'host_institution_name' => 'Technische Universität München', 'host_country' => 'de', 'academic_year' => '2026/2027', 'semester' => 1, 'ola' => uniOla($c)], $overrides);
}

test('a learning agreement goes from draft to approved', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);

    $agreement = $this->postJson(UNI_API."/careers/{$career['id']}/mobility", uniProposal($c))->assertCreated()->assertJsonPath('data.status', 'draft')->assertJsonPath('data.host_country', 'DE')->json('data');

    $this->postJson(UNI_API."/mobility/{$agreement['id']}/approve")->assertUnprocessable()->assertJsonPath('code', 'mobility_invalid_state');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/submit")->assertOk()->assertJsonPath('data.status', 'submitted');
    $this->getJson(UNI_API.'/mobility?status=submitted')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/approve")->assertOk()->assertJsonPath('data.status', 'approved');
    $this->getJson(UNI_API."/careers/{$career['id']}/mobility")->assertOk()->assertJsonCount(1, 'data');
});

test('a rejected agreement keeps the reason and can be submitted again', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $agreement = $this->postJson(UNI_API."/careers/{$career['id']}/mobility", uniProposal($c))->assertCreated()->json('data');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/submit")->assertOk();

    $this->postJson(UNI_API."/mobility/{$agreement['id']}/reject", ['reason' => 'Too few credits'])->assertOk()->assertJsonPath('data.status', 'rejected')->assertJsonPath('data.rejection_reason', 'Too few credits');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/submit")->assertOk()->assertJsonPath('data.status', 'submitted');
});

test('the agreement needs host courses mapped to courses of the own program', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $other = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $path = UNI_API."/careers/{$career['id']}/mobility";

    $this->postJson($path, uniProposal($c, ['ola' => ['host_courses' => [['code' => 'X', 'name' => 'X', 'ects' => 6]], 'mappings' => [['host_code' => 'Y', 'home_course_id' => $c['a1']['id']]]]]))
        ->assertUnprocessable()->assertJsonPath('code', 'ola_mapping_unknown_host_course');
    $this->postJson($path, uniProposal($c, ['ola' => ['host_courses' => [['code' => 'X', 'name' => 'X', 'ects' => 6]], 'mappings' => [['host_code' => 'X', 'home_course_id' => $other['a1']['id']]]]]))
        ->assertUnprocessable()->assertJsonPath('code', 'course_other_program');
    $this->postJson($path, uniProposal($c, ['ola' => ['host_courses' => [], 'mappings' => []]]))->assertUnprocessable()->assertJsonValidationErrors(['ola.host_courses']);
});

test('SEMP is reserved for Swiss programs', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);

    $this->postJson(UNI_API."/careers/{$career['id']}/mobility", uniProposal($c, ['programme' => 'SEMP_CH']))->assertUnprocessable()->assertJsonPath('code', 'semp_requires_swiss_program');
});

test('the transcript of records is converted into Italian grades and recorded as a recognition', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $agreement = $this->postJson(UNI_API."/careers/{$career['id']}/mobility", uniProposal($c))->assertCreated()->json('data');
    $tor = ['issued_at' => '2027-02-10', 'courses' => [
        ['host_code' => 'H-MATH', 'name' => 'Calculus', 'ects' => 6, 'ects_grade' => 'A'],
        ['host_code' => 'H-PHY', 'name' => 'Physics', 'ects' => 6, 'ects_grade' => 'F'],
        ['host_code' => 'H-ART', 'name' => 'Art', 'ects' => 3, 'ects_grade' => 'B'],
    ]];

    $this->postJson(UNI_API."/mobility/{$agreement['id']}/tor", $tor)->assertUnprocessable()->assertJsonPath('code', 'mobility_invalid_state');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/submit")->assertOk();
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/approve")->assertOk();
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/recognize")->assertUnprocessable()->assertJsonPath('code', 'mobility_invalid_state');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/tor", ['courses' => [['host_code' => 'H-MATH', 'ects' => 6, 'ects_grade' => 'Z']]])->assertUnprocessable()->assertJsonValidationErrors(['courses.0.ects_grade']);
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/tor", $tor)->assertOk()->assertJsonPath('data.status', 'ongoing');

    $result = $this->postJson(UNI_API."/mobility/{$agreement['id']}/recognize")->assertOk()->assertJsonPath('data.agreement.status', 'completed')->json('data');

    expect($result['recognized'])->toHaveCount(1)
        ->and($result['recognized'][0])->toMatchArray(['host_code' => 'H-MATH', 'home_code' => 'A1', 'ects_grade' => 'A', 'grade' => 30.0, 'credits' => 12])
        ->and(array_column($result['skipped'], 'reason', 'host_code'))->toBe(['H-PHY' => 'failed', 'H-ART' => 'not_in_learning_agreement']);

    $record = TranscriptRecord::query()->where('student_career_id', $career['id'])->firstOrFail();

    expect($record->origin->value)->toBe('erasmus_semp_recognition')->and($record->grade_display)->toBe('30')
        ->and(StudentCareer::query()->findOrFail($career['id'])->earned_credits_cfu_ects)->toBe(12);
});

test('an agreement can bring its own conversion table', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $agreement = $this->postJson(UNI_API."/careers/{$career['id']}/mobility", uniProposal($c, ['ects_grade_conversion_table' => ['A' => 29, 'B' => 27, 'C' => 24, 'D' => 21, 'E' => 18, 'F' => 0]]))->assertCreated()->json('data');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/submit")->assertOk();
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/approve")->assertOk();
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/tor", ['courses' => [['host_code' => 'H-MATH', 'ects' => 6, 'ects_grade' => 'A']]])->assertOk();

    $this->postJson(UNI_API."/mobility/{$agreement['id']}/recognize")->assertOk()->assertJsonPath('data.recognized.0.grade', 29.0);
});

test('a Swiss SEMP stay converts to the 1 to 6 scale', function (): void {
    uniSetUp($this);
    $program = uniSwissProgram($this);
    $course = uniCourse($this, $program['id'], 'C1', 6, 'CORE');
    $career = uniEnroll($this, $program['id'], ['tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'TI', 'isee_u_value' => null]);
    $agreement = $this->postJson(UNI_API."/careers/{$career['id']}/mobility", [
        'programme' => 'SEMP_CH', 'host_institution_name' => 'Université de Genève', 'host_country' => 'CH', 'academic_year' => '2026/2027',
        'ola' => ['host_courses' => [['code' => 'G-1', 'name' => 'Algorithms', 'ects' => 6]], 'mappings' => [['host_code' => 'G-1', 'home_course_id' => $course['id']]]],
    ])->assertCreated()->json('data');
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/submit")->assertOk();
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/approve")->assertOk();
    $this->postJson(UNI_API."/mobility/{$agreement['id']}/tor", ['courses' => [['host_code' => 'G-1', 'ects' => 6, 'ects_grade' => 'B']]])->assertOk();

    $this->postJson(UNI_API."/mobility/{$agreement['id']}/recognize")->assertOk()->assertJsonPath('data.recognized.0.grade', 5.5);
    expect(TranscriptRecord::query()->firstOrFail()->grade_display)->toBe('5.5');
});
