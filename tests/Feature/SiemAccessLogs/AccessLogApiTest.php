<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SiemAccessLogs\Application\Services\PersonalDataAccessJournal;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;

require_once __DIR__.'/SiemSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    siemSetUp($this, 'owner');
});

test('the access log is searched by event, platform, country, address, administrator actions and anomaly', function (): void {
    siemLog($this->tenant->id, ['event_type' => 'LoginSuccess', 'client_platform' => 'Web']);
    siemLog($this->tenant->id, ['event_type' => 'LoginFailed', 'client_platform' => 'FlutterMobile', 'geo_country_code' => 'DE', 'ip_address' => '198.51.100.5', 'anomaly' => 'BruteForce']);
    siemLog($this->tenant->id, ['event_type' => 'ImpossibleTravelAlert', 'client_platform' => 'WpfDesktop', 'anomaly' => 'ImpossibleTravel', 'is_sysadmin_action' => true]);
    siemLog($this->otherTenant->id, ['event_type' => 'LoginSuccess']);

    $this->getJson(SIEM_API.'/access-logs')->assertOk()->assertJsonCount(3, 'data')->assertJsonPath('meta.total', 3);
    $this->getJson(SIEM_API.'/access-logs?event_type=LoginFailed')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.anomaly', 'BruteForce');
    $this->getJson(SIEM_API.'/access-logs?client_platform=WpfDesktop')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SIEM_API.'/access-logs?country_code=de')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SIEM_API.'/access-logs?ip_address=198.51.100.5')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SIEM_API.'/access-logs?sysadmin_only=1')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SIEM_API.'/access-logs?anomaly=ImpossibleTravel')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SIEM_API.'/access-logs?anomalies_only=1')->assertOk()->assertJsonCount(2, 'data');
});

test('the access log is searched by user and by range, newest first, with the hash verification of every row', function (): void {
    $old = siemLog($this->tenant->id, ['user_id' => (string) $this->actor->id]);
    DB::table('user_access_logs')->where('id', $old->id)->update(['occurred_at' => now()->subDays(10)->format('Y-m-d H:i:s.u')]);
    $recent = siemLog($this->tenant->id, ['user_id' => (string) $this->actor->id]);
    siemLog($this->tenant->id);

    $this->getJson(SIEM_API.'/access-logs?user_id='.$this->actor->id)->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(SIEM_API.'/access-logs?from='.now()->subDay()->toDateString())->assertOk()->assertJsonCount(2, 'data');

    $rows = $this->getJson(SIEM_API.'/access-logs?user_id='.$this->actor->id)->json('data');

    expect($rows[0]['id'])->toBe($recent->id)
        ->and($rows[0]['hash_verified'])->toBeTrue()
        ->and($rows[0]['user']['email'])->toBe($this->actor->email);
});

test('a record edited in the database is shown as tampered and the chain endpoint reports where it breaks', function (): void {
    siemLog($this->tenant->id);
    $target = siemLog($this->tenant->id);
    siemLog($this->tenant->id);

    $this->getJson(SIEM_API.'/access-logs/verify-chain')->assertOk()
        ->assertJsonPath('data.access_log.status', 'valid')
        ->assertJsonPath('data.access_log.checked', 3)
        ->assertJsonPath('data.personal_data_journal.status', 'empty');

    DB::table('user_access_logs')->where('id', $target->id)->update(['geo_city' => 'Elsewhere']);

    $this->getJson(SIEM_API.'/access-logs/verify-chain')->assertOk()
        ->assertJsonPath('data.access_log.status', 'broken')
        ->assertJsonPath('data.access_log.broken_at_sequence', 2);

    $row = collect($this->getJson(SIEM_API.'/access-logs')->json('data'))->firstWhere('id', $target->id);

    expect($row['hash_verified'])->toBeFalse();
});

test('the dashboard counts the sessions, the failures, the alerts, the HTTP errors and the dead-letter jobs of the last 24 hours', function (): void {
    siemSession($this->actor, $this->tenant->id);
    siemSession($this->actor, $this->tenant->id, ['revoked_at' => now()]);
    siemLog($this->tenant->id, ['event_type' => 'LoginFailed', 'anomaly' => 'BruteForce']);
    siemLog($this->tenant->id, ['event_type' => 'MfaChallengeFailed']);
    siemLog($this->tenant->id, ['event_type' => 'ImpossibleTravelAlert', 'anomaly' => 'ImpossibleTravel', 'geo_country_code' => 'JP', 'geo_city' => 'Tokyo', 'geo_latitude' => 35.6762, 'geo_longitude' => 139.6503]);
    siemLog($this->tenant->id, ['event_type' => 'LoginSuccess']);

    foreach ([404, 422, 500, 502] as $status) {
        $this->postJson('/api/v1/telemetry/errors', ['errors' => [['service_component' => 'AngularWeb', 'message' => 'x', 'http_status_code' => $status]]])->assertStatus(202);
    }
    $this->postJson('/api/v1/telemetry/errors', ['errors' => [['service_component' => 'QueueWorker', 'message' => 'job failed', 'severity' => 'Critical']]])->assertStatus(202);

    $kpis = $this->getJson(SIEM_API.'/dashboard')->assertOk()->json('data.kpis');

    expect($kpis['active_sessions'])->toBe(1)
        ->and($kpis['failed_logins_24h'])->toBe(2)
        ->and($kpis['security_alerts_24h'])->toBe(2)
        ->and($kpis['brute_force_24h'])->toBe(1)
        ->and($kpis['impossible_travel_24h'])->toBe(1)
        ->and($kpis['http_4xx_24h'])->toBe(2)
        ->and($kpis['http_5xx_24h'])->toBe(2)
        ->and($kpis['dead_letter_jobs_24h'])->toBe(1);
});

