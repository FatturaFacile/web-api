<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Services;

use App\Models\User;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\FiduciaryPortal\Models\FiduciaryAuditLog;

/**
 * Appends to the fiduciary audit log: an append-only SHA-256 hash chain per tenant that is ALWAYS mirrored on the global
 * audit ledger (Mod 005), whether or not the caller passes a model.
 */
final readonly class FiduciaryAuditService
{
    public function __construct(private AuditLedgerInterface $auditLedger, private FiduciaryAuditHasher $hasher) {}

    /**
     * @param  array<string, mixed>  $metadata  scalars and nested arrays only (no floats), so the hash is reproducible
     */
    public function record(
        string $tenantId,
        string $action,
        string $summary,
        ?User $actor = null,
        ?string $targetType = null,
        ?string $targetId = null,
        ?string $targetReference = null,
        array $metadata = [],
        ?Model $auditModel = null,
    ): FiduciaryAuditLog {
        $actorId = $actor?->getKey() !== null ? (string) $actor->getKey() : null;

        $log = DB::transaction(function () use ($tenantId, $action, $summary, $actor, $actorId, $targetType, $targetId, $targetReference, $metadata): FiduciaryAuditLog {
            $last = FiduciaryAuditLog::withoutGlobalScopes()->where('tenant_id', $tenantId)->whereNotNull('sequence')->orderByDesc('sequence')->lockForUpdate()->first();
            $createdAt = Carbon::now()->startOfSecond();

            $fields = [
                'id' => (string) Str::uuid7(),
                'tenant_id' => $tenantId,
                'sequence' => ($last?->sequence ?? 0) + 1,
                'actor_user_id' => $actorId,
                'actor_name' => $actor?->name,
                'actor_role' => $actor?->getRoleInTenant($tenantId),
                'action' => $action,
                'target_type' => $targetType,
                'target_id' => $targetId,
                'target_reference' => $targetReference,
                'summary' => mb_substr($summary, 0, 500),
                'metadata_json' => $metadata,
                'ip_address' => request()->ip(),
                'created_at' => $createdAt,
            ];
            $prevHash = $last?->hash;

            $log = new FiduciaryAuditLog($fields + ['prev_hash' => $prevHash, 'hash' => $this->hasher->hash($fields, $prevHash), 'created_by' => $actorId]);
            $log->created_at = $createdAt;
            $log->save();

            return $log;
        });

        // The probative ledger is written for every entry; without an explicit subject the entry itself is the subject.
        $this->auditLedger->record(
            action: $action,
            model: $auditModel ?? $log,
            payloadBefore: null,
            payloadAfter: $metadata + ['fiduciary_audit_log_id' => $log->id, 'fiduciary_audit_hash' => $log->hash],
            moduleCode: 'MODULE_032_FIDUCIARY_PORTAL',
        );

        return $log;
    }
}
