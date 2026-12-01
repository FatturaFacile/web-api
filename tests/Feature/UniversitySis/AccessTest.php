<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\UniversitySis\Models\StudentCareer;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

test('a student reaches only the career linked to the own user', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $own = uniEnroll($this, $program['id']);
    $other = uniEnroll($this, $program['id']);
    $student = uniActAs($this, 'member');
    StudentCareer::query()->whereKey($own['id'])->update(['user_id' => $student->id]);

    $this->getJson(UNI_API."/careers/{$own['id']}")->assertOk();
    $this->getJson(UNI_API."/careers/{$own['id']}/transcript")->assertOk();
    $this->postJson(UNI_API."/careers/{$own['id']}/simulate-gpa", ['exams' => []])->assertOk();
    $this->getJson(UNI_API."/careers/{$other['id']}")->assertForbidden();
    $this->getJson(UNI_API."/careers/{$other['id']}/transcript")->assertForbidden();
    $this->postJson(UNI_API."/careers/{$other['id']}/simulate-gpa", ['exams' => []])->assertForbidden();
});

test('the registrar endpoints are closed to a plain member', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $career = uniEnroll($this, $program['id']);
    uniActAs($this, 'member');

    $this->getJson(UNI_API.'/programs')->assertForbidden();
    $this->getJson(UNI_API.'/dashboard')->assertForbidden();
    $this->getJson(UNI_API.'/careers')->assertForbidden();
    $this->postJson(UNI_API."/careers/{$career['id']}/matriculate")->assertForbidden();
    $this->postJson(UNI_API.'/tuition/sweep-overdue')->assertForbidden();
});

test('a teacher reads the consoles but cannot run the registrar actions', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    uniActAs($this, 'member', ['university_sis.teacher']);

    $this->getJson(UNI_API.'/dashboard')->assertOk();
    $this->getJson(UNI_API.'/exam-sessions')->assertOk();
    $this->postJson(UNI_API.'/tuition/sweep-overdue')->assertForbidden();
    $this->deleteJson(UNI_API."/programs/{$program['id']}")->assertForbidden();
});

test('the me endpoint reports the persona and the linked careers', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $career = uniEnroll($this, $program['id']);
    $student = uniActAs($this, 'member');
    StudentCareer::query()->whereKey($career['id'])->update(['user_id' => $student->id]);

    $me = $this->getJson(UNI_API.'/me')->assertOk()->json('data');

    expect($me['careers'])->toHaveCount(1)
        ->and($me['careers'][0]['id'])->toBe($career['id']);
});

test('another company can neither see nor reach the records', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $career = uniEnroll($this, $program['id']);
    uniActAs($this, 'accountant', [], $this->otherTenant);

    $this->getJson(UNI_API.'/careers')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(UNI_API."/careers/{$career['id']}")->assertNotFound();
    $this->getJson(UNI_API."/programs/{$program['id']}")->assertNotFound();
});
