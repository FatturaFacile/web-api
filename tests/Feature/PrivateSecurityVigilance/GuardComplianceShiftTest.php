<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;

require_once __DIR__.'/PrivateSecuritySupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    psSetUp($this);
});

test('a guard with an expired firearm carry licence cannot be assigned to an armed shift', function (): void {
    $guard = psGuard($this);

    foreach (['prefectural_decree', 'medical_fitness_certificate', 'shooting_range_qualification'] as $type) {
        psLicense($this, $guard, $type, '2028-12-31');
    }

    psLicense($this, $guard, 'firearm_carry_license', '2027-01-08');

    $response = $this->postJson(PS_API.'/guard-shifts', psShiftPayload($guard))->assertStatus(422)
        ->assertJsonPath('code', 'guard_not_compliant')
        ->assertJsonPath('violations.0.code', 'document_expired')
        ->assertJsonPath('violations.0.document_type', 'firearm_carry_license')
        ->assertJsonPath('violations.0.days_overdue', 11);

    expect($response->headers->get('Content-Type'))->toContain('application/problem+json')
        ->and(GuardShiftSchedule::query()->count())->toBe(0);

    $this->getJson(PS_API.'/alerts')->assertOk()->assertJsonFragment(['alert_type' => 'expired_guard_credential_attempt']);
});

test('the guard is released as soon as the document is renewed', function (): void {
    $guard = psGuard($this);

    foreach (['prefectural_decree', 'medical_fitness_certificate', 'shooting_range_qualification'] as $type) {
        psLicense($this, $guard, $type, '2028-12-31');
    }

    $licenseId = psLicense($this, $guard, 'firearm_carry_license', '2027-01-08');
    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($guard))->assertStatus(422);

    $this->putJson(PS_API.'/security-guards/'.$guard->id.'/firearm-licenses/'.$licenseId, ['expiry_date' => '2028-12-31'])->assertOk()->assertJsonPath('data.verification_status', 'valid');
    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($guard))->assertCreated()->assertJsonPath('data.shift_status', 'planned');
});

test('the shift is blocked when a document expires before it ends', function (): void {
    $short = psGuard($this, ['badge_number' => 'G-SHORT']);

    foreach (['prefectural_decree', 'medical_fitness_certificate', 'shooting_range_qualification'] as $type) {
        psLicense($this, $short, $type, '2028-12-31');
    }

    psLicense($this, $short, 'firearm_carry_license', '2027-01-19');

    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($short, ['scheduled_start_at' => '2027-01-19 20:00:00', 'scheduled_end_at' => '2027-01-20 04:00:00']))
        ->assertStatus(422)->assertJsonPath('violations.0.document_type', 'firearm_carry_license');
    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($short, ['scheduled_start_at' => '2027-01-19 08:00:00', 'scheduled_end_at' => '2027-01-19 16:00:00']))->assertCreated();
});

test('a suspended document and an unarmed guard on an armed shift are blocked', function (): void {
    $suspended = psGuard($this, ['badge_number' => 'G-SUS']);

    foreach (['prefectural_decree', 'firearm_carry_license', 'medical_fitness_certificate', 'shooting_range_qualification'] as $type) {
        psLicense($this, $suspended, $type, '2028-12-31', $type === 'firearm_carry_license' ? ['verification_status' => 'suspended'] : []);
    }

    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($suspended))->assertStatus(422)->assertJsonPath('violations.0.code', 'document_suspended');

    $unarmed = psGuard($this, ['badge_number' => 'G-UN', 'qualification' => 'unarmed_security']);
    psLicense($this, $unarmed, 'medical_fitness_certificate', '2028-12-31');
    psLicense($this, $unarmed, 'prefectural_decree', '2028-12-31');

    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($unarmed))->assertStatus(422)->assertJsonFragment(['code' => 'not_armed_qualified']);
    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($unarmed, ['requires_armed_guard' => false]))->assertCreated();
});

test('the eligibility check reports every violation without writing anything', function (): void {
    $guard = psGuard($this, ['badge_number' => 'G-NONE']);

    $response = $this->getJson(PS_API.'/security-guards/'.$guard->id.'/eligibility?service_type=fixed_guarding&requires_armed_guard=1')->assertOk()->assertJsonPath('data.eligible', false);

    expect(array_column($response->json('data.violations'), 'code'))->toBe(['document_missing', 'document_missing', 'document_missing', 'document_missing'])
        ->and(GuardShiftSchedule::query()->count())->toBe(0);
});

