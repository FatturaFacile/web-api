<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\UniversitySis\Models\DegreeProgram;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

test('a program is created with its credit rule groups and its country regime', function (): void {
    uniSetUp($this);

    $this->postJson(UNI_API.'/programs', [
        'code' => 'L8-ING-INF', 'name' => 'Ingegneria Informatica', 'level' => 'bachelor', 'jurisdiction' => 'IT', 'ministerial_class' => 'L-8', 'academic_year_cohort' => '2025/2026',
        'required_credits_cfu_ects' => 180, 'standard_duration_years' => 3, 'degree_scale' => 'IT_30_110',
        'credit_rules' => [['category' => 'TAF_A', 'min' => 36, 'max' => 60], ['category' => 'TAF_B', 'min' => 45, 'max' => null]],
        'graduation_formula' => ['worst_cfu_drop' => 12, 'in_course_bonus' => 2],
    ])->assertCreated()
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->assertJsonPath('data.degree_scale', 'IT_30_110')
        ->assertJsonPath('data.credit_rules.0.category', 'TAF_A')
        ->assertJsonPath('data.graduation_formula.worst_cfu_drop', 12);

    $this->getJson(UNI_API.'/programs?jurisdiction=IT')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1);
});

test('the grading scale must match the country and the groups must belong to it', function (): void {
    uniSetUp($this);
    $base = ['code' => 'X1', 'name' => 'X', 'level' => 'bachelor', 'jurisdiction' => 'IT', 'academic_year_cohort' => '2025/2026', 'required_credits_cfu_ects' => 180];

    $this->postJson(UNI_API.'/programs', $base + ['degree_scale' => 'CH_1_6'])->assertUnprocessable()->assertJsonPath('code', 'scale_jurisdiction_mismatch');
    $this->postJson(UNI_API.'/programs', $base + ['degree_scale' => 'IT_30_110', 'credit_rules' => [['category' => 'CORE', 'min' => 10]]])->assertUnprocessable()->assertJsonPath('code', 'category_not_allowed');
    $this->postJson(UNI_API.'/programs', $base + ['degree_scale' => 'IT_30_110', 'credit_rules' => [['category' => 'TAF_A', 'min' => 150], ['category' => 'TAF_B', 'min' => 50]]])->assertUnprocessable()->assertJsonPath('code', 'rule_minimums_exceed_required');
    $this->postJson(UNI_API.'/programs', $base + ['degree_scale' => 'IT_30_110', 'credit_rules' => [['category' => 'TAF_A', 'min' => 10], ['category' => 'TAF_A', 'min' => 5]]])->assertUnprocessable()->assertJsonPath('code', 'duplicate_credit_rule');
    $this->postJson(UNI_API.'/programs', $base + ['degree_scale' => 'IT_30_110', 'credit_rules' => [['category' => 'TAF_A', 'min' => 30, 'max' => 20]]])->assertUnprocessable()->assertJsonPath('code', 'credit_rule_max_below_min');
    $this->postJson(UNI_API.'/programs', ['degree_scale' => 'IT_30_110'] + $base)->assertCreated();
    $this->postJson(UNI_API.'/programs', ['degree_scale' => 'IT_30_110'] + $base)->assertUnprocessable()->assertJsonPath('code', 'duplicate_program');
});

test('a Swiss program uses Core, Major, Minor and Elective groups', function (): void {
    uniSetUp($this);

    $this->postJson(UNI_API.'/programs', [
        'code' => 'BSC-INF', 'name' => 'BSc in Informatik', 'level' => 'bachelor', 'jurisdiction' => 'CH', 'sius_federal_code' => 'FH-BSC-INF', 'academic_year_cohort' => '2025/2026',
        'required_credits_cfu_ects' => 180, 'degree_scale' => 'CH_1_6', 'host_canton' => 'TI', 'field_group' => 'engineering',
        'credit_rules' => [['category' => 'CORE', 'min' => 90], ['category' => 'ELECTIVE', 'min' => 12, 'max' => 30]],
    ])->assertCreated()->assertJsonPath('data.degree_scale', 'CH_1_6')->assertJsonPath('data.host_canton', 'TI');
});

