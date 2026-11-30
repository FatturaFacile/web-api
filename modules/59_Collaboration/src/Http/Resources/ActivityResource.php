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
        // Entries of the forensic ledger keep the changed attributes in `changes.old` / `changes.new`; older ones in `diff_json`.
        $changes = $this->changes;
        $diff = is_array($changes) ? array_merge((array) ($changes['old'] ?? []), (array) ($changes['new'] ?? [])) : $this->diff_json;
        $changed = is_array($diff) ? array_keys($diff) : [];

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
