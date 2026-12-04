<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Laravel\Sanctum\PersonalAccessToken;
use Modules\SiemAccessLogs\Application\Commands\AccessAttemptOutcome;
use Modules\SiemAccessLogs\Application\Commands\RecordAccessAttemptCommand;
use Modules\SiemAccessLogs\Application\Commands\RecordAccessAttemptHandler;
use Modules\SiemAccessLogs\Application\Services\SecurityAlertNotifier;
use Modules\SiemAccessLogs\Application\Services\ThreatDetectionService;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Models\UserAccessLog;

require_once __DIR__.'/SiemSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    siemSetUp($this);
    config([
        'siem.geoip.trust_headers' => false,
        'siem.geoip.overrides' => [
            '203.0.113.0/24' => ['country' => 'CH', 'city' => 'Zurich', 'latitude' => 47.3769, 'longitude' => 8.5417],
            '198.51.100.0/24' => ['country' => 'JP', 'city' => 'Tokyo', 'latitude' => 35.6762, 'longitude' => 139.6503],
        ],
        'siem.brute_force.account_threshold' => 3,
        'siem.brute_force.ip_threshold' => 50,
    ]);
    Cache::flush();
});

function siemAttempt(object $test, AccessEventType $event, string $ip, ?string $email = null, ?string $userId = null, array $metadata = []): AccessAttemptOutcome
{
    return app(RecordAccessAttemptHandler::class)->handle(new RecordAccessAttemptCommand(
        eventType: $event, tenantId: $test->tenant->id, userId: $userId, emailAttempted: $email, ipAddress: $ip, userAgent: 'Mozilla/5.0 Chrome/130', metadata: $metadata,
    ));
}

test('a burst of failed sign-ins against one account is flagged as brute force and alerts the administrators once', function (): void {
    $this->mock(SecurityAlertNotifier::class)->shouldReceive('alert')->once()->with($this->tenant->id, 'brute_force', Mockery::type('array'));

    $outcomes = collect(range(1, 4))->map(fn (): AccessAttemptOutcome => siemAttempt($this, AccessEventType::LoginFailed, '203.0.113.50', 'Mario.Rossi@example.ch'));

    expect($outcomes[0]->anomaly)->toBeNull()
        ->and($outcomes[1]->anomaly)->toBeNull()
        ->and($outcomes[2]->anomaly)->toBe(AccessAnomaly::BruteForce)
        ->and($outcomes[3]->anomaly)->toBe(AccessAnomaly::BruteForce)
        ->and($outcomes[3]->log->metadata['detected_by'])->toBe('account')
        ->and($outcomes[3]->log->metadata['failures_in_window'])->toBe(4);
});

test('a burst from one address is flagged whoever the accounts are', function (): void {
    config(['siem.brute_force.account_threshold' => 100, 'siem.brute_force.ip_threshold' => 3]);
    $this->mock(SecurityAlertNotifier::class)->shouldReceive('alert')->once();

    $last = null;
    foreach (['a@x.ch', 'b@x.ch', 'c@x.ch'] as $email) {
        $last = siemAttempt($this, AccessEventType::LoginFailed, '203.0.113.60', $email);
    }

    expect($last->anomaly)->toBe(AccessAnomaly::BruteForce)->and($last->log->metadata['detected_by'])->toBe('ip');
});

test('failures of a second factor count as failed sign-ins', function (): void {
    $this->mock(SecurityAlertNotifier::class)->shouldReceive('alert')->once();

    siemAttempt($this, AccessEventType::LoginFailed, '203.0.113.70', 'm@x.ch', (string) $this->actor->id);
    siemAttempt($this, AccessEventType::MfaChallengeFailed, '203.0.113.70', 'm@x.ch', (string) $this->actor->id);
    $third = siemAttempt($this, AccessEventType::MfaChallengeFailed, '203.0.113.70', 'm@x.ch', (string) $this->actor->id);

    expect($third->anomaly)->toBe(AccessAnomaly::BruteForce);
});

