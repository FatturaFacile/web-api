<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\StudentCareer;

const UNI_API = '/api/v1/university';

/**
 * Builders of the university tests (Mod 400): an Italian company with a registrar signed in, a small curriculum, students enrolled through the API and
 * passed exams written straight into the booklet. The clock stands on Tuesday 10 March 2026.
 */
function uniSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2026-03-10 09:00:00');
    $test->tenant = Tenant::create(['name' => 'Ateneo '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Ateneo Demo', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->otherTenant = Tenant::create(['name' => 'Altro Ateneo', 'legal_name' => 'Altro Ateneo', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = uniActAs($test, $role);
    $test->program = null;
}

/**
 * @param  list<string>  $permissions
 */
function uniActAs(object $test, string $role, array $permissions = [], ?Tenant $tenant = null): User
{
    $tenant ??= $test->tenant;
    $user = User::create(['name' => ucfirst($role), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode($permissions)]);
    uniSignIn($test, $user, $tenant);

    return $user;
}

function uniSignIn(object $test, User $user, ?Tenant $tenant = null): void
{
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', ($tenant ?? $test->tenant)->id);
    app(TenantContext::class)->setTenant($tenant ?? $test->tenant);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniProgram(object $test, array $overrides = []): array
{
    $payload = array_merge([
        'code' => 'P'.strtoupper(Str::random(5)), 'name' => 'Test Program', 'level' => 'bachelor', 'jurisdiction' => 'IT', 'ministerial_class' => 'L-8', 'academic_year_cohort' => '2025/2026',
        'required_credits_cfu_ects' => 30, 'standard_duration_years' => 3, 'degree_scale' => 'IT_30_110', 'creditor_fiscal_code' => '80012345678',
        'credit_rules' => [['category' => 'TAF_A', 'min' => 18, 'max' => null], ['category' => 'TAF_B', 'min' => 12, 'max' => null]],
    ], $overrides);

    return $test->postJson(UNI_API.'/programs', $payload)->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniCourse(object $test, string $programId, string $code, int $credits, string $category = 'TAF_A', array $overrides = []): array
{
    return $test->postJson(UNI_API.'/courses', array_merge([
        'degree_program_id' => $programId, 'code' => $code, 'name' => 'Course '.$code, 'cfu_ects' => $credits, 'taf_or_category' => $category, 'academic_year' => 1, 'semester' => 1, 'is_mandatory' => true,
    ], $overrides))->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniSwissProgram(object $test, array $overrides = []): array
{
    return uniProgram($test, array_merge([
        'jurisdiction' => 'CH', 'degree_scale' => 'CH_1_6', 'ministerial_class' => null, 'sius_federal_code' => 'FH-BSC-INF', 'host_canton' => 'TI', 'field_group' => 'engineering',
        'credit_rules' => [['category' => 'CORE', 'min' => 10]], 'creditor_fiscal_code' => null,
    ], $overrides));
}

/**
 * An Italian program of 30 credits: A1 (12) and A2 (6) in TAF A, B1 (12) in TAF B, A2 requires A1.
 *
 * @return array{program: array<string, mixed>, a1: array<string, mixed>, a2: array<string, mixed>, b1: array<string, mixed>}
 */
function uniCurriculum(object $test, array $programOverrides = []): array
{
    $program = uniProgram($test, $programOverrides);
    $a1 = uniCourse($test, $program['id'], 'A1', 12, 'TAF_A');
    $a2 = uniCourse($test, $program['id'], 'A2', 6, 'TAF_A', ['academic_year' => 2]);
    $b1 = uniCourse($test, $program['id'], 'B1', 12, 'TAF_B');
    $test->postJson(UNI_API.'/prerequisites', ['course_module_id' => $a2['id'], 'prerequisite_course_module_id' => $a1['id'], 'rule_type' => 'blocking_pass'])->assertCreated();

    return ['program' => $program, 'a1' => $a1, 'a2' => $a2, 'b1' => $b1];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniPreEnroll(object $test, string $programId, array $overrides = []): array
{
    return $test->postJson(UNI_API.'/careers', array_merge([
        'first_name' => 'Giulia', 'last_name' => 'Bianchi '.Str::random(4), 'birth_date' => '2006-03-14', 'fiscal_code' => strtoupper(Str::random(16)), 'degree_program_id' => $programId,
        'cohort_year' => 2025, 'admission_score' => 80, 'isee_u_value' => 18000, 'tax_domicile_country' => 'IT',
    ], $overrides))->assertCreated()->json('data');
}

/**
 * Pre-enrolls, admits and matriculates a student.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniEnroll(object $test, string $programId, array $overrides = []): array
{
    $career = uniPreEnroll($test, $programId, $overrides);
    $test->postJson(UNI_API.'/careers/rank-admissions', ['degree_program_id' => $programId, 'cohort_year' => $career['cohort_year'], 'seats' => 100])->assertOk();

    return $test->postJson(UNI_API."/careers/{$career['id']}/matriculate")->assertOk()->json('data');
}

/**
 * Writes a passed exam straight into the booklet and recomputes the averages.
 */
function uniPass(object $test, string $careerId, string $courseId, float $grade, bool $laude = false, string $date = '2026-02-10'): void
{
    $career = StudentCareer::query()->findOrFail($careerId);
    $service = app(TranscriptService::class);
    $service->record($career, CourseModule::query()->findOrFail($courseId), $grade, $laude, TranscriptOrigin::ExamMinutes, CarbonImmutable::parse($date));
    $service->recompute($career);
}

/**
 * Creates, submits and approves a study plan.
 *
 * @param  list<string>  $courseIds
 * @return array<string, mixed>
 */
function uniApprovedPlan(object $test, string $careerId, array $courseIds, string $year = '2025/2026'): array
{
    $plan = $test->postJson(UNI_API."/careers/{$careerId}/study-plans", ['academic_year' => $year, 'course_ids' => $courseIds])->assertCreated()->json('data');
    $test->postJson(UNI_API."/study-plans/{$plan['id']}/submit")->assertOk();

    return $test->postJson(UNI_API."/study-plans/{$plan['id']}/approve")->assertOk()->json('data');
}

/**
 * Completes the anonymous teaching evaluation of a course for a career.
 */
function uniSurvey(object $test, string $careerId, string $courseId, string $year = '2025/2026'): void
{
    $test->postJson(UNI_API."/careers/{$careerId}/anvur-surveys", ['course_module_id' => $courseId, 'academic_year' => $year, 'answers' => ['clarity' => 4, 'comment' => 'Good']])->assertCreated();
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function uniSession(object $test, string $courseId, array $overrides = []): array
{
    return $test->postJson(UNI_API.'/exam-sessions', array_merge([
        'course_module_id' => $courseId, 'academic_year' => '2025/2026', 'session_name' => 'Summer session', 'exam_date' => '2026-06-15 09:00:00', 'room' => 'Room 1',
    ], $overrides))->assertCreated()->json('data');
}

/**
 * A matriculated student who can book the course: approved plan with the courses and the survey of the course.
 *
 * @param  list<string>  $planCourseIds
 * @return array<string, mixed>
 */
function uniBookableStudent(object $test, string $programId, array $planCourseIds, string $surveyCourseId): array
{
    $career = uniEnroll($test, $programId);
    uniApprovedPlan($test, $career['id'], $planCourseIds);
    uniSurvey($test, $career['id'], $surveyCourseId);

    return $career;
}
