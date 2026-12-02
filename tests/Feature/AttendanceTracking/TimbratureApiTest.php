<?php

declare(strict_types=1);

use Database\Seeders\TimbratureLocalizationSeeder;
use Database\Seeders\Translations\TimbratureFrontendTranslations;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\AttendanceMonthlyClosure;
use Modules\AttendanceTracking\Models\AttendanceSetting;
use Modules\AttendanceTracking\Models\TimeEntryAuditLog;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

it('supports dedicated clock-in, break-start, break-end, clock-out endpoints and daily punch details', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);

    $this->travelTo(atLocal('2027-01-19 08:00'));
    $this->postJson(AT_API.'/clock-in', ['work_mode' => 'on_site_office', 'device_info' => 'Web Chrome', 'notes' => 'Morning start'])
        ->assertCreated()
        ->assertJsonPath('data.event.event_type', 'clock_in')
        ->assertJsonPath('data.event.device_info', 'Web Chrome')
        ->assertJsonPath('data.event.status', 'valid');

    $this->travelTo(atLocal('2027-01-19 12:00'));
    $this->postJson(AT_API.'/break-start', ['work_mode' => 'on_site_office'])
        ->assertCreated()
        ->assertJsonPath('data.event.event_type', 'break_start');

    $this->travelTo(atLocal('2027-01-19 13:00'));
    $this->postJson(AT_API.'/break-end', ['work_mode' => 'on_site_office'])
        ->assertCreated()
        ->assertJsonPath('data.event.event_type', 'break_end');

    $this->travelTo(atLocal('2027-01-19 17:00'));
    $this->postJson(AT_API.'/clock-out', ['work_mode' => 'on_site_office'])
        ->assertCreated()
        ->assertJsonPath('data.timesheet.actual_worked_minutes', 480)
        ->assertJsonPath('data.timesheet.break_minutes', 60);

    $details = $this->getJson(AT_API.'/timesheets/daily/2027-01-19')->assertOk();
    expect($details->json('data.work_date'))->toBe('2027-01-19')
        ->and($details->json('data.events'))->toHaveCount(4)
        ->and($details->json('data.audit_logs'))->toHaveCount(4)
        ->and($details->json('data.timesheet.actual_worked_minutes'))->toBe(480);

    expect(TimeEntryAuditLog::query()->where('employee_id', $employee)->count())->toBe(4);
});

it('enforces geofence strict_block and disabled modes from company attendance settings', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['geofencing_required_onsite' => true]);
    $site = atSite($tenant);

    // Manager sets strict_block mode.
    atActAs($this, $tenant, $manager);
    $this->putJson(AT_API.'/settings', [
        'default_country_regime' => 'CH',
        'geofence_enforcement_mode' => 'strict_block',
        'retention_lock_years' => 5,
    ])->assertOk()->assertJsonPath('data.geofence_enforcement_mode', 'strict_block');

    // Employee punching outside geofence is strictly blocked.
    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-19 08:00'));
    $this->postJson(AT_API.'/clock-in', [
        'work_mode' => 'on_site_office',
        'latitude' => 47.60,
        'longitude' => 8.90,
    ])->assertStatus(422)->assertJsonPath('code', 'outside_geofence_blocked');

    // Employee punching inside geofence succeeds.
    $this->postJson(AT_API.'/clock-in', [
        'work_mode' => 'on_site_office',
        'latitude' => 47.37692,
        'longitude' => 8.54172,
        'accuracy_meters' => 10,
    ])->assertCreated()
        ->assertJsonPath('data.event.is_within_geofence', true)
        ->assertJsonPath('data.event.virtual_geofence_site_id', $site->id);

    // Manager switches geofence enforcement to disabled: GPS coordinates are not stored on punch.
    atActAs($this, $tenant, $manager);
    $this->putJson(AT_API.'/settings', ['geofence_enforcement_mode' => 'disabled'])->assertOk();

    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-19 17:00'));
    $this->postJson(AT_API.'/clock-out', [
        'work_mode' => 'on_site_office',
        'latitude' => 47.60,
        'longitude' => 8.90,
    ])->assertCreated()
        ->assertJsonPath('data.event.geo_latitude', null)
        ->assertJsonPath('data.event.geo_longitude', null);

    expect(atSheet($employee, '2027-01-19')->anomalyCodes())->not->toContain('OUTSIDE_GEOFENCE');
});

