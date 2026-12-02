<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\UniversitySis\Models\ExamBooking;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TranscriptRecord;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

/**
 * A session of A1 with three booked students.
 *
 * @return array{c: array<string, mixed>, session: array<string, mixed>, students: list<array<string, mixed>>, bookings: list<array<string, mixed>>}
 */
function uniBookedSession(object $test, int $students = 3): array
{
    $c = uniCurriculum($test);
    $session = uniSession($test, $c['a1']['id'], ['commission_president_id' => $test->actor->id]);
    $list = [];
    $bookings = [];

    for ($i = 0; $i < $students; $i++) {
        $career = uniBookableStudent($test, $c['program']['id'], [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']], $c['a1']['id']);
        $bookings[] = $test->postJson(UNI_API."/exam-sessions/{$session['id']}/bookings", ['career_id' => $career['id']])->assertCreated()->json('data');
        $list[] = $career;
    }

    return ['c' => $c, 'session' => $session, 'students' => $list, 'bookings' => $bookings];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniSignature(array $overrides = []): array
{
    return array_merge(['signer_name' => 'Prof. Anna Neri', 'certificate_serial' => '5A:3C:11', 'certificate_issuer' => 'InfoCert Qualified CA', 'confirm' => true], $overrides);
}

test('the teacher enters Italian grades from 18 to 30 with honours only on 30', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 2);
    $path = UNI_API."/exam-sessions/{$s['session']['id']}/grades";

    $this->putJson($path, ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 31]]])->assertUnprocessable()->assertJsonPath('code', 'invalid_grade');
    $this->putJson($path, ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 27, 'cum_laude' => true]]])->assertUnprocessable()->assertJsonPath('code', 'invalid_grade');

    $graded = $this->putJson($path, ['grades' => [
        ['booking_id' => $s['bookings'][0]['id'], 'grade' => 30, 'cum_laude' => true],
        ['booking_id' => $s['bookings'][1]['id'], 'grade' => 15],
    ]])->assertOk()->json('data');

    expect($graded[0]['grade_label'])->toBe('30L')->and($graded[0]['is_passed'])->toBeTrue()
        ->and($graded[1]['grade_label'])->toBe('15')->and($graded[1]['is_passed'])->toBeFalse();
    $listed = $this->getJson(UNI_API."/exam-sessions/{$s['session']['id']}/bookings")->assertOk()->assertJsonCount(2, 'data');

    expect($listed->json('data.0.student.matricola_number'))->toStartWith('M2025');
});

test('the grades cannot be published while a booked student has no grade', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 2);
    $this->putJson(UNI_API."/exam-sessions/{$s['session']['id']}/grades", ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 25]]])->assertOk();

    $this->postJson(UNI_API."/exam-sessions/{$s['session']['id']}/publish-grades")->assertUnprocessable()->assertJsonPath('code', 'grades_missing');
    $this->putJson(UNI_API."/exam-sessions/{$s['session']['id']}/grades", ['grades' => [['booking_id' => $s['bookings'][1]['id'], 'grade' => null]]])->assertOk()->assertJsonPath('data.0.is_passed', false);
    $this->postJson(UNI_API."/exam-sessions/{$s['session']['id']}/publish-grades")->assertOk()->assertJsonPath('data.status', 'grades_published');
});

test('publishing opens the decision window for the passed grades and finalizes the failed ones', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 2);
    $this->putJson(UNI_API."/exam-sessions/{$s['session']['id']}/grades", ['grades' => [
        ['booking_id' => $s['bookings'][0]['id'], 'grade' => 28], ['booking_id' => $s['bookings'][1]['id'], 'grade' => 12],
    ]])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$s['session']['id']}/publish-grades")->assertOk();

    $passed = ExamBooking::query()->findOrFail($s['bookings'][0]['id']);
    $failed = ExamBooking::query()->findOrFail($s['bookings'][1]['id']);

    expect($passed->student_decision->value)->toBe('pending')
        ->and($passed->decision_deadline_at?->toDateTimeString())->toBe('2026-03-17 09:00:00')
        ->and($failed->booking_status->value)->toBe('closed')
        ->and($failed->decision_deadline_at)->toBeNull();
    $this->putJson(UNI_API."/exam-sessions/{$s['session']['id']}/grades", ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 30]]])->assertUnprocessable()->assertJsonPath('code', 'grades_already_published');
    $this->putJson(UNI_API."/exam-sessions/{$s['session']['id']}", ['session_name' => 'Late'])->assertUnprocessable()->assertJsonPath('code', 'session_locked');
});

