<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\UniversitySis\Models\AnvurSurvey;
use Modules\UniversitySis\Models\AnvurSurveyResponse;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $response
 * @return array<string, bool>
 */
function uniChecks(array $response): array
{
    return array_column($response['context']['checks'], 'passed', 'check');
}

test('a student cannot book until the plan, the prerequisites and the survey are in place', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $session = uniSession($this, $c['a2']['id']);
    $ids = [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']];
    $book = fn () => $this->postJson(UNI_API."/exam-sessions/{$session['id']}/bookings", ['career_id' => $career['id']]);

    $none = $book()->assertUnprocessable()->assertJsonPath('code', 'booking_not_eligible')->json();

    expect(uniChecks($none))->toBe(['study_plan' => false, 'prerequisites' => false, 'tuition_regularity' => true, 'anvur_survey' => false])
        ->and($none['context']['checks'][1]['params']['courses'])->toBe('A1');

    uniApprovedPlan($this, $career['id'], $ids);
    expect(uniChecks($book()->assertUnprocessable()->json()))->toBe(['study_plan' => true, 'prerequisites' => false, 'tuition_regularity' => true, 'anvur_survey' => false]);

    uniPass($this, $career['id'], $c['a1']['id'], 27);
    expect(uniChecks($book()->assertUnprocessable()->json()))->toBe(['study_plan' => true, 'prerequisites' => true, 'tuition_regularity' => true, 'anvur_survey' => false]);

    uniSurvey($this, $career['id'], $c['a2']['id']);
    $book()->assertCreated()->assertJsonPath('data.booking_status', 'booked')->assertJsonPath('data.anvur_survey_completed', true);
    $this->getJson(UNI_API."/exam-sessions/{$session['id']}/eligibility?career_id={$career['id']}")->assertOk()->assertJsonPath('data.eligible', true);
});

