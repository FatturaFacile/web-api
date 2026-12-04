<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use App\Exceptions\BusinessRuleException;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\ModelNotFoundException;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Enums\SyncStatus;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;
use Modules\Wms\Scanning\Support\AutoResolution;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * Applies the conflict policy of a terminal to an offline event the rules refused, before it reaches the supervisor console.
 * Returns how the event was closed, or null when a supervisor has to decide (policy manual, a retry refused again, a flow the
 * policy does not cover).
 *
 *  - server_wins: the event is dropped, the server state stands.
 *  - last_write_wins: judged by the client timestamps. When another device wrote to the same subject (pick line, count of a bin,
 *    order...) later than this event was scanned, the event is dropped; when nothing newer exists it is applied again with the
 *    overrides allowed (over receipt, supervisor override).
 *  - merge_quantities: an inventory count event is applied again as an addition to the current count of the line.
 */
final class ScanConflictResolver
{
    /** Overrides granted to an event that is the newest write. */
    private const array OVERRIDES = ['allow_override' => true, 'allow_over_receipt' => true];

    public function __construct(
        private readonly ScanConflictPolicyService $policies,
        private readonly ScanWorkflowService $workflows,
    ) {}

    /**
     * @param  array<string, mixed>  $payload
     */
    public function attempt(string $tenantId, string $userId, ScanWorkflow $workflow, string $operation, array $payload, string $deviceUid, CarbonImmutable $scannedAt, ?string $subjectKey, string $code): ?AutoResolution
    {
        $policy = $this->policies->forDevice($tenantId, $deviceUid);

        return match ($policy) {
            ConflictPolicy::Manual => null,
            ConflictPolicy::ServerWins => new AutoResolution($policy, SyncStatus::Discarded, (string) __('wms_scanning.sync.server_wins', ['code' => $code])),
            ConflictPolicy::LastWriteWins => $this->lastWriteWins($policy, $tenantId, $userId, $workflow, $operation, $payload, $deviceUid, $scannedAt, $subjectKey),
            ConflictPolicy::MergeQuantities => $this->mergeQuantities($policy, $userId, $workflow, $operation, $payload, $deviceUid),
        };
    }

    /**
     * A count that replaces a quantity (a typed count, a burst in "set" mode) is out of date when another terminal counted the same
     * bin after it was scanned: applying it would silently overwrite the newer count. Only a company that chose a conflict policy
     * wants this checked (with the manual policy the event is applied as it always was); the policy then decides what becomes of it.
     *
     * @param  array<string, mixed>  $payload
     *
     * @throws ScanRuleViolation
     */
    public function assertNotStale(string $tenantId, ScanWorkflow $workflow, string $operation, array $payload, string $deviceUid, CarbonImmutable $scannedAt, ?string $subjectKey): void
    {
        if ($workflow !== ScanWorkflow::InventoryCount || $subjectKey === null || ! $this->replacesQuantity($operation, $payload)) {
            return;
        }

        if ($this->policies->forDevice($tenantId, $deviceUid) === ConflictPolicy::Manual) {
            return;
        }

        $newer = $this->newerWrite($tenantId, $subjectKey, $deviceUid, $scannedAt);

        if ($newer !== null) {
            throw ScanRuleViolation::because('stale_count', ['device' => $newer->device_uid, 'at' => $newer->scanned_at->toIso8601String()]);
        }
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function replacesQuantity(string $operation, array $payload): bool
    {
        return $operation === 'burst' ? (string) ($payload['mode'] ?? 'add') === 'set' : isset($payload['quantity']);
    }

    /**
     * The newest write of another device to the same subject that was scanned after the given time.
     */
    private function newerWrite(string $tenantId, ?string $subjectKey, string $deviceUid, CarbonImmutable $scannedAt): ?WmsScanSyncLog
    {
        if ($subjectKey === null) {
            return null;
        }

        return WmsScanSyncLog::query()
            ->where('tenant_id', $tenantId)
            ->where('subject_key', $subjectKey)
            ->where('device_uid', '!=', $deviceUid)
            ->whereIn('status', [SyncStatus::Processed->value, SyncStatus::Resolved->value])
            ->where('scanned_at', '>', $scannedAt)
            ->orderByDesc('scanned_at')
            ->first();
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function lastWriteWins(ConflictPolicy $policy, string $tenantId, string $userId, ScanWorkflow $workflow, string $operation, array $payload, string $deviceUid, CarbonImmutable $scannedAt, ?string $subjectKey): ?AutoResolution
    {
        $newer = $this->newerWrite($tenantId, $subjectKey, $deviceUid, $scannedAt);

        if ($newer !== null) {
            return new AutoResolution($policy, SyncStatus::Discarded, (string) __('wms_scanning.sync.last_write_wins_superseded', [
                'uuid' => $newer->client_event_uuid,
                'at' => $newer->scanned_at->toIso8601String(),
            ]));
        }

        $outcome = $this->applyAgain($workflow, $operation, [...$payload, ...self::OVERRIDES], $userId, $deviceUid);

        return $outcome === null ? null : new AutoResolution($policy, SyncStatus::Resolved, (string) __('wms_scanning.sync.last_write_wins_applied'), $outcome);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function mergeQuantities(ConflictPolicy $policy, string $userId, ScanWorkflow $workflow, string $operation, array $payload, string $deviceUid): ?AutoResolution
    {
        if ($workflow !== ScanWorkflow::InventoryCount) {
            return null;
        }

        $merged = $operation === 'burst'
            ? [...$payload, 'mode' => 'add']
            : [...$payload, 'mode' => 'add', 'scans' => [['scan' => (string) ($payload['scan'] ?? ''), 'quantity' => $payload['quantity'] ?? null]]];

        try {
            $outcome = DB::transaction(fn (): ScanOutcome => $this->workflows->burst($merged, $userId, $deviceUid));
        } catch (ScanRuleViolation|StockRuleViolation|BusinessRuleException|ProcurementRuleViolation|ModelNotFoundException) {
            return null;
        }

        return new AutoResolution($policy, SyncStatus::Resolved, (string) __('wms_scanning.sync.merge_quantities_applied'), $outcome);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function applyAgain(ScanWorkflow $workflow, string $operation, array $payload, string $userId, string $deviceUid): ?ScanOutcome
    {
        try {
            return DB::transaction(fn (): ScanOutcome => $operation === 'burst'
                ? $this->workflows->burst($payload, $userId, $deviceUid)
                : $this->workflows->commit($workflow, $payload, $userId, $deviceUid));
        } catch (ScanRuleViolation|StockRuleViolation|BusinessRuleException|ProcurementRuleViolation|ModelNotFoundException) {
            return null;
        }
    }
}
