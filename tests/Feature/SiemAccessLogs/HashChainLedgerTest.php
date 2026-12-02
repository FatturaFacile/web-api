<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SiemAccessLogs\Application\Services\ChainVerifier;
use Modules\SiemAccessLogs\Application\Services\ImmutableLedger;
use Modules\SiemAccessLogs\Domain\Exceptions\ImmutableRecordException;
use Modules\SiemAccessLogs\Domain\Services\HashChain;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;
use Modules\SiemAccessLogs\Models\UserAccessLog;

require_once __DIR__.'/SiemSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    siemSetUp($this);
});

test('each record chains the SHA-256 hash of the previous one, starting from the genesis hash', function (): void {
    $first = siemLog($this->tenant->id);
    $second = siemLog($this->tenant->id, ['event_type' => 'Logout']);

    expect($first->chain_sequence)->toBe(1)
        ->and($first->previous_hash)->toBe(HashChain::GENESIS)
        ->and($second->chain_sequence)->toBe(2)
        ->and($second->previous_hash)->toBe($first->immutable_hash)
        ->and($second->immutable_hash)->toBe((new HashChain)->hash($first->immutable_hash, $second->chainPayload()))
        ->and($second->immutable_hash)->toMatch('/^[0-9a-f]{64}$/');
});

test('the tenants and the system level have independent chains', function (): void {
    siemLog($this->tenant->id);
    siemLog($this->tenant->id);
    $other = siemLog($this->otherTenant->id);
    $system = siemLog(null, ['event_type' => 'LoginFailed']);

    expect($other->chain_sequence)->toBe(1)
        ->and($other->previous_hash)->toBe(HashChain::GENESIS)
        ->and($system->chain_key)->toBe(ImmutableLedger::GLOBAL_CHAIN)
        ->and($system->chain_sequence)->toBe(1);
});

test('an intact chain verifies and reports its head hash', function (): void {
    siemLog($this->tenant->id);
    siemLog($this->tenant->id, ['metadata' => ['reason' => 'x', 'nested' => ['b' => 2, 'a' => 1]]]);
    $last = siemLog($this->tenant->id, ['geo_latitude' => null, 'geo_longitude' => null, 'geo_country_code' => null]);

    $result = app(ChainVerifier::class)->verify(UserAccessLog::class, $this->tenant->id);

    expect($result['status'])->toBe('valid')
        ->and($result['checked'])->toBe(3)
        ->and($result['head_hash'])->toBe($last->immutable_hash)
        ->and($result['broken_at_sequence'])->toBeNull();
});

test('an empty chain is reported as empty, not as valid', function (): void {
    expect(app(ChainVerifier::class)->verify(UserAccessLog::class, $this->tenant->id)['status'])->toBe('empty');
});

test('the model refuses to update or delete an audit record', function (): void {
    $log = siemLog($this->tenant->id);

    expect(fn () => $log->update(['ip_address' => '198.51.100.1']))->toThrow(ImmutableRecordException::class)
        ->and(fn () => $log->delete())->toThrow(ImmutableRecordException::class);
});

test('a record edited straight in the database breaks the chain at its sequence', function (): void {
    siemLog($this->tenant->id);
    $target = siemLog($this->tenant->id);
    siemLog($this->tenant->id);

    DB::table('user_access_logs')->where('id', $target->id)->update(['ip_address' => '198.51.100.99']);

    $result = app(ChainVerifier::class)->verify(UserAccessLog::class, $this->tenant->id);

    expect($result['status'])->toBe('broken')
        ->and($result['broken_at_sequence'])->toBe(2)
        ->and($result['reason'])->toBe('hash_mismatch');
});

test('a record deleted from the database is detected as a gap', function (): void {
    siemLog($this->tenant->id);
    $middle = siemLog($this->tenant->id);
    siemLog($this->tenant->id);

    DB::table('user_access_logs')->where('id', $middle->id)->delete();

    $result = app(ChainVerifier::class)->verify(UserAccessLog::class, $this->tenant->id);

    expect($result['status'])->toBe('broken')
        ->and($result['broken_at_sequence'])->toBe(2)
        ->and($result['reason'])->toBe('missing_record');
});

test('the verification of one tenant does not see the records of another', function (): void {
    siemLog($this->tenant->id);
    $foreign = siemLog($this->otherTenant->id);
    DB::table('user_access_logs')->where('id', $foreign->id)->update(['ip_address' => '198.51.100.99']);

    expect(app(ChainVerifier::class)->verify(UserAccessLog::class, $this->tenant->id)['status'])->toBe('valid')
        ->and(app(ChainVerifier::class)->verify(UserAccessLog::class, $this->otherTenant->id)['status'])->toBe('broken');
});

test('the personal data journal is chained and append only as well', function (): void {
    $ledger = app(ImmutableLedger::class);
    $entry = $ledger->append(PersonalDataAccessAuditLog::class, $this->tenant->id, [
        'actor_user_id' => $this->actor->id, 'subject_entity_type' => 'Employee', 'subject_entity_id' => (string) Str::uuid(),
        'action' => 'Read', 'ip_address' => '203.0.113.10',
    ]);
    $ledger->append(PersonalDataAccessAuditLog::class, $this->tenant->id, ['subject_entity_type' => 'Employee', 'action' => 'Export']);

    expect(app(ChainVerifier::class)->verify(PersonalDataAccessAuditLog::class, $this->tenant->id)['checked'])->toBe(2)
        ->and(fn () => $entry->delete())->toThrow(ImmutableRecordException::class);

    DB::table('personal_data_access_audit_logs')->where('id', $entry->id)->update(['action' => 'Delete']);

    expect(app(ChainVerifier::class)->verify(PersonalDataAccessAuditLog::class, $this->tenant->id)['status'])->toBe('broken');
});