test('an attendance prerequisite is met by the approved plan without passing the exam', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $this->postJson(UNI_API.'/prerequisites', ['course_module_id' => $c['a2']['id'], 'prerequisite_course_module_id' => $c['a1']['id'], 'rule_type' => 'attendance_only'])->assertCreated();
    $career = uniBookableStudent($this, $c['program']['id'], [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']], $c['a2']['id']);
    $session = uniSession($this, $c['a2']['id']);

    $this->postJson(UNI_API."/exam-sessions/{$session['id']}/bookings", ['career_id' => $career['id']])->assertCreated();
});

test('an overdue installment is an administrative hold that blocks the booking', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniBookableStudent($this, $c['program']['id'], [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']], $c['b1']['id']);
    $session = uniSession($this, $c['b1']['id']);
    $this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2024/2025', 'study_year' => 1])->assertCreated();

    $response = $this->postJson(UNI_API."/exam-sessions/{$session['id']}/bookings", ['career_id' => $career['id']])->assertUnprocessable()->json();

    expect(uniChecks($response)['tuition_regularity'])->toBeFalse()
        ->and($response['context']['checks'][2]['reason'])->toBe('overdue_installments')
        ->and($response['context']['checks'][2]['params']['count'])->toBe(2);
});

test('the exam board lists the open sessions of the program with the live checks and the own booking', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniBookableStudent($this, $c['program']['id'], [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']], $c['a1']['id']);
    $open = uniSession($this, $c['a1']['id']);
    $locked = uniSession($this, $c['a2']['id'], ['exam_date' => '2026-06-20 09:00:00']);

    $board = $this->getJson(UNI_API."/careers/{$career['id']}/exam-board")->assertOk()->json('data');

    expect($board)->toHaveCount(2)
        ->and(array_column(array_column($board, 'session'), 'id'))->toBe([$open['id'], $locked['id']])
        ->and($board[0]['eligibility']['eligible'])->toBeTrue()
        ->and($board[0]['booking'])->toBeNull()
        ->and($board[1]['eligibility']['eligible'])->toBeFalse();

    $this->postJson(UNI_API."/exam-sessions/{$open['id']}/bookings", ['career_id' => $career['id']])->assertCreated();

    expect($this->getJson(UNI_API."/careers/{$career['id']}/exam-board")->json('data.0.booking.booking_status'))->toBe('booked');
});

test('a booking is unique, can be cancelled and booked again, and a passed exam cannot be booked', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniBookableStudent($this, $c['program']['id'], [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']], $c['a1']['id']);
    $session = uniSession($this, $c['a1']['id']);
    $path = UNI_API."/exam-sessions/{$session['id']}/bookings";

    $booking = $this->postJson($path, ['career_id' => $career['id']])->assertCreated()->json('data');
    $this->postJson($path, ['career_id' => $career['id']])->assertUnprocessable()->assertJsonPath('code', 'already_booked');
    $this->deleteJson(UNI_API."/bookings/{$booking['id']}")->assertOk()->assertJsonPath('data.booking_status', 'cancelled');
    $this->postJson($path, ['career_id' => $career['id']])->assertCreated()->assertJsonPath('data.id', $booking['id'])->assertJsonPath('data.booking_status', 'booked');

    $this->postJson(UNI_API."/exam-sessions/{$session['id']}/close-booking")->assertOk()->assertJsonPath('data.status', 'closed_booking');
    $this->postJson($path, ['career_id' => $career['id']])->assertUnprocessable()->assertJsonPath('code', 'session_booking_closed');

    uniPass($this, $career['id'], $c['b1']['id'], 30);
    $other = uniSession($this, $c['b1']['id']);
    $this->postJson(UNI_API."/exam-sessions/{$other['id']}/bookings", ['career_id' => $career['id']])->assertUnprocessable()->assertJsonPath('code', 'course_already_passed');
});

test('only a student with an active career can book', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniBookableStudent($this, $c['program']['id'], [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']], $c['a1']['id']);
    $session = uniSession($this, $c['a1']['id']);
    $this->postJson(UNI_API."/careers/{$career['id']}/status", ['status' => 'suspended'])->assertOk();

    $this->postJson(UNI_API."/exam-sessions/{$session['id']}/bookings", ['career_id' => $career['id']])->assertUnprocessable()->assertJsonPath('code', 'career_not_active');
});

test('the teaching survey is anonymous: the completion is linked to the student, the answers are not', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);

    uniSurvey($this, $career['id'], $c['a1']['id']);

    expect(AnvurSurvey::query()->count())->toBe(1)
        ->and(AnvurSurveyResponse::query()->count())->toBe(1)
        ->and(array_keys(AnvurSurveyResponse::query()->firstOrFail()->getAttributes()))->not->toContain('student_career_id');
    $this->postJson(UNI_API."/careers/{$career['id']}/anvur-surveys", ['course_module_id' => $c['a1']['id'], 'academic_year' => '2025/2026', 'answers' => ['clarity' => 5]])->assertUnprocessable()->assertJsonPath('code', 'survey_already_completed');
    $this->postJson(UNI_API."/careers/{$career['id']}/anvur-surveys", ['course_module_id' => $c['a1']['id'], 'academic_year' => '2026/2027', 'answers' => []])->assertUnprocessable()->assertJsonValidationErrors(['answers']);

    $other = uniCurriculum($this);
    $this->postJson(UNI_API."/careers/{$career['id']}/anvur-surveys", ['course_module_id' => $other['a1']['id'], 'academic_year' => '2025/2026', 'answers' => ['clarity' => 3]])->assertUnprocessable()->assertJsonPath('code', 'course_other_program');
});

test('a session can be changed before the grades are published and deleted only without bookings', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniBookableStudent($this, $c['program']['id'], [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']], $c['a1']['id']);
    $session = uniSession($this, $c['a1']['id'], ['commission_president_id' => $this->actor->id, 'commission_members' => [['name' => 'Prof. Neri', 'role' => 'president'], ['name' => 'Prof. Gallo']]]);

    $this->putJson(UNI_API."/exam-sessions/{$session['id']}", ['course_module_id' => $c['a1']['id'], 'academic_year' => '2025/2026', 'session_name' => 'Winter', 'exam_date' => '2026-07-01 10:00:00', 'room' => 'Room 9'])
        ->assertOk()->assertJsonPath('data.session_name', 'Winter')->assertJsonPath('data.room', 'Room 9')->assertJsonPath('data.commission_members_json.1.name', 'Prof. Gallo');
    $this->postJson(UNI_API."/exam-sessions/{$session['id']}/bookings", ['career_id' => $career['id']])->assertCreated();
    $this->deleteJson(UNI_API."/exam-sessions/{$session['id']}")->assertUnprocessable()->assertJsonPath('code', 'session_has_bookings');

    $empty = uniSession($this, $c['b1']['id']);
    $this->deleteJson(UNI_API."/exam-sessions/{$empty['id']}")->assertOk();
    $this->getJson(UNI_API.'/exam-sessions?upcoming=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.course.code', 'A1');
});