it('records GDPR punch-time GPS consent and exposes settings via status and settings endpoints', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('IT');

    // Member can read settings and accept GPS consent, but cannot update settings.
    atActAs($this, $tenant, $user);
    $this->getJson(AT_API.'/settings')->assertOk()
        ->assertJsonPath('data.default_country_regime', 'IT')
        ->assertJsonPath('data.retention_lock_years', 5)
        ->assertJsonPath('data.annual_overtime_cap_minutes', 15000);

    $this->putJson(AT_API.'/settings', ['annual_overtime_cap_minutes' => 12000])->assertForbidden();

    $consent = $this->postJson(AT_API.'/gps-consent', ['accepted' => true])->assertOk();
    expect($consent->json('data.gps_consent_accepted_at'))->not->toBeNull();

    // Manager cannot set retention below 5 years (Art. 46 LL / Art. 73 OLL 1).
    atActAs($this, $tenant, $manager);
    $this->putJson(AT_API.'/settings', ['retention_lock_years' => 3])
        ->assertStatus(422)
        ->assertJsonValidationErrors('retention_lock_years');

    $this->putJson(AT_API.'/settings', ['retention_lock_years' => 7, 'annual_overtime_cap_minutes' => 12000])
        ->assertOk()
        ->assertJsonPath('data.retention_lock_years', 7)
        ->assertJsonPath('data.annual_overtime_cap_minutes', 12000);

    // Status payload includes company settings.
    atActAs($this, $tenant, $user);
    $this->getJson(AT_API.'/status')->assertOk()
        ->assertJsonPath('data.settings.retention_lock_years', 7)
        ->assertJsonPath('data.settings.annual_overtime_cap_minutes', 12000);
});

it('keeps time_entry_audit_logs strictly immutable and records correction request, approval, and rejection trails', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-18 08:00', 'clock_in')->assertCreated();
    $this->travelTo(atLocal('2027-01-19 09:00'));

    $approvedId = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_out', '17:00'))
        ->assertCreated()->json('data.id');
    $rejectedId = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'break_start', '12:00'))
        ->assertCreated()->json('data.id');

    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API."/corrections/{$approvedId}/approve")->assertOk();
    $this->postJson(AT_API."/corrections/{$rejectedId}/reject", ['rejection_reason' => 'No break taken'])->assertOk();

    $logs = $this->getJson(AT_API.'/audit-logs?employee_id='.$employee)->assertOk()->json('data');
    $actions = array_column($logs, 'action');

    expect($actions)->toContain('created')
        ->toContain('rectified')
        ->toContain('approved')
        ->toContain('rejected');

    $logModel = TimeEntryAuditLog::query()->where('employee_id', $employee)->firstOrFail();
    expect(static fn () => $logModel->update(['reason' => 'tampered']))->toThrow(AttendanceException::class)
        ->and(static fn () => $logModel->delete())->toThrow(AttendanceException::class);
});

it('blocks deletion of timesheets and monthly closures younger than the 5-year statutory retention lock', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);

    $this->travelTo(atLocal('2027-01-19 18:00'));
    atWorkDay($this, '2027-01-19');

    $sheet = atSheet($employee, '2027-01-19');
    $closure = AttendanceMonthlyClosure::query()->create([
        'employee_id' => $employee,
        'year' => 2027,
        'month' => 1,
        'jurisdiction' => 'CH',
        'totals' => ['worked_minutes' => 480],
        'payroll_payload' => ['worked_minutes' => 480],
        'closed_at' => now(),
    ]);

    expect(static fn () => $sheet->delete())->toThrow(AttendanceException::class)
        ->and(static fn () => $closure->delete())->toThrow(AttendanceException::class);

    // Verify AttendanceSetting floor prevents persisting retention_lock_years < 5.
    $setting = AttendanceSetting::query()->create(['retention_lock_years' => 2]);
    expect($setting->retention_lock_years)->toBe(5);
});