test('the workload defaults to 25 hours per credit in Italy and 30 in Switzerland and must stay within 25 to 30', function (): void {
    uniSetUp($this);
    $it = uniProgram($this);
    $ch = uniProgram($this, ['jurisdiction' => 'CH', 'degree_scale' => 'CH_1_6', 'credit_rules' => [['category' => 'CORE', 'min' => 10]]]);

    expect(uniCourse($this, $it['id'], 'IT1', 6)['workload_hours'])->toBe(150)
        ->and(uniCourse($this, $ch['id'], 'CH1', 6, 'CORE')['workload_hours'])->toBe(180);

    $this->postJson(UNI_API.'/courses', ['degree_program_id' => $it['id'], 'code' => 'BAD', 'name' => 'Bad', 'cfu_ects' => 6, 'workload_hours' => 100, 'taf_or_category' => 'TAF_A'])
        ->assertUnprocessable()->assertJsonPath('code', 'workload_out_of_range');
    $this->postJson(UNI_API.'/courses', ['degree_program_id' => $it['id'], 'code' => 'IT1', 'name' => 'Again', 'cfu_ects' => 6, 'taf_or_category' => 'TAF_A'])
        ->assertUnprocessable()->assertJsonPath('code', 'duplicate_course');
    $this->postJson(UNI_API.'/courses', ['degree_program_id' => $it['id'], 'code' => 'WRONG', 'name' => 'Wrong group', 'cfu_ects' => 6, 'taf_or_category' => 'CORE'])
        ->assertUnprocessable()->assertJsonPath('code', 'category_not_allowed');
});

test('a prerequisite is saved once, can change its rule and never closes a cycle', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);

    $this->postJson(UNI_API.'/prerequisites', ['course_module_id' => $c['a2']['id'], 'prerequisite_course_module_id' => $c['a1']['id'], 'rule_type' => 'attendance_only'])
        ->assertCreated()->assertJsonPath('data.rule_type', 'attendance_only');
    $this->getJson(UNI_API."/programs/{$c['program']['id']}/catalog")->assertOk()->assertJsonCount(1, 'data.prerequisites')->assertJsonCount(3, 'data.courses');

    $this->postJson(UNI_API.'/prerequisites', ['course_module_id' => $c['a1']['id'], 'prerequisite_course_module_id' => $c['a2']['id']])
        ->assertUnprocessable()->assertJsonPath('code', 'prerequisite_cycle');
    $this->postJson(UNI_API.'/prerequisites', ['course_module_id' => $c['a1']['id'], 'prerequisite_course_module_id' => $c['a1']['id']])->assertUnprocessable()->assertJsonValidationErrors(['prerequisite_course_module_id']);

    $other = uniProgram($this);
    $foreign = uniCourse($this, $other['id'], 'Z1', 6);
    $this->postJson(UNI_API.'/prerequisites', ['course_module_id' => $c['b1']['id'], 'prerequisite_course_module_id' => $foreign['id']])->assertUnprocessable()->assertJsonPath('code', 'prerequisite_other_program');

    $edge = $this->getJson(UNI_API."/programs/{$c['program']['id']}/catalog")->json('data.prerequisites.0.id');
    $this->deleteJson(UNI_API."/prerequisites/{$edge}")->assertOk();
    $this->getJson(UNI_API."/programs/{$c['program']['id']}/catalog")->assertJsonCount(0, 'data.prerequisites');
});

test('a course already in a booklet cannot be deleted and a program with students cannot be removed', function (): void {
    uniSetUp($this);
    $c = uniCurriculum($this);
    $career = uniEnroll($this, $c['program']['id']);
    uniPass($this, $career['id'], $c['a1']['id'], 28);

    $this->deleteJson(UNI_API."/courses/{$c['a1']['id']}")->assertUnprocessable()->assertJsonPath('code', 'course_in_use');
    $this->deleteJson(UNI_API."/programs/{$c['program']['id']}")->assertUnprocessable()->assertJsonPath('code', 'program_has_students');
    $this->putJson(UNI_API."/programs/{$c['program']['id']}", ['jurisdiction' => 'CH', 'degree_scale' => 'CH_1_6'])->assertUnprocessable();
    $this->deleteJson(UNI_API."/courses/{$c['b1']['id']}")->assertOk();
});

test('an empty program can be changed and deleted with its catalog', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    uniCourse($this, $program['id'], 'A1', 12);

    $this->putJson(UNI_API."/programs/{$program['id']}", ['name' => 'Renamed', 'required_credits_cfu_ects' => 36])->assertOk()->assertJsonPath('data.name', 'Renamed')->assertJsonPath('data.required_credits_cfu_ects', 36);
    $this->deleteJson(UNI_API."/programs/{$program['id']}")->assertOk();
    $this->getJson(UNI_API."/programs/{$program['id']}")->assertNotFound()->assertJsonPath('code', 'program_not_found');
});

test('the catalog of another company is never visible', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    uniActAs($this, 'accountant', [], $this->otherTenant);

    $this->getJson(UNI_API."/programs/{$program['id']}")->assertNotFound();
    $this->getJson(UNI_API.'/programs')->assertOk()->assertJsonCount(0, 'data');
    expect(DegreeProgram::withoutGlobalScopes()->count())->toBe(1);
});

test('only the registrar office writes the catalog', function (): void {
    uniSetUp($this, 'member');

    $this->postJson(UNI_API.'/programs', ['code' => 'X'])->assertForbidden();
});