test('the minutes are sealed, the accepted grades enter the booklet and the averages are recomputed', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 3);
    $session = $s['session']['id'];
    $this->putJson(UNI_API."/exam-sessions/{$session}/grades", ['grades' => [
        ['booking_id' => $s['bookings'][0]['id'], 'grade' => 28], ['booking_id' => $s['bookings'][1]['id'], 'grade' => 30, 'cum_laude' => true], ['booking_id' => $s['bookings'][2]['id'], 'grade' => 15],
    ]])->assertOk();

    $this->postJson(UNI_API."/exam-sessions/{$session}/close-minutes", uniSignature())->assertUnprocessable()->assertJsonPath('code', 'session_not_published');
    $this->postJson(UNI_API."/exam-sessions/{$session}/publish-grades")->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/close-minutes", uniSignature())->assertUnprocessable()->assertJsonPath('code', 'decisions_pending');

    $this->postJson(UNI_API."/bookings/{$s['bookings'][0]['id']}/decision", ['decision' => 'accepted'])->assertOk()->assertJsonPath('data.student_decision', 'accepted');
    $this->postJson(UNI_API."/bookings/{$s['bookings'][1]['id']}/decision", ['decision' => 'rejected'])->assertOk()->assertJsonPath('data.student_decision', 'rejected');
    $this->postJson(UNI_API."/exam-sessions/{$session}/close-minutes", uniSignature(['confirm' => false]))->assertUnprocessable()->assertJsonValidationErrors(['confirm']);

    $closed = $this->postJson(UNI_API."/exam-sessions/{$session}/close-minutes", uniSignature())->assertOk()->assertJsonPath('data.status', 'minutes_closed_feq')->json('data');

    expect($closed['feq_signature_hash'])->toMatch('/^[0-9a-f]{64}$/')
        ->and($closed['feq_signer_certificate_meta'])->toMatchArray(['standard' => 'FEQ', 'name' => 'Prof. Anna Neri', 'certificate_serial' => '5A:3C:11']);

    $records = TranscriptRecord::query()->where('course_module_id', $s['c']['a1']['id'])->get();

    expect($records)->toHaveCount(1)
        ->and($records[0]->student_career_id)->toBe($s['students'][0]['id'])
        ->and($records[0]->grade_display)->toBe('28')
        ->and($records[0]->origin->value)->toBe('exam_minutes')
        ->and($records[0]->feq_verification_hash)->toBe($closed['feq_signature_hash'])
        ->and($records[0]->exam_session_id)->toBe($session);

    $career = StudentCareer::query()->findOrFail($s['students'][0]['id']);

    expect((float) $career->weighted_gpa)->toEqual(28.0)
        ->and((float) $career->arithmetic_gpa)->toEqual(28.0)
        ->and($career->earned_credits_cfu_ects)->toBe(12)
        ->and((float) $career->projected_graduation_base)->toBe(round(28 / 30 * 110 + 2, 2))
        ->and(StudentCareer::query()->findOrFail($s['students'][1]['id'])->earned_credits_cfu_ects)->toBe(0)
        ->and(ExamBooking::query()->where('exam_session_id', $session)->where('booking_status', 'closed')->count())->toBe(3);
});

test('the seal proves the minutes were not altered after the signature', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 1);
    $session = $s['session']['id'];
    $this->putJson(UNI_API."/exam-sessions/{$session}/grades", ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 26]]])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/publish-grades")->assertOk();
    $this->postJson(UNI_API."/bookings/{$s['bookings'][0]['id']}/decision", ['decision' => 'accepted'])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/close-minutes", uniSignature())->assertOk();

    $this->getJson(UNI_API."/exam-sessions/{$session}/verify-seal")->assertOk()->assertJsonPath('data.valid', true);

    ExamBooking::query()->whereKey($s['bookings'][0]['id'])->update(['grade_label' => '30']);

    $this->getJson(UNI_API."/exam-sessions/{$session}/verify-seal")->assertOk()->assertJsonPath('data.valid', false);
});

test('a silent student accepts the grade when the window ends and the minutes can then be closed', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 1);
    $session = $s['session']['id'];
    $this->putJson(UNI_API."/exam-sessions/{$session}/grades", ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 24]]])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/publish-grades")->assertOk();

    $this->travelTo('2026-03-18 10:00:00');
    $this->postJson(UNI_API."/bookings/{$s['bookings'][0]['id']}/decision", ['decision' => 'accepted'])->assertUnprocessable()->assertJsonPath('code', 'decision_window_closed');
    $this->postJson(UNI_API."/exam-sessions/{$session}/close-minutes", uniSignature())->assertOk();

    expect(ExamBooking::query()->findOrFail($s['bookings'][0]['id'])->student_decision->value)->toBe('auto_accepted_silent_consent')
        ->and(TranscriptRecord::query()->where('student_career_id', $s['students'][0]['id'])->count())->toBe(1);
});

