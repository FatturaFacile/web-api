<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use App\Exceptions\BusinessRuleException;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\ModelNotFoundException;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Enums\SyncStatus;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;
use Modules\Wms\Scanning\Support\AutoResolution;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;
use Modules\Wms\Scanning\Support\ScanSubjectKey;

/**
 * The idempotent ledger of what terminals post. Every event carries a client uuid, the device, a sequence number and the time
 * it was scanned. The first delivery is applied inside one transaction together with its ledger row; a second delivery
 * (a lost answer, a retried queue) gets the stored answer back and posts nothing. An event the rules refuse (stock moved while
 * the terminal was offline, a closed count, a wrong bin) is kept as a conflict for a supervisor when it comes from the offline
 * queue. Before it becomes a conflict, the conflict policy of the device (manual, server wins, last write wins by client timestamp,
 * merge quantities) may close it; the policy and the reason are kept in the sync log.
 *
 * @phpstan-type SubmitResult array{client_event_uuid: string, sequence_number: int, status: string, already_processed: bool, result: array<string, mixed>|null, conflict: array{code: string, message: string}|null, auto_resolution: array{policy: string, note: string, conflict_code: ?string}|null}
 */
final class ScanSyncService
{
    /** `resolution` of an event a conflict policy closed (the supervisor's own are retry, accept and discard). */
    public const string AUTO_RESOLUTION = 'auto';

    public function __construct(
        private readonly ScanWorkflowService $workflows,
        private readonly ScanEventRecorder $events,
        private readonly ScanConflictResolver $conflicts,
    ) {}

    /**
     * Applies one event.
     *
     * @param  array{client_event_uuid: string, device_uid: string, sequence_number?: int, scanned_at?: ?string, workflow: string, operation?: string, payload: array<string, mixed>}  $event
     * @param  bool  $offline  Keep a refused event as a conflict (the queue of a terminal) instead of just refusing it.
     * @return SubmitResult
     */
    public function submit(string $tenantId, string $userId, array $event, bool $offline): array
    {
        $uuid = (string) $event['client_event_uuid'];
        $sequence = (int) ($event['sequence_number'] ?? 0);
        $stored = WmsScanSyncLog::query()->where('tenant_id', $tenantId)->where('client_event_uuid', $uuid)->first();

        if ($stored !== null) {
            return $this->replay($stored);
        }

        $workflow = ScanWorkflow::from($event['workflow']);
        $operation = (string) ($event['operation'] ?? 'commit');
        $payload = $event['payload'] + ['client_event_uuid' => $uuid, 'device_uid' => $event['device_uid']];
        $scannedAt = isset($event['scanned_at']) ? CarbonImmutable::parse($event['scanned_at']) : CarbonImmutable::now();

        try {
            if ($offline) {
                $this->conflicts->assertNotStale($tenantId, $workflow, $operation, $payload, (string) $event['device_uid'], $scannedAt, ScanSubjectKey::for($workflow, $payload));
            }

            $replayed = null;
            $outcome = DB::transaction(function () use ($tenantId, $userId, $event, $uuid, $sequence, $workflow, $operation, $payload, $scannedAt, &$replayed): ?ScanOutcome {
                $inserted = DB::table('wms_scan_sync_logs')->insertOrIgnore([
                    'id' => (string) Str::uuid7(),
                    'tenant_id' => $tenantId,
                    'device_id' => $this->deviceId($tenantId, (string) $event['device_uid']),
                    'device_uid' => (string) $event['device_uid'],
                    'user_id' => $userId,
                    'client_event_uuid' => $uuid,
                    'sequence_number' => $sequence,
                    'workflow' => $workflow->value,
                    'operation' => $operation,
                    'subject_key' => ScanSubjectKey::for($workflow, $payload),
                    'payload' => json_encode($payload, JSON_THROW_ON_ERROR),
                    'status' => SyncStatus::Processed->value,
                    'scanned_at' => $scannedAt,
                    'created_at' => now(),
                    'updated_at' => now(),
                ]);

                if ($inserted === 0) {
                    $replayed = WmsScanSyncLog::query()->where('tenant_id', $tenantId)->where('client_event_uuid', $uuid)->firstOrFail();

                    return null;
                }

                $outcome = $this->apply($workflow, $operation, $payload, $userId, (string) $event['device_uid']);

                DB::table('wms_scan_sync_logs')->where('tenant_id', $tenantId)->where('client_event_uuid', $uuid)->update([
                    'result' => json_encode($outcome->toArray(), JSON_THROW_ON_ERROR),
                    'processed_at' => now(),
                    'updated_at' => now(),
                ]);

                return $outcome;
            });
        } catch (ScanRuleViolation|StockRuleViolation|BusinessRuleException|ProcurementRuleViolation|ModelNotFoundException $violation) {
            return $this->refused($tenantId, $userId, $event, $workflow, $operation, $payload, $scannedAt, $violation, $offline);
        }

        if ($outcome === null && $replayed !== null) {
            return $this->replay($replayed);
        }

        $this->events->record($tenantId, $userId, [
            'workflow' => $workflow->value,
            'operation' => $operation,
            'step' => $payload['step'] ?? null,
            'device_uid' => (string) $event['device_uid'],
            'client_event_uuid' => $uuid,
            'scanned_at' => $scannedAt->toIso8601String(),
        ], (string) ($payload['scan'] ?? ($payload['scans'][0]['scan'] ?? '')), null, null, $outcome->feedback ?? ScanFeedback::success('processed'));

        return [
            'client_event_uuid' => $uuid,
            'sequence_number' => $sequence,
            'status' => SyncStatus::Processed->value,
            'already_processed' => false,
            'result' => $outcome?->toArray(),
            'conflict' => null,
            'auto_resolution' => null,
        ];
    }

