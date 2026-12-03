<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\DB;
use Modules\Hse\Domain\Enums\CertificateType;
use Modules\Hse\Infrastructure\Models\HseExpirationAlert;
use Modules\Hse\Infrastructure\Models\SafetyAppointment;

require_once __DIR__.'/HseTestHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    DB::statement('PRAGMA defer_foreign_keys = ON');
    $this->tenant = hseTenant('IT');
    $this->hr = hseActAs($this->tenant, 'hr');
    $this->employee = hseEmployee($this->tenant);
});

function appointmentPayload(string $employeeId, array $overrides = []): array
{
    return ['employee_id' => $employeeId, 'role' => 'first_aid_officer', 'valid_from' => '2027-01-01', 'valid_to' => '2029-12-31',
        'appointing_document_reference' => 'Lettera di nomina 12/2027', ...$overrides];
}

it('appoints an employee and flags a missing required certificate', function (): void {
    $response = $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id))->assertCreated();

    expect($response->json('data.role'))->toBe('first_aid_officer')
        ->and($response->json('data.lacks_valid_certificate'))->toBeTrue()
        ->and($response->json('data.missing_certificate_types'))->toBe(['first_aid_primo_soccorso'])
        ->and($response->json('data.appointing_document_reference'))->toBe('Lettera di nomina 12/2027');
});

it('does not flag the appointee who holds a valid required certificate', function (): void {
    hseCertificate($this->tenant, $this->employee, CertificateType::FirstAid, CarbonImmutable::today()->subYear()->toDateString(), CarbonImmutable::today()->addYears(2)->toDateString());

    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_from' => CarbonImmutable::today()->toDateString()]))
        ->assertCreated()->assertJsonPath('data.lacks_valid_certificate', false)->assertJsonPath('data.missing_certificate_types', []);
});

it('flags an appointee whose required certificate has expired and filters the lacking ones', function (): void {
    hseCertificate($this->tenant, $this->employee, CertificateType::FirstAid, '2020-01-01', '2023-01-01');
    $other = hseEmployee($this->tenant);
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_from' => '2024-01-01', 'valid_to' => null]))->assertCreated();
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($other->id, ['role' => 'rls', 'valid_from' => '2024-01-01', 'valid_to' => null]))->assertCreated();

    $lacking = $this->getJson('/api/v1/hse/appointments?lacking_certificate=1')->assertOk();

    expect($lacking->json('data'))->toHaveCount(1)->and($lacking->json('data.0.employee_id'))->toBe($this->employee->id);
});

it('rejects Swiss-only roles for an Italian tenant and invalid windows', function (): void {
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['role' => 'suva_contact']))->assertStatus(422);
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_to' => '2026-01-01']))->assertStatus(422)->assertJsonValidationErrors('valid_to');
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['role' => 'nonsense']))->assertStatus(422)->assertJsonValidationErrors('role');
});

it('accepts the Swiss roles for a Swiss tenant and requires the Swiss training', function (): void {
    $tenant = hseTenant('CH');
    hseActAs($tenant, 'hse');
    $employee = hseEmployee($tenant);

    $this->postJson('/api/v1/hse/appointments', appointmentPayload($employee->id, ['role' => 'suva_contact']))
        ->assertCreated()->assertJsonPath('data.missing_certificate_types', ['suva_psa_training']);
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($employee->id, ['role' => 'safety_officer_ch']))
        ->assertCreated()->assertJsonPath('data.missing_certificate_types', ['sibe_ekas_training']);
});

it('refuses an overlapping appointment of the same role but allows a successor', function (): void {
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id))->assertCreated();

    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_from' => '2028-06-01']))->assertStatus(422);
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_from' => '2030-01-01', 'valid_to' => null]))->assertCreated();
});

it('updates and revokes an appointment', function (): void {
    $id = $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id))->json('data.id');

    $this->putJson("/api/v1/hse/appointments/{$id}", ['valid_to' => '2031-12-31'])->assertOk()->assertJsonPath('data.valid_to', '2031-12-31');
    $this->putJson("/api/v1/hse/appointments/{$id}", ['role' => 'rspp'])->assertStatus(422);
    $this->postJson("/api/v1/hse/appointments/{$id}/revoke")->assertOk()->assertJsonPath('data.is_active', false);
    $this->putJson("/api/v1/hse/appointments/{$id}", ['valid_to' => '2032-12-31'])->assertStatus(422);
});

it('does not reveal or touch the appointments of another tenant', function (): void {
    $id = $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id))->json('data.id');

    $otherTenant = hseTenant('IT');
    hseActAs($otherTenant, 'hr');

    $this->getJson('/api/v1/hse/appointments')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson("/api/v1/hse/appointments/{$id}/revoke")->assertNotFound();
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id))->assertNotFound();
});

it('lets a plain member read but not write appointments', function (): void {
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id))->assertCreated();
    hseActAs($this->tenant, 'member');

    $this->getJson('/api/v1/hse/appointments')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['role' => 'rls']))->assertForbidden();
});

it('includes the end of an appointment in the hse expiration alerts, once per threshold', function (): void {
    $today = CarbonImmutable::parse('2027-03-01');
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_from' => '2026-01-01', 'valid_to' => $today->addDays(30)->toDateString()]))->assertCreated();

    Artisan::call('hse:check-expirations', ['--date' => $today->toDateString()]);
    Artisan::call('hse:check-expirations', ['--date' => $today->toDateString()]);

    expect(HseExpirationAlert::query()->where('subject_type', 'appointment')->where('threshold_days', 30)->count())->toBe(1)
        ->and(SafetyAppointment::query()->count())->toBe(1);
});

it('does not alert for an appointment that a later one of the same role follows', function (): void {
    $today = CarbonImmutable::parse('2027-03-01');
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_from' => '2026-01-01', 'valid_to' => $today->addDays(30)->toDateString()]))->assertCreated();
    $this->postJson('/api/v1/hse/appointments', appointmentPayload($this->employee->id, ['valid_from' => $today->addDays(31)->toDateString(), 'valid_to' => null]))->assertCreated();

    Artisan::call('hse:check-expirations', ['--date' => $today->toDateString()]);

    expect(HseExpirationAlert::query()->where('subject_type', 'appointment')->count())->toBe(0);
});
