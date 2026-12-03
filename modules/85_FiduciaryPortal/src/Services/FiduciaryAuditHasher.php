<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Services;

use Illuminate\Support\Carbon;
use Modules\FiduciaryPortal\Models\FiduciaryAuditLog;

/**
 * Canonical SHA-256 of a fiduciary audit entry. The hash covers every business field of the entry and the hash of the
 * previous entry of the tenant, so changing, removing or reordering an entry breaks the chain from that point on.
 */
final readonly class FiduciaryAuditHasher
{
    /**
     * @param  array<string, mixed>  $fields
     */
    public function hash(array $fields, ?string $prevHash): string
    {
        $canonical = [
            (string) $fields['id'], (string) $fields['tenant_id'], (int) $fields['sequence'],
            $fields['actor_user_id'] ?? null, $fields['actor_name'] ?? null, $fields['actor_role'] ?? null, (string) $fields['action'],
            $fields['target_type'] ?? null, $fields['target_id'] ?? null, $fields['target_reference'] ?? null, (string) $fields['summary'],
            $this->normalise($fields['metadata_json'] ?? []), $fields['ip_address'] ?? null,
            $fields['created_at'] instanceof Carbon ? $fields['created_at']->format('Y-m-d H:i:s') : (string) $fields['created_at'],
            $prevHash,
        ];

        return hash('sha256', (string) json_encode($canonical, JSON_UNESCAPED_SLASHES | JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR));
    }

    public function hashOf(FiduciaryAuditLog $log): string
    {
        return $this->hash([
            'id' => $log->id, 'tenant_id' => $log->tenant_id, 'sequence' => $log->sequence, 'actor_user_id' => $log->actor_user_id,
            'actor_name' => $log->actor_name, 'actor_role' => $log->actor_role, 'action' => $log->action, 'target_type' => $log->target_type,
            'target_id' => $log->target_id, 'target_reference' => $log->target_reference, 'summary' => $log->summary,
            'metadata_json' => $log->metadata_json ?? [], 'ip_address' => $log->ip_address, 'created_at' => $log->created_at,
        ], $log->prev_hash);
    }

    /**
     * Key order must not matter (PostgreSQL may reorder JSON keys), so associative arrays are sorted recursively.
     */
    private function normalise(mixed $value): mixed
    {
        if (! is_array($value)) {
            return $value;
        }

        $value = array_map($this->normalise(...), $value);

        if (! array_is_list($value)) {
            ksort($value);
        }

        return $value;
    }
}
