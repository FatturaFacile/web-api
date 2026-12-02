<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\UniversitySis\Models\CareerEvent;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TranscriptRecord;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

test('a pre-enrolled applicant has no matricola and leaves a pre-enrollment event', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniPreEnroll($this, $c['program']['id'], ['fiscal_code' => 'BNCGLI06C54F205X']);

    expect($career['enrollment_status'])->toBe('pre_enrolled')->and($career['matricola_number'])->toBeNull();
    $this->getJson(UNI_API."/careers/{$career['id']}/events")->assertOk()->assertJsonPath('data.0.event_type', 'pre_enrollment');
    $this->postJson(UNI_API.'/careers', ['first_name' => 'Giulia', 'last_name' => 'Bianchi', 'fiscal_code' => 'BNCGLI06C54F205X', 'degree_program_id' => $c['program']['id'], 'cohort_year' => 2025])
        ->assertUnprocessable()->assertJsonPath('code', 'duplicate_career');
});

test('the ranking admits the best scores within the seats and the younger applicant wins a tie', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $low = uniPreEnroll($this, $program['id'], ['admission_score' => 60, 'birth_date' => '2006-01-01']);
    $older = uniPreEnroll($this, $program['id'], ['admission_score' => 90, 'birth_date' => '2005-01-01']);
    $younger = uniPreEnroll($this, $program['id'], ['admission_score' => 90, 'birth_date' => '2006-06-01']);

    $ranking = $this->postJson(UNI_API.'/careers/rank-admissions', ['degree_program_id' => $program['id'], 'cohort_year' => 2025, 'seats' => 2])->assertOk()->json('data');

    expect(array_column($ranking, 'id'))->toBe([$younger['id'], $older['id'], $low['id']])
        ->and(array_column($ranking, 'admission_rank'))->toBe([1, 2, 3])
        ->and(array_column($ranking, 'enrollment_status'))->toBe(['admission_ranked', 'admission_ranked', 'pre_enrolled']);
});

test('a withdrawal slides the waiting list on the next ranking', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $first = uniPreEnroll($this, $program['id'], ['admission_score' => 95]);
    uniPreEnroll($this, $program['id'], ['admission_score' => 85]);
    $waiting = uniPreEnroll($this, $program['id'], ['admission_score' => 75]);
    $this->postJson(UNI_API.'/careers/rank-admissions', ['degree_program_id' => $program['id'], 'cohort_year' => 2025, 'seats' => 2])->assertOk();

    $this->postJson(UNI_API."/careers/{$first['id']}/status", ['status' => 'withdrawn'])->assertOk();
    $this->postJson(UNI_API.'/careers/rank-admissions', ['degree_program_id' => $program['id'], 'cohort_year' => 2025, 'seats' => 2])->assertOk();

    $this->getJson(UNI_API."/careers/{$waiting['id']}")->assertOk()->assertJsonPath('data.career.enrollment_status', 'admission_ranked')->assertJsonPath('data.career.admission_rank', 2);
});

test('matriculation needs an admission and numbers the students of a cohort in sequence', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $a = uniPreEnroll($this, $program['id'], ['admission_score' => 90]);
    $b = uniPreEnroll($this, $program['id'], ['admission_score' => 80]);

    $this->postJson(UNI_API."/careers/{$a['id']}/matriculate")->assertUnprocessable()->assertJsonPath('code', 'matriculation_requires_admission');
    $this->postJson(UNI_API.'/careers/rank-admissions', ['degree_program_id' => $program['id'], 'cohort_year' => 2025, 'seats' => 10])->assertOk();

    $this->postJson(UNI_API."/careers/{$a['id']}/matriculate")->assertOk()->assertJsonPath('data.matricola_number', 'M2025000001')->assertJsonPath('data.enrollment_status', 'active_in_course');
    $this->postJson(UNI_API."/careers/{$b['id']}/matriculate")->assertOk()->assertJsonPath('data.matricola_number', 'M2025000002');
});

test('the status follows the allowed transitions and every change is in the audit trail', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id']);

    $this->postJson(UNI_API."/careers/{$career['id']}/status", ['status' => 'suspended', 'notes' => 'Military service'])->assertOk()->assertJsonPath('data.enrollment_status', 'suspended');
    $this->postJson(UNI_API."/careers/{$career['id']}/status", ['status' => 'graduated'])->assertUnprocessable()->assertJsonPath('code', 'invalid_status_transition');
    $this->postJson(UNI_API."/careers/{$career['id']}/status", ['status' => 'active_in_course'])->assertOk();
    $this->postJson(UNI_API."/careers/{$career['id']}/status", ['status' => 'withdrawn'])->assertOk();
    $this->postJson(UNI_API."/careers/{$career['id']}/status", ['status' => 'active_in_course'])->assertUnprocessable()->assertJsonPath('code', 'invalid_status_transition');

    $types = collect($this->getJson(UNI_API."/careers/{$career['id']}/events")->json('data'))->pluck('event_type')->all();

    expect($types)->toContain('pre_enrollment', 'admission_ranked', 'matriculation', 'suspension', 'resumption', 'withdrawal');
});

