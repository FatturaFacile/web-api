<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Services;

use Modules\FiduciaryPortal\Models\FiduciaryAuditLog;

/**
 * Recomputes the hash chain of a tenant's fiduciary audit log. Entries written before the chain existed (no sequence) are
 * counted as legacy and skipped.
 */
final readonly class FiduciaryAuditChainVerifier
{
    public function __construct(private FiduciaryAuditHasher $hasher) {}

    /**
     * @return array{ok: bool, checked: int, legacy_unchained: int, broken_at: int|null, reason: string|null}
     */
    public function verify(string $tenantId): array
    {
        $legacy = FiduciaryAuditLog::withoutGlobalScopes()->withTrashed()->where('tenant_id', $tenantId)->whereNull('sequence')->count();
        $previousHash = null;
        $expectedSequence = 1;
        $checked = 0;

        foreach (FiduciaryAuditLog::withoutGlobalScopes()->withTrashed()->where('tenant_id', $tenantId)->whereNotNull('sequence')->orderBy('sequence')->cursor() as $log) {
            $reason = match (true) {
                $log->sequence !== $expectedSequence => 'sequence_gap',
                $log->prev_hash !== $previousHash => 'previous_hash_mismatch',
                $log->hash === null || ! hash_equals($this->hasher->hashOf($log), $log->hash) => 'hash_mismatch',
                default => null,
            };

            if ($reason !== null) {
                return ['ok' => false, 'checked' => $checked, 'legacy_unchained' => $legacy, 'broken_at' => $log->sequence, 'reason' => $reason];
            }

            $previousHash = $log->hash;
            $expectedSequence++;
            $checked++;
        }

        return ['ok' => true, 'checked' => $checked, 'legacy_unchained' => $legacy, 'broken_at' => null, 'reason' => null];
    }
}