it('detects Italian D.Lgs. 66/2003 Art. 5 annual overtime cap and Art. 9 35h weekly rest violations', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('IT', true, ['weekly_contractual_minutes' => 2400]);

    // Configure a low annual overtime cap (600 min = 10h) to verify Art. 5 detection cleanly.
    atActAs($this, $tenant, $manager);
    $this->putJson(AT_API.'/settings', ['annual_overtime_cap_minutes' => 600])->assertOk();

    // Seed 7 consecutive workdays (Mon Jan 18 -> Sun Jan 24, 2027), 9h/day => 540m/day, 3780m/week => 1380m overtime (> 600m cap) and max rest 15h (< 35h).
    atActAs($this, $tenant, $user);
    foreach (['2027-01-18', '2027-01-19', '2027-01-20', '2027-01-21', '2027-01-22', '2027-01-23', '2027-01-24'] as $day) {
        atWorkDay($this, $day, '08:00', '18:00', '12:00', '13:00');
    }

    $sunday = atSheet($employee, '2027-01-24');
    expect($sunday->anomalyCodes())->toContain('IT_DLGS66_ANNUAL_OVERTIME_CAP_EXCEEDED')
        ->toContain('IT_DLGS66_WEEKLY_REST_35H_VIOLATION');
});

it('manages hours bank ledger pagination and manual adjustments with audit trail', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);

    // Regular employee cannot post manual hours bank adjustments.
    atActAs($this, $tenant, $user);
    $this->postJson(AT_API."/time-bank/{$employee}/adjustments", [
        'type' => 'accrual',
        'minutes_delta' => 120,
        'reason' => 'carryover',
    ])->assertForbidden();

    // Manager records accrual (+180m) and usage (-60m).
    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API."/time-bank/{$employee}/adjustments", [
        'bucket' => 'gleitzeit',
        'type' => 'accrual',
        'minutes_delta' => 180,
        'entry_date' => '2027-01-10',
        'reason' => 'year_carryover',
        'notes' => 'Carryover from 2026',
    ])->assertCreated()
        ->assertJsonPath('data.transaction.type', 'accrual')
        ->assertJsonPath('data.transaction.balance_after_minutes', 180)
        ->assertJsonPath('data.ledger.gleitzeit_balance_minutes', 180);

    $this->postJson(AT_API."/time-bank/{$employee}/adjustments", [
        'bucket' => 'gleitzeit',
        'type' => 'usage',
        'minutes_delta' => -60,
        'entry_date' => '2027-01-15',
        'reason' => 'comp_leave',
        'notes' => '1 hour compensatory leave',
    ])->assertCreated()
        ->assertJsonPath('data.transaction.balance_after_minutes', 120)
        ->assertJsonPath('data.ledger.gleitzeit_balance_minutes', 120);

    // Employee queries own paginated ledger filtered by type.
    atActAs($this, $tenant, $user);
    $ledger = $this->getJson(AT_API.'/time-bank/me/ledger?type=usage')->assertOk();
    expect($ledger->json('data'))->toHaveCount(1)
        ->and($ledger->json('data.0.minutes'))->toBe(-60)
        ->and($ledger->json('data.0.notes'))->toBe('1 hour compensatory leave');
});

