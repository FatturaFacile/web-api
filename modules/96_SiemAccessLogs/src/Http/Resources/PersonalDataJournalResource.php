<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SiemAccessLogs\Domain\Services\HashChain;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;

/**
 * @mixin PersonalDataAccessAuditLog
 */
final class PersonalDataJournalResource extends JsonResource
{
    /**
     * @param  array{id: string, name: string|null, email: string|null}|null  $actor
     */
    public function __construct(PersonalDataAccessAuditLog $resource, private readonly ?array $actor = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'chain_sequence' => $this->chain_sequence,
            'actor_user_id' => $this->actor_user_id,
            'actor' => $this->actor,
            'subject_entity_type' => $this->subject_entity_type,
            'subject_entity_id' => $this->subject_entity_id,
            'action' => $this->action->value,
            'trace_id' => $this->trace_id,
            'ip_address' => $this->ip_address,
            'occurred_at' => $this->occurred_at->clone()->utc()->toIso8601String(),
            'immutable_hash' => $this->immutable_hash,
            'hash_verified' => hash_equals((new HashChain)->hash($this->previous_hash, $this->chainPayload()), (string) $this->immutable_hash),
        ];
    }
}