test('the dashboard origins highlight the places of an impossible travel', function (): void {
    siemLog($this->tenant->id, ['event_type' => 'LoginSuccess']);
    siemLog($this->tenant->id, ['event_type' => 'LoginSuccess', 'geo_country_code' => 'JP', 'geo_city' => 'Tokyo', 'geo_latitude' => 35.6762, 'geo_longitude' => 139.6503]);
    siemLog($this->tenant->id, ['event_type' => 'ImpossibleTravelAlert', 'anomaly' => 'ImpossibleTravel', 'geo_country_code' => 'JP', 'geo_city' => 'Tokyo', 'geo_latitude' => 35.6762, 'geo_longitude' => 139.6503]);

    $origins = collect($this->getJson(SIEM_API.'/dashboard')->assertOk()->json('data.origins'))->keyBy('city');

    expect($origins['Zurich']['anomalous'])->toBeFalse()
        ->and($origins['Zurich']['logins'])->toBe(1)
        ->and($origins['Tokyo']['anomalous'])->toBeTrue()
        ->and($origins['Tokyo']['logins'])->toBe(1);
});

test('the console is closed to roles without the siem module and open to a member granted siem.read', function (): void {
    $accountant = treasuryActor($this, 'accountant');

    foreach (['dashboard', 'access-logs', 'access-logs/verify-chain', 'technical-errors', 'personal-data-journal', 'sessions'] as $path) {
        $this->getJson(SIEM_API.'/'.$path)->assertForbidden();
    }
    $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'IT'])->assertForbidden();

    $ciso = siemMember($this);
    $ciso->tenants()->updateExistingPivot($this->tenant->id, ['permissions' => json_encode(['siem.read'])]);
    treasuryActAs($this, $ciso);

    $this->getJson(SIEM_API.'/dashboard')->assertOk();
    $this->deleteJson(SIEM_API.'/sessions/'.Str::uuid())->assertForbidden();
    expect($accountant->id)->not->toBe($ciso->id);
});

test('the access log of a company never shows the records of another', function (): void {
    siemLog($this->otherTenant->id, ['ip_address' => '198.51.100.99']);

    $this->getJson(SIEM_API.'/access-logs?ip_address=198.51.100.99')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(SIEM_API.'/dashboard')->assertOk()->assertJsonPath('data.kpis.failed_logins_24h', 0);
});

test('the access log validates its filters', function (): void {
    $this->getJson(SIEM_API.'/access-logs?event_type=Nope')->assertUnprocessable();
    $this->getJson(SIEM_API.'/access-logs?ip_address=not-an-ip')->assertUnprocessable();
    $this->getJson(SIEM_API.'/access-logs?per_page=500')->assertUnprocessable();
    $this->getJson(SIEM_API.'/access-logs?from=2027-02-01&to=2027-01-01')->assertUnprocessable();
});

test('the personal data journal lists the operations, filtered by entity and action, with the actor', function (): void {
    $journal = app(PersonalDataAccessJournal::class);
    $journal->record($this->tenant->id, (string) $this->actor->id, 'Employee', (string) Str::uuid(), DataAccessAction::Read, '203.0.113.1');
    $journal->record($this->tenant->id, (string) $this->actor->id, 'Employee', null, DataAccessAction::Export, '203.0.113.1');
    $journal->record($this->tenant->id, (string) $this->actor->id, 'Contact', null, DataAccessAction::Delete, '203.0.113.1');
    $journal->record($this->otherTenant->id, null, 'Employee', null, DataAccessAction::Read, null);

    $this->getJson(SIEM_API.'/personal-data-journal')->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(SIEM_API.'/personal-data-journal?entity_type=Employee')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(SIEM_API.'/personal-data-journal?action=Export')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.actor.email', $this->actor->email)
        ->assertJsonPath('data.0.hash_verified', true);
});
