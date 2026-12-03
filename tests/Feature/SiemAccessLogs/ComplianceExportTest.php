<?php

declare(strict_types=1);

use App\Services\Audit\AuditChainCryptoService;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\SiemAccessLogs\Application\Services\PersonalDataAccessJournal;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;

require_once __DIR__.'/SiemSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    siemSetUp($this, 'owner');
    siemLog($this->tenant->id, ['user_id' => (string) $this->actor->id, 'is_sysadmin_action' => true, 'email_attempted' => '=cmd|calc']);
    siemLog($this->tenant->id, ['event_type' => 'LoginFailed']);
    siemLog($this->tenant->id, ['event_type' => 'ImpossibleTravelAlert', 'anomaly' => 'ImpossibleTravel', 'is_sysadmin_action' => false]);
    siemLog($this->otherTenant->id, ['is_sysadmin_action' => true]);
});

test('the Italian package holds the administrator access log, the chain verification and a signed manifest', function (): void {
    $package = $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'IT'])->assertCreated()
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->json('data');

    expect(array_keys($package['files']))->toBe(['access-log.json', 'access-log.csv', 'chain-verification.json', 'report.html'])
        ->and($package['regulation'])->toContain('Garante')
        ->and($package['manifest']['record_counts']['access_log'])->toBe(2)
        ->and($package['manifest']['chain']['access_log_status'])->toBe('valid')
        ->and($package['manifest']['retention']['required_months'])->toBe(6)
        ->and($package['manifest']['retention']['satisfied'])->toBeFalse();

    $rows = json_decode($package['files']['access-log.json'], true, flags: JSON_THROW_ON_ERROR);

    expect($rows)->toHaveCount(2)
        ->and(collect($rows)->pluck('event_type')->all())->toBe(['LoginSuccess', 'ImpossibleTravelAlert']);
});

test('every file of the package matches its SHA-256 in the manifest and the manifest signature verifies', function (): void {
    $package = $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'CH'])->assertCreated()->json('data');
    $crypto = app(AuditChainCryptoService::class);

    foreach ($package['files'] as $name => $content) {
        expect(hash('sha256', $content))->toBe($package['manifest']['files'][$name]['sha256'])
            ->and(strlen($content))->toBe($package['manifest']['files'][$name]['bytes']);
    }

    $manifest = $package['manifest'];
    $signature = $manifest['signature']['value'];
    unset($manifest['signature']);

    expect($crypto->verifySignature($crypto->canonicalJson($manifest), $signature))->toBeTrue();

    $manifest['record_counts']['access_log'] = 0;

    expect($crypto->verifySignature($crypto->canonicalJson($manifest), $signature))->toBeFalse();
});

test('the Swiss package adds the personal data journal and its chain verification', function (): void {
    app(PersonalDataAccessJournal::class)->record($this->tenant->id, (string) $this->actor->id, 'Employee', null, DataAccessAction::Read, '203.0.113.1');
    app(PersonalDataAccessJournal::class)->record($this->otherTenant->id, null, 'Employee', null, DataAccessAction::Read, null);

    $package = $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'CH'])->assertCreated()->json('data');
    $verification = json_decode($package['files']['chain-verification.json'], true, flags: JSON_THROW_ON_ERROR);
    $journal = json_decode($package['files']['personal-data-journal.json'], true, flags: JSON_THROW_ON_ERROR);

    expect($package['regulation'])->toContain('nLPD')
        ->and($package['manifest']['retention']['required_months'])->toBe(12)
        ->and($journal)->toHaveCount(1)
        ->and($journal[0]['subject_entity_type'])->toBe('Employee')
        ->and($verification['personal_data_journal']['status'])->toBe('valid')
        ->and($verification['access_log']['checked'])->toBe(3);
});

test('the package carries the proof of a broken chain', function (): void {
    $target = DB::table('user_access_logs')->where('tenant_id', $this->tenant->id)->where('chain_sequence', 2)->first();
    DB::table('user_access_logs')->where('id', $target->id)->update(['ip_address' => '198.51.100.250']);

    $package = $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'IT'])->assertCreated()->json('data');

    expect($package['manifest']['chain']['access_log_status'])->toBe('broken');
});

test('the package can cover every record of the tenant and is limited to a range', function (): void {
    $all = $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'IT', 'administrator_access_only' => false])->assertCreated()->json('data');
    $none = $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'IT', 'from' => now()->subYear()->toDateString(), 'to' => now()->subMonths(6)->toDateString()])->assertCreated()->json('data');

    expect($all['manifest']['record_counts']['access_log'])->toBe(3)
        ->and($none['manifest']['record_counts']['access_log'])->toBe(0);
});

test('the CSV neutralizes spreadsheet formulas', function (): void {
    $package = $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'IT', 'administrator_access_only' => false])->assertCreated()->json('data');

    expect($package['files']['access-log.csv'])->not->toContain(',=cmd|calc,')
        ->and($package['files']['access-log.csv'])->toContain("'=cmd|calc");
});

test('generating a package is itself journaled as an export of the access log', function (): void {
    $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'IT'])->assertCreated();

    $entry = PersonalDataAccessAuditLog::query()->forTenant($this->tenant->id)->firstOrFail();

    expect($entry->action)->toBe(DataAccessAction::Export)
        ->and($entry->subject_entity_type)->toBe('SysAdminAccessLogPackage')
        ->and($entry->actor_user_id)->toBe((string) $this->actor->id);
});

test('an unknown jurisdiction is refused', function (): void {
    $this->postJson(SIEM_API.'/compliance-exports', ['jurisdiction' => 'FR'])->assertUnprocessable();
    $this->postJson(SIEM_API.'/compliance-exports', [])->assertUnprocessable();
});
