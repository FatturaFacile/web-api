<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Services;

use Modules\DigitalPreservation\Infrastructure\Models\PreservationAuditLog;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatchItem;

/**
 * Detects changes to sealed evidence that bypassed the model guards (raw SQL, another client, a restored backup): the
 * stored evidence hash of every sealed batch, the item count and Merkle root recomputed from the database rows, and the
 * hash chain of each tenant's audit log. Database triggers are deliberately not used (the schema must stay identical on
 * SQLite and PostgreSQL), so this check is the detective control behind the preventive model and builder guards.
 */
final readonly class PreservationImmutabilityVerifier
{
    public function __construct(
        private PreservationEvidenceHasher $evidence,
        private MerkleTreeHasher $merkle,
        private PreservationAuditLogger $audit,
    ) {}

    /**
     * @return array{ok: bool, batches_checked: int, tenants_checked: int, failures: list<array{type: string, reference: string}>}
     */
    public function verify(?string $tenantId = null): array
    {
        $failures = [];
        $batches = 0;

        $query = PreservationBatch::withoutGlobalScopes()->where('status', '!=', 'draft')->when($tenantId, fn ($q, string $id) => $q->where('tenant_id', $id));

        foreach ($query->orderBy('sealed_at')->cursor() as $batch) {
            $batches++;

            if (! $this->evidence->matches($batch)) {
                $failures[] = ['type' => 'evidence_hash_mismatch', 'reference' => $batch->batch_number];
            }

            $items = PreservationBatchItem::withoutGlobalScopes()->where('preservation_batch_id', $batch->id)->orderBy('sequence')->pluck('sha256_hash')->all();

            if (count($items) !== $batch->item_count) {
                $failures[] = ['type' => 'item_count_mismatch', 'reference' => $batch->batch_number];
            }

            if ($batch->merkle_root_sha256 !== null && ! $this->merkle->verify($items, $batch->merkle_root_sha256)) {
                $failures[] = ['type' => 'merkle_root_mismatch', 'reference' => $batch->batch_number];
            }
        }

        $tenantIds = PreservationAuditLog::withoutGlobalScopes()->when($tenantId, fn ($q, string $id) => $q->where('tenant_id', $id))->distinct()->pluck('tenant_id');

        foreach ($tenantIds as $id) {
            $chain = $this->audit->verifyChain((string) $id);

            if (! $chain['ok']) {
                $failures[] = ['type' => 'audit_chain_broken', 'reference' => 'tenant '.$id.' sequence '.$chain['broken_at']];
            }
        }

        return ['ok' => $failures === [], 'batches_checked' => $batches, 'tenants_checked' => count($tenantIds), 'failures' => $failures];
    }
}