test('the attempted e-mail is stored masked and the metadata is scrubbed of secrets', function (): void {
    $outcome = siemAttempt($this, AccessEventType::LoginFailed, '203.0.113.80', 'Mario.Rossi@example.ch', null, ['password' => 'hunter2', 'note' => 'IBAN CH9300762011623852957']);

    expect($outcome->log->email_attempted)->toBe('m***@example.ch')
        ->and($outcome->log->metadata['password'])->toBe('[REDACTED]')
        ->and($outcome->log->metadata['note'])->toBe('IBAN [REDACTED:IBAN]')
        ->and($outcome->log->geo_country_code)->toBe('CH');
});

test('zurich then tokyo within seconds is an impossible travel: alert record, blocked address, ended sessions and a notification', function (): void {
    $userId = (string) $this->actor->id;
    $session = siemSession($this->actor, $this->tenant->id, ['ip_address' => '198.51.100.7', 'started_at' => now()->subMinute()]);
    $tokenId = substr($session->jwt_id_jti, 2);

    $this->mock(SecurityAlertNotifier::class)->shouldReceive('alert')->once()->with($this->tenant->id, 'impossible_travel', Mockery::on(fn (array $r): bool => $r['distance'] > 9000));

    $first = siemAttempt($this, AccessEventType::LoginSuccess, '203.0.113.5', null, $userId);
    $second = siemAttempt($this, AccessEventType::LoginSuccess, '198.51.100.7', null, $userId);

    expect($first->alert)->toBeNull()
        ->and($second->blocked)->toBeTrue()
        ->and($second->anomaly)->toBe(AccessAnomaly::ImpossibleTravel)
        ->and($second->alert->event_type)->toBe(AccessEventType::ImpossibleTravelAlert)
        ->and($second->alert->anomaly)->toBe(AccessAnomaly::ImpossibleTravel)
        ->and($second->alert->metadata['speed_kmh'])->toBeGreaterThan(900)
        ->and($second->alert->metadata['trigger_log_id'])->toBe($second->log->id)
        ->and(app(ThreatDetectionService::class)->isBlocked($userId, '198.51.100.7'))->toBeTrue()
        ->and($session->refresh()->revoked_at)->not->toBeNull()
        ->and($session->revocation_reason)->toBe('impossible_travel')
        ->and(PersonalAccessToken::find($tokenId))->toBeNull();
});

test('a plausible move between two cities raises no alert', function (): void {
    $this->mock(SecurityAlertNotifier::class)->shouldNotReceive('alert');
    config(['siem.geoip.overrides' => [
        '203.0.113.0/24' => ['country' => 'CH', 'city' => 'Zurich', 'latitude' => 47.3769, 'longitude' => 8.5417],
        '192.0.2.0/24' => ['country' => 'CH', 'city' => 'Bern', 'latitude' => 46.9480, 'longitude' => 7.4474],
    ]]);
    $userId = (string) $this->actor->id;

    // Zurich to Bern is about 95 km: back-dated by two hours the first sign-in leaves ample time for it.
    $first = siemAttempt($this, AccessEventType::LoginSuccess, '203.0.113.5', null, $userId);
    DB::table('user_access_logs')->where('id', $first->log->id)->update(['occurred_at' => now()->subHours(2)->format('Y-m-d H:i:s.u')]);

    $second = siemAttempt($this, AccessEventType::LoginSuccess, '192.0.2.9', null, $userId);

    expect($second->alert)->toBeNull()
        ->and(UserAccessLog::query()->where('event_type', 'ImpossibleTravelAlert')->count())->toBe(0);
});

test('an address without a known location never raises an impossible travel', function (): void {
    $this->mock(SecurityAlertNotifier::class)->shouldNotReceive('alert');
    $userId = (string) $this->actor->id;

    siemAttempt($this, AccessEventType::LoginSuccess, '203.0.113.5', null, $userId);
    $unknown = siemAttempt($this, AccessEventType::LoginSuccess, '192.0.2.200', null, $userId);

    expect($unknown->alert)->toBeNull()->and($unknown->log->geo_latitude)->toBeNull();
});