    /**
     * Applies the events of a device's offline queue in sequence order. One event failing never stops the others.
     *
     * @param  list<array{client_event_uuid: string, device_uid: string, sequence_number?: int, scanned_at?: ?string, workflow: string, operation?: string, payload: array<string, mixed>}>  $events
     * @return array{processed: int, duplicates: int, conflicts: int, auto_resolved: int, results: list<array<string, mixed>>}
     */
    public function push(string $tenantId, string $userId, array $events): array
    {
        usort($events, static fn (array $a, array $b): int => [(int) ($a['sequence_number'] ?? 0), (string) ($a['scanned_at'] ?? '')] <=> [(int) ($b['sequence_number'] ?? 0), (string) ($b['scanned_at'] ?? '')]);

        $summary = ['processed' => 0, 'duplicates' => 0, 'conflicts' => 0, 'auto_resolved' => 0, 'results' => []];

        foreach ($events as $event) {
            $result = $this->submit($tenantId, $userId, $event, true);

            if ($result['already_processed']) {
                $summary['duplicates']++;
            } elseif ($result['status'] === SyncStatus::Conflict->value) {
                $summary['conflicts']++;
            } elseif ($result['auto_resolution'] !== null) {
                $summary['auto_resolved']++;
            } else {
                $summary['processed']++;
            }

            $summary['results'][] = $result;
        }

        return $summary;
    }