test('the annual renewal moves the student out of course after the standard duration', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this, ['standard_duration_years' => 3])['id']);

    $this->postJson(UNI_API."/careers/{$career['id']}/renew", ['academic_year' => '2027/2028'])->assertOk()->assertJsonPath('data.enrollment_status', 'active_in_course');
    $this->postJson(UNI_API."/careers/{$career['id']}/renew", ['academic_year' => '2028/2029'])->assertOk()->assertJsonPath('data.enrollment_status', 'out_of_course');
    $this->getJson(UNI_API."/careers/{$career['id']}/events")->assertJsonPath('data.0.event_type', 'annual_renewal');
});

test('an incoming transfer validates credits in the booklet and only the graded ones count for the averages', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);

    $this->postJson(UNI_API."/careers/{$career['id']}/transfer-in", [
        'institution' => 'Politecnico di Milano', 'notes' => 'Transfer from the first year',
        'items' => [['course_module_id' => $c['a1']['id'], 'grade' => 27], ['course_module_id' => $c['b1']['id']]],
    ])->assertOk()->assertJsonPath('data.earned_credits_cfu_ects', 24);
    $career = StudentCareer::query()->findOrFail($career['id']);

    expect((float) $career->weighted_gpa)->toEqual(27.0)->and((float) $career->arithmetic_gpa)->toEqual(27.0);

    $records = TranscriptRecord::query()->where('student_career_id', $career['id'])->get();

    expect($records)->toHaveCount(2)
        ->and($records->pluck('origin')->map->value->unique()->all())->toBe(['transfer_validation'])
        ->and($records->firstWhere('course_module_id', $c['b1']['id'])->grade_display)->toBe('PASS');

    $event = CareerEvent::query()->where('student_career_id', $career['id'])->where('event_type', 'incoming_transfer')->firstOrFail();

    expect($event->validated_credits)->toBe(24)->and($event->counterpart_institution)->toBe('Politecnico di Milano');
    $this->postJson(UNI_API."/careers/{$career['id']}/transfer-in", ['institution' => 'X', 'items' => [['course_module_id' => $c['a1']['id'], 'grade' => 25]]])->assertUnprocessable()->assertJsonPath('code', 'course_already_recorded');
    $this->postJson(UNI_API."/careers/{$career['id']}/transfer-in", ['institution' => 'X', 'items' => [['course_module_id' => $c['a2']['id'], 'grade' => 12]]])->assertUnprocessable()->assertJsonPath('code', 'invalid_grade');
});

test('an outgoing transfer closes the career with the destination and the credits earned', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    uniPass($this, $career['id'], $c['a1']['id'], 30, true);

    $this->postJson(UNI_API."/careers/{$career['id']}/transfer-out", ['institution' => 'Università di Bologna'])->assertOk()->assertJsonPath('data.enrollment_status', 'transferred');

    $event = CareerEvent::query()->where('student_career_id', $career['id'])->where('event_type', 'outgoing_transfer')->firstOrFail();

    expect($event->counterpart_institution)->toBe('Università di Bologna')->and($event->validated_credits)->toBe(12);
});

test('switching program moves the recognized exams to the courses of the new program', function (): void {
    uniSetUp($this);
    $old = uniCurriculum($this);
    $new = uniCurriculum($this);
    $career = uniEnroll($this, $old['program']['id']);
    uniPass($this, $career['id'], $old['a1']['id'], 26);

    $this->postJson(UNI_API."/careers/{$career['id']}/switch-program", ['degree_program_id' => $new['program']['id'], 'recognitions' => [['from_course_id' => $old['a1']['id'], 'to_course_id' => $new['a1']['id']]]])
        ->assertOk()->assertJsonPath('data.degree_program_id', $new['program']['id'])->assertJsonPath('data.earned_credits_cfu_ects', 12);

    expect(TranscriptRecord::query()->where('student_career_id', $career['id'])->value('course_module_id'))->toBe($new['a1']['id']);
    $this->postJson(UNI_API."/careers/{$career['id']}/switch-program", ['degree_program_id' => $new['program']['id']])->assertUnprocessable()->assertJsonPath('code', 'same_program');
});

test('the personal and tax data of a career can be corrected', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $career = uniPreEnroll($this, $program['id']);

    $this->putJson(UNI_API."/careers/{$career['id']}", ['first_name' => 'Giulia', 'last_name' => 'Rossi', 'degree_program_id' => $program['id'], 'cohort_year' => 2025, 'isee_u_value' => 25000, 'isee_u_protocol_inps' => 'INPS-1'])
        ->assertOk()->assertJsonPath('data.last_name', 'Rossi')->assertJsonPath('data.isee_u_protocol_inps', 'INPS-1');

    expect(StudentCareer::query()->count())->toBe(1)->and((float) StudentCareer::query()->firstOrFail()->isee_u_value)->toEqual(25000.0);
});

test('the list of careers filters by status and searches by name', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    uniPreEnroll($this, $program['id'], ['last_name' => 'Verdi']);
    uniEnroll($this, $program['id'], ['last_name' => 'Neri']);

    $this->getJson(UNI_API.'/careers?enrollment_status=pre_enrolled')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(UNI_API.'/careers?q=neri')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.last_name', 'Neri');
    $this->getJson(UNI_API.'/dashboard')->assertOk()->assertJsonPath('data.students_active', 1);
});
