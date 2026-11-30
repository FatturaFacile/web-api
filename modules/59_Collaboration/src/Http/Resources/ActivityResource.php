<?php

declare(strict_types=1);

namespace Modules\Collaboration\Http\Resources;

use Enterprise\AuditLedger\Models\AuditLedgerEntry;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * An entry of the audit ledger of a record. Values are not exposed, only which fields changed.
 *
 * @mixin AuditLedgerEntry
 */
final class ActivityResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        // Entries of the forensic ledger hold the changed attributes in `changes` ({old, new}), older ones in `diff_json`.
        $diff = $this->diff_json;
        $changes = (array) $this->changes;
        $changed = is_array($diff) && $diff !== []
            ? array_keys($diff)
            : array_keys(array_merge((array) ($changes['old'] ?? []), (array) ($changes['new'] ?? [])));

        return [
            'id' => $this->id,
            'action' => $this->action,
            'module_code' => $this->module_code,
            'actor' => $this->actor_user_id === null ? null : ['id' => $this->actor_user_id, 'name' => $this->user?->name],
            'changed_fields' => array_map('strval', $changed),
            'occurred_at' => $this->event_timestamp->toIso8601String(),
        ];
    }
}