test('a guard cannot have two overlapping shifts and a reassignment is checked again', function (): void {
    $first = psCompliantGuard($this, ['badge_number' => 'G-ONE']);
    $second = psGuard($this, ['badge_number' => 'G-TWO']);
    $shiftId = psShift($this, $first);

    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($first, ['scheduled_start_at' => '2027-01-20 02:00:00', 'scheduled_end_at' => '2027-01-20 10:00:00']))
        ->assertStatus(422)->assertJsonPath('code', 'shift_overlap');
    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($first, ['scheduled_start_at' => '2027-01-20 04:00:00', 'scheduled_end_at' => '2027-01-20 12:00:00']))->assertCreated();

    $this->putJson(PS_API.'/guard-shifts/'.$shiftId, ['security_guard_id' => (string) $second->id])->assertStatus(422)->assertJsonPath('code', 'guard_not_compliant');

    expect(GuardShiftSchedule::query()->findOrFail($shiftId)->security_guard_id)->toBe((string) $first->id);
});

test('a shift follows its lifecycle and a closed shift cannot change', function (): void {
    $guard = psCompliantGuard($this);
    $shiftId = psShift($this, $guard);

    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/status', ['status' => 'completed'])->assertStatus(409);
    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/status', ['status' => 'in_progress'])->assertOk()->assertJsonPath('data.shift_status', 'in_progress');
    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/status', ['status' => 'completed', 'handover_notes' => 'All quiet'])->assertOk()->assertJsonPath('data.shift_status', 'completed');
    $this->putJson(PS_API.'/guard-shifts/'.$shiftId, ['vehicle_code' => 'AUTO-1'])->assertStatus(409)->assertJsonPath('code', 'shift_closed');
});

test('the man-down alert is raised from the field and acknowledged by the control room', function (): void {
    $guard = psCompliantGuard($this);
    $shiftId = psShift($this, $guard);

    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/man-down')->assertStatus(409)->assertJsonPath('code', 'shift_not_in_progress');
    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/status', ['status' => 'in_progress'])->assertOk();

    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/man-down')->assertOk()->assertJsonPath('data.man_down_alert_active', true);
    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/man-down')->assertStatus(409)->assertJsonPath('code', 'man_down_already_active');
    $this->getJson(PS_API.'/alerts')->assertOk()->assertJsonFragment(['alert_type' => 'man_down_emergency', 'severity' => 'critical']);

    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/man-down/acknowledge')->assertOk()->assertJsonPath('data.man_down_alert_active', false);
});

test('a guard with open shifts cannot be removed and another company never sees the guard', function (): void {
    $guard = psCompliantGuard($this);
    psShift($this, $guard);

    $this->deleteJson(PS_API.'/security-guards/'.$guard->id)->assertStatus(409)->assertJsonPath('code', 'guard_has_open_shifts');

    $foreign = treasuryInTenant($this->otherTenant, fn (): SecurityGuard => SecurityGuard::withoutGlobalScopes()->create([
        'tenant_id' => $this->otherTenant->id, 'badge_number' => 'X-1', 'full_name' => 'Foreign Guard', 'qualification' => 'armed_gpg', 'jurisdiction_profile' => 'IT_DM_269_2010',
    ]));

    $this->getJson(PS_API.'/security-guards/'.$foreign->id)->assertNotFound();
    expect(array_column($this->getJson(PS_API.'/security-guards')->assertOk()->json('data'), 'badge_number'))->not->toContain('X-1');
});

test('the badge number is unique inside the company and the compliance matrix lists every guard', function (): void {
    psCompliantGuard($this, ['badge_number' => 'DUP-1']);

    $this->postJson(PS_API.'/security-guards', ['badge_number' => 'DUP-1', 'full_name' => 'Twin', 'qualification' => 'armed_gpg', 'jurisdiction_profile' => 'IT_DM_269_2010'])->assertUnprocessable();
    $this->getJson(PS_API.'/compliance-matrix')->assertOk()->assertJsonFragment(['full_name' => 'Marco Rossi']);
});