test('the silent consent can also be applied on demand', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 2);
    $session = $s['session']['id'];
    $this->putJson(UNI_API."/exam-sessions/{$session}/grades", ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 24], ['booking_id' => $s['bookings'][1]['id'], 'grade' => 25]]])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/publish-grades")->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/apply-silent-consent")->assertOk()->assertJsonPath('data.accepted', 0);

    $this->travelTo('2026-03-20 10:00:00');
    $this->postJson(UNI_API."/exam-sessions/{$session}/apply-silent-consent")->assertOk()->assertJsonPath('data.accepted', 2);
});

test('a decision is allowed once and only on a published passing grade', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 1);
    $session = $s['session']['id'];
    $decision = fn (string $value) => $this->postJson(UNI_API."/bookings/{$s['bookings'][0]['id']}/decision", ['decision' => $value]);
    $this->putJson(UNI_API."/exam-sessions/{$session}/grades", ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 22]]])->assertOk();

    $decision('accepted')->assertUnprocessable()->assertJsonPath('code', 'decision_not_allowed');
    $this->postJson(UNI_API."/exam-sessions/{$session}/publish-grades")->assertOk();
    $decision('maybe')->assertUnprocessable()->assertJsonValidationErrors(['decision']);
    $decision('accepted')->assertOk();
    $decision('rejected')->assertUnprocessable()->assertJsonPath('code', 'decision_not_allowed');
});

test('a rejected grade is not recorded and the student can book the exam again', function (): void {
    uniSetUp($this);
    $s = uniBookedSession($this, 1);
    $session = $s['session']['id'];
    $this->putJson(UNI_API."/exam-sessions/{$session}/grades", ['grades' => [['booking_id' => $s['bookings'][0]['id'], 'grade' => 19]]])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/publish-grades")->assertOk();
    $this->postJson(UNI_API."/bookings/{$s['bookings'][0]['id']}/decision", ['decision' => 'rejected'])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session}/close-minutes", uniSignature())->assertOk();

    expect(TranscriptRecord::query()->count())->toBe(0);

    $next = uniSession($this, $s['c']['a1']['id'], ['exam_date' => '2026-09-10 09:00:00']);
    $this->postJson(UNI_API."/exam-sessions/{$next['id']}/bookings", ['career_id' => $s['students'][0]['id']])->assertCreated();
});

test('the Swiss scale accepts quarter steps and 4.0 passes', function (): void {
    uniSetUp($this);
    $program = uniSwissProgram($this, ['required_credits_cfu_ects' => 12, 'credit_rules' => [['category' => 'CORE', 'min' => 6]]]);
    $c1 = uniCourse($this, $program['id'], 'C1', 6, 'CORE');
    $c2 = uniCourse($this, $program['id'], 'C2', 6, 'CORE');
    $students = [];
    $session = uniSession($this, $c1['id'], ['commission_president_id' => $this->actor->id]);
    $bookings = [];

    foreach ([0, 1] as $i) {
        $career = uniEnroll($this, $program['id'], ['tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'TI', 'isee_u_value' => null]);
        uniApprovedPlan($this, $career['id'], [$c1['id'], $c2['id']]);
        uniSurvey($this, $career['id'], $c1['id']);
        $bookings[$i] = $this->postJson(UNI_API."/exam-sessions/{$session['id']}/bookings", ['career_id' => $career['id']])->assertCreated()->json('data');
        $students[$i] = $career;
    }

    $path = UNI_API."/exam-sessions/{$session['id']}/grades";
    $this->putJson($path, ['grades' => [['booking_id' => $bookings[0]['id'], 'grade' => 5.6]]])->assertUnprocessable()->assertJsonPath('code', 'invalid_grade');
    $this->putJson($path, ['grades' => [['booking_id' => $bookings[0]['id'], 'grade' => 5.75], ['booking_id' => $bookings[1]['id'], 'grade' => 3.75]]])->assertOk()
        ->assertJsonPath('data.0.grade_label', '5.75')->assertJsonPath('data.0.is_passed', true)->assertJsonPath('data.1.is_passed', false);
    $this->postJson(UNI_API."/exam-sessions/{$session['id']}/publish-grades")->assertOk();
    $this->postJson(UNI_API."/bookings/{$bookings[0]['id']}/decision", ['decision' => 'accepted'])->assertOk();
    $this->postJson(UNI_API."/exam-sessions/{$session['id']}/close-minutes", uniSignature())->assertOk();

    expect(TranscriptRecord::query()->firstOrFail()->grade_display)->toBe('5.75')
        ->and((float) StudentCareer::query()->findOrFail($students[0]['id'])->weighted_gpa)->toEqual(5.75);
});