    /**
     * A supervisor's decision on a conflict: run the event again now ("retry"), mark it handled by hand ("accept") or drop it
     * ("discard"). A retry that is refused again keeps the conflict with the new reason.
     *
     * @return array{status: string, result: array<string, mixed>|null, conflict: array{code: string, message: string}|null}
     */
    public function resolve(WmsScanSyncLog $log, string $action, ?string $note, string $userId): array
    {
        if ($log->status !== SyncStatus::Conflict->value) {
            throw new BusinessRuleException(__('wms_scanning.errors.not_a_conflict'));
        }

        $status = SyncStatus::Resolved;
        $result = null;

        if ($action === 'retry') {
            try {
                $workflow = ScanWorkflow::from($log->workflow);
                $outcome = DB::transaction(fn (): ScanOutcome => $this->apply($workflow, $log->operation, $log->payload, $userId, $log->device_uid));
                $result = $outcome->toArray();
            } catch (ScanRuleViolation|StockRuleViolation|BusinessRuleException|ProcurementRuleViolation|ModelNotFoundException $violation) {
                [$code, $message] = $this->describe($violation);
                $log->update(['conflict_code' => $code, 'conflict_message' => $message]);

                return ['status' => SyncStatus::Conflict->value, 'result' => null, 'conflict' => ['code' => $code, 'message' => $message]];
            }
        } elseif ($action === 'discard') {
            $status = SyncStatus::Discarded;
        }

        $log->update([
            'status' => $status->value,
            'resolution' => $action,
            'resolution_note' => $note,
            'resolved_by' => $userId,
            'resolved_at' => now(),
            'result' => $result ?? $log->result,
            'processed_at' => $result !== null ? now() : $log->processed_at,
        ]);

        return ['status' => $status->value, 'result' => $result, 'conflict' => null];
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function apply(ScanWorkflow $workflow, string $operation, array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        return $operation === 'burst'
            ? $this->workflows->burst($payload, $userId, $deviceUid)
            : $this->workflows->commit($workflow, $payload, $userId, $deviceUid);
    }

    /**
     * @param  array<string, mixed>  $event
     * @param  array<string, mixed>  $payload
     * @return SubmitResult
     */
    private function refused(string $tenantId, string $userId, array $event, ScanWorkflow $workflow, string $operation, array $payload, CarbonImmutable $scannedAt, \Throwable $violation, bool $offline): array
    {
        [$code, $message] = $this->describe($violation);
        $uuid = (string) $event['client_event_uuid'];
        $feedback = $violation instanceof ScanRuleViolation ? $violation->feedback : ScanFeedback::error('rule_violation', null, ['reason' => $message]);

        $this->events->record($tenantId, $userId, [
            'workflow' => $workflow->value,
            'operation' => $operation,
            'step' => $payload['step'] ?? null,
            'device_uid' => (string) $event['device_uid'],
            'client_event_uuid' => $uuid,
            'scanned_at' => $scannedAt->toIso8601String(),
        ], (string) ($payload['scan'] ?? ($payload['scans'][0]['scan'] ?? '')), null, null, $feedback);

        $subjectKey = ScanSubjectKey::for($workflow, $payload);
        $refusal = ['accepted' => false, 'feedback' => $feedback->toArray(), 'data' => (object) []];

        if ($offline) {
            $auto = $this->conflicts->attempt($tenantId, $userId, $workflow, $operation, $payload, (string) $event['device_uid'], $scannedAt, $subjectKey, $code);

            if ($auto !== null) {
                return $this->autoResolved($tenantId, $userId, $event, $workflow, $operation, $payload, $scannedAt, $subjectKey, $code, $message, $refusal, $auto);
            }

            WmsScanSyncLog::query()->firstOrCreate(
                ['tenant_id' => $tenantId, 'client_event_uuid' => $uuid],
                [
                    'device_id' => $this->deviceId($tenantId, (string) $event['device_uid']),
                    'device_uid' => (string) $event['device_uid'],
                    'user_id' => $userId,
                    'sequence_number' => (int) ($event['sequence_number'] ?? 0),
                    'workflow' => $workflow->value,
                    'operation' => $operation,
                    'subject_key' => $subjectKey,
                    'payload' => $payload,
                    'status' => SyncStatus::Conflict->value,
                    'conflict_code' => $code,
                    'conflict_message' => $message,
                    'scanned_at' => $scannedAt,
                ],
            );
        }

        return [
            'client_event_uuid' => $uuid,
            'sequence_number' => (int) ($event['sequence_number'] ?? 0),
            'status' => SyncStatus::Conflict->value,
            'already_processed' => false,
            'result' => $refusal,
            'conflict' => ['code' => $code, 'message' => $message],
            'auto_resolution' => null,
        ];
    }

    /**
     * Keeps the event the conflict policy closed: the refusal that raised it, the policy and the note, in the sync log. An event
     * applied again also leaves its outcome and a scan record.
     *
     * @param  array<string, mixed>  $event
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $refusal
     * @return SubmitResult
     */
    private function autoResolved(string $tenantId, string $userId, array $event, ScanWorkflow $workflow, string $operation, array $payload, CarbonImmutable $scannedAt, ?string $subjectKey, string $code, string $message, array $refusal, AutoResolution $auto): array
    {
        $uuid = (string) $event['client_event_uuid'];
        $sequence = (int) ($event['sequence_number'] ?? 0);
        $result = $auto->outcome?->toArray() ?? $refusal;

        WmsScanSyncLog::query()->firstOrCreate(
            ['tenant_id' => $tenantId, 'client_event_uuid' => $uuid],
            [
                'device_id' => $this->deviceId($tenantId, (string) $event['device_uid']),
                'device_uid' => (string) $event['device_uid'],
                'user_id' => $userId,
                'sequence_number' => $sequence,
                'workflow' => $workflow->value,
                'operation' => $operation,
                'subject_key' => $subjectKey,
                'payload' => $payload,
                'result' => $result,
                'status' => $auto->status->value,
                'conflict_code' => $code,
                'conflict_message' => $message,
                'scanned_at' => $scannedAt,
                'processed_at' => $auto->applied() ? now() : null,
                'resolved_at' => now(),
                'resolution' => self::AUTO_RESOLUTION,
                'resolution_note' => $auto->note,
                'auto_resolution_policy' => $auto->policy->value,
            ],
        );

        if ($auto->outcome !== null) {
            $this->events->record($tenantId, $userId, [
                'workflow' => $workflow->value,
                'operation' => $operation,
                'step' => $payload['step'] ?? null,
                'device_uid' => (string) $event['device_uid'],
                'client_event_uuid' => $uuid,
                'scanned_at' => $scannedAt->toIso8601String(),
            ], (string) ($payload['scan'] ?? ($payload['scans'][0]['scan'] ?? '')), null, null, $auto->outcome->feedback);
        }

        return [
            'client_event_uuid' => $uuid,
            'sequence_number' => $sequence,
            'status' => $auto->status->value,
            'already_processed' => false,
            'result' => $result,
            'conflict' => null,
            'auto_resolution' => ['policy' => $auto->policy->value, 'note' => $auto->note, 'conflict_code' => $code],
        ];
    }

    /**
     * @return SubmitResult
     */
    private function replay(WmsScanSyncLog $log): array
    {
        return [
            'client_event_uuid' => $log->client_event_uuid,
            'sequence_number' => $log->sequence_number,
            'status' => $log->status,
            'already_processed' => true,
            'result' => $log->result,
            'conflict' => $log->status === SyncStatus::Conflict->value ? ['code' => (string) $log->conflict_code, 'message' => (string) $log->conflict_message] : null,
            'auto_resolution' => $log->auto_resolution_policy !== null
                ? ['policy' => $log->auto_resolution_policy, 'note' => (string) $log->resolution_note, 'conflict_code' => $log->conflict_code]
                : null,
        ];
    }

    /**
     * The conflict code and the text of a refusal.
     *
     * @return array{0: string, 1: string}
     */
    private function describe(\Throwable $violation): array
    {
        return match (true) {
            $violation instanceof ScanRuleViolation => [$violation->feedback->code, $violation->feedback->message],
            $violation instanceof ModelNotFoundException => ['record_missing', (string) __('wms_scanning.errors.record_missing')],
            $violation instanceof StockRuleViolation => ['stock_rule', $violation->getMessage()],
            $violation instanceof ProcurementRuleViolation => ['procurement_rule', $violation->getMessage()],
            default => ['rule_violation', $violation->getMessage()],
        };
    }

    private function deviceId(string $tenantId, string $deviceUid): ?string
    {
        $id = WmsScannerDevice::query()->where('tenant_id', $tenantId)->where('device_uid', $deviceUid)->value('id');

        return $id !== null ? (string) $id : null;
    }
}
