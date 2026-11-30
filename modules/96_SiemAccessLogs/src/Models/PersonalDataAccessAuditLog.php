<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Modules\SiemAccessLogs\Models\Concerns\AppendOnly;

/**
 * Journal entry of a Read / Update / Delete / Export of sensitive personal data (CH nLPD / OFDo art. 4), hash chained per tenant.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $chain_key
 * @property int $chain_sequence
 * @property string|null $actor_user_id
 * @property string $subject_entity_type
 * @property string|null $subject_entity_id
 * @property DataAccessAction $action
 * @property string|null $trace_id
 * @property string|null $ip_address
 * @property CarbonInterface $occurred_at
 * @property string $previous_hash
 * @property string $immutable_hash
 */
final class PersonalDataAccessAuditLog extends Model
{
    use AppendOnly;
    use HasUuids;

    public $timestamps = false;

    protected $table = 'personal_data_access_audit_logs';

    protected $guarded = [];

    protected $dateFormat = 'Y-m-d H:i:s.u';

    protected function casts(): array
    {
        return [
            'action' => DataAccessAction::class,
            'occurred_at' => 'datetime',
        ];
    }

    /**
     * @param  Builder<PersonalDataAccessAuditLog>  $query
     * @return Builder<PersonalDataAccessAuditLog>
     */
    public function scopeForTenant(Builder $query, ?string $tenantId): Builder
    {
        return $tenantId === null ? $query->whereNull('tenant_id') : $query->where('tenant_id', $tenantId);
    }

    /**
     * @return array<string, mixed>
     */
    public function chainPayload(): array
    {
        return [
            'id' => (string) $this->id,
            'tenant_id' => $this->tenant_id,
            'chain_sequence' => (int) $this->chain_sequence,
            'actor_user_id' => $this->actor_user_id,
            'subject_entity_type' => $this->subject_entity_type,
            'subject_entity_id' => $this->subject_entity_id,
            'action' => $this->action->value,
            'trace_id' => $this->trace_id,
            'ip_address' => $this->ip_address,
            'occurred_at' => $this->occurred_at->clone()->utc()->format('Y-m-d\TH:i:s.u\Z'),
        ];
    }
}
