<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

test('the preview shows the progress per group, the diagnostics and the locks of the prerequisites', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);

    $preview = $this->postJson(UNI_API."/careers/{$career['id']}/study-plans/preview", ['course_ids' => [$c['a2']['id'], $c['b1']['id']]])->assertOk()->json('data');
    $codes = array_column($preview['diagnostics'], 'code');

    expect($preview['valid'])->toBeFalse()
        ->and($preview['total_credits'])->toBe(18)
        ->and($codes)->toContain('total_credits_below_required', 'category_below_minimum', 'mandatory_course_missing', 'prerequisite_not_in_plan')
        ->and($preview['categories'][0])->toMatchArray(['category' => 'TAF_A', 'credits' => 6, 'min' => 18, 'status' => 'below_minimum'])
        ->and($preview['locks'])->toHaveKey($c['a2']['id'])
        ->and($preview['locks'][$c['a2']['id']][0])->toBe(['prerequisite_course_id' => $c['a1']['id'], 'rule_type' => 'blocking_pass']);
});

test('after the prerequisite is passed the lock is gone and its credits count for the plan', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    uniPass($this, $career['id'], $c['a1']['id'], 27);

    $preview = $this->postJson(UNI_API."/careers/{$career['id']}/study-plans/preview", ['course_ids' => [$c['a2']['id'], $c['b1']['id']]])->assertOk()->json('data');

    expect($preview['valid'])->toBeTrue()
        ->and($preview['total_credits'])->toBe(30)
        ->and($preview['locks'])->toBe([])
        ->and($preview['passed_course_ids'])->toBe([$c['a1']['id']]);
});

test('a plan is drafted, submitted and approved', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $ids = [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']];

    $plan = $this->postJson(UNI_API."/careers/{$career['id']}/study-plans", ['academic_year' => '2025/2026', 'curriculum' => 'Software', 'course_ids' => $ids])
        ->assertCreated()->assertJsonPath('data.status', 'draft')->assertJsonPath('data.total_credits', 30)->json('data');

    $this->postJson(UNI_API."/study-plans/{$plan['id']}/submit")->assertOk()->assertJsonPath('data.status', 'submitted');
    $this->getJson(UNI_API.'/study-plans?status=submitted')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson(UNI_API."/study-plans/{$plan['id']}/approve")->assertOk()->assertJsonPath('data.status', 'approved');
    $this->getJson(UNI_API."/careers/{$career['id']}/study-plans")->assertOk()->assertJsonPath('data.0.status', 'approved');
});

test('an invalid plan cannot be submitted and the diagnostics explain why', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $plan = $this->postJson(UNI_API."/careers/{$career['id']}/study-plans", ['academic_year' => '2025/2026', 'course_ids' => [$c['a1']['id']]])->assertCreated()->json('data');

    $response = $this->postJson(UNI_API."/study-plans/{$plan['id']}/submit")->assertUnprocessable()->assertJsonPath('code', 'plan_invalid');

    expect(array_column($response->json('context.diagnostics'), 'code'))->toContain('total_credits_below_required');
});

test('a rejected plan comes back to the student with the reason and can be corrected and resubmitted', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $ids = [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']];
    $plan = $this->postJson(UNI_API."/careers/{$career['id']}/study-plans", ['academic_year' => '2025/2026', 'course_ids' => $ids])->assertCreated()->json('data');
    $this->postJson(UNI_API."/study-plans/{$plan['id']}/submit")->assertOk();

    $this->postJson(UNI_API."/study-plans/{$plan['id']}/reject", [])->assertUnprocessable()->assertJsonValidationErrors(['reason']);
    $this->postJson(UNI_API."/study-plans/{$plan['id']}/reject", ['reason' => 'Choose the English curriculum'])->assertOk()->assertJsonPath('data.status', 'rejected')->assertJsonPath('data.rejection_reason', 'Choose the English curriculum');
    $this->putJson(UNI_API."/study-plans/{$plan['id']}", ['course_ids' => $ids, 'curriculum' => 'English'])->assertOk()->assertJsonPath('data.status', 'draft')->assertJsonPath('data.rejection_reason', null);
    $this->postJson(UNI_API."/study-plans/{$plan['id']}/submit")->assertOk();
    $this->postJson(UNI_API."/study-plans/{$plan['id']}/approve")->assertOk();
});

test('a submitted or approved plan is locked and only one plan exists per academic year', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $ids = [$c['a1']['id'], $c['a2']['id'], $c['b1']['id']];
    $plan = uniApprovedPlan($this, $career['id'], $ids);

    $this->putJson(UNI_API."/study-plans/{$plan['id']}", ['course_ids' => [$c['a1']['id']]])->assertUnprocessable()->assertJsonPath('code', 'plan_locked');
    $this->postJson(UNI_API."/study-plans/{$plan['id']}/submit")->assertUnprocessable()->assertJsonPath('code', 'plan_locked');
    $this->postJson(UNI_API."/study-plans/{$plan['id']}/approve")->assertUnprocessable()->assertJsonPath('code', 'plan_not_submitted');
    $this->postJson(UNI_API."/careers/{$career['id']}/study-plans", ['academic_year' => '2025/2026', 'course_ids' => $ids])->assertUnprocessable()->assertJsonPath('code', 'plan_exists_for_year');
    $this->postJson(UNI_API."/careers/{$career['id']}/study-plans", ['academic_year' => '2026/2027', 'course_ids' => $ids])->assertCreated();
});

test('the plan of a withdrawn student is refused', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    $this->postJson(UNI_API."/careers/{$career['id']}/status", ['status' => 'withdrawn'])->assertOk();

    $this->postJson(UNI_API."/careers/{$career['id']}/study-plans", ['academic_year' => '2025/2026', 'course_ids' => [$c['a1']['id']]])->assertUnprocessable()->assertJsonPath('code', 'career_not_active');
});

test('the catalog of a career lists the courses, the prerequisites and the passed exams', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    uniPass($this, $career['id'], $c['a1']['id'], 24);

    $this->getJson(UNI_API."/careers/{$career['id']}/catalog")->assertOk()
        ->assertJsonCount(3, 'data.courses')->assertJsonCount(1, 'data.prerequisites')->assertJsonPath('data.passed_course_ids', [$c['a1']['id']]);
});