it('exports Italy LUL monthly attendance matrix as CSV, JSON, and PDF', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('IT', true, ['meal_voucher_eligible' => true]);
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19', '08:00', '17:00');
    atWorkDay($this, '2027-01-20', '08:00', '17:00');

    atActAs($this, $tenant, $manager);

    $json = $this->getJson(AT_API.'/exports/lul?month=2027-01&format=json&employee_id='.$employee)->assertOk();
    $payload = json_decode((string) $json->getContent(), true);
    expect($payload['report'])->toBe('lul_monthly_matrix')
        ->and($payload['month'])->toBe('2027-01')
        ->and($payload['rows'])->toHaveCount(1)
        ->and($payload['rows'][0]['days_worked'])->toBe(2)
        ->and($payload['rows'][0]['total_worked_minutes'])->toBe(960)
        ->and($payload['rows'][0]['meal_vouchers'])->toBe(2)
        ->and($payload['matrix'][0]['days'])->toHaveCount(31);

    $csv = $this->get(AT_API.'/exports/lul?month=2027-01&format=csv')->assertOk();
    expect($csv->headers->get('Content-Disposition'))->toContain('lul-monthly-matrix-2027-01.csv')
        ->and(str_starts_with((string) $csv->getContent(), "\xEF\xBB\xBF"))->toBeTrue();

    $pdf = $this->get(AT_API.'/exports/lul?month=2027-01&format=pdf')->assertOk();
    expect($pdf->headers->get('Content-Type'))->toContain('application/pdf')
        ->and(str_starts_with((string) $pdf->getContent(), '%PDF'))->toBeTrue();

    // Invalid month format rejected.
    $this->getJson(AT_API.'/exports/lul?month=2027-13')->assertStatus(422)->assertJsonValidationErrors('month');
});

it('exports Switzerland SECO / OLL 1 full audit report with break compliance, weekly totals, and rectification log', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19', '08:00', '17:00', '12:00', '12:45');

    // File and approve a rectification so it appears in the SECO rectification log.
    atClock($this, '2027-01-20 08:00', 'clock_in')->assertCreated();
    $this->travelTo(atLocal('2027-01-21 09:00'));
    $correctionId = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-20', 'clock_out', '17:00'))
        ->assertCreated()->json('data.id');

    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API."/corrections/{$correctionId}/approve")->assertOk();

    $json = $this->getJson(AT_API.'/exports/seco?from=2027-01-18&to=2027-01-24&format=json')->assertOk();
    $payload = json_decode((string) $json->getContent(), true);

    expect($payload['report'])->toBe('seco_oll1_audit')
        ->and($payload['rows'])->toHaveCount(2)
        ->and($payload['rows'][0]['break_30m_compliant'])->toBe('yes')
        ->and($payload['weekly_totals'])->toHaveCount(1)
        ->and($payload['rectification_log'])->not->toBeEmpty();

    $csv = $this->get(AT_API.'/exports/seco?from=2027-01-18&to=2027-01-24&format=csv')->assertOk();
    expect($csv->headers->get('Content-Disposition'))->toContain('seco-oll1-audit-2027-01-18_2027-01-24.csv');

    $pdf = $this->get(AT_API.'/exports/seco?from=2027-01-18&to=2027-01-24&format=pdf')->assertOk();
    expect($pdf->headers->get('Content-Type'))->toContain('application/pdf')
        ->and(str_starts_with((string) $pdf->getContent(), '%PDF'))->toBeTrue();
});

it('seeds all TIMBRATURE translation keys idempotently across all 5 required locales (it-CH, de-CH, fr-CH, en, it-IT)', function (): void {
    $seeder = new TimbratureLocalizationSeeder;
    $seeder->run();
    $seeder->run(); // Idempotency check.

    $expectedCount = count(TimbratureFrontendTranslations::definitions());

    foreach (TimbratureLocalizationSeeder::FIVE_LOCALES as $locale) {
        $count = DB::table('translations')
            ->whereNull('tenant_id')
            ->where('locale', $locale)
            ->where('key', 'like', 'TIMBRATURE.%')
            ->count();

        expect($count)->toBe($expectedCount);
    }
});
