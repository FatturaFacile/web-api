<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Idempotency log for 90/60/30-day cancellation deadline escalations dispatched via Mod 008.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $contract_id
 * @property int $threshold_days
 * @property CarbonImmutable $target_cancellation_date
 * @property Carbon $notified_at
 * @property list<string>|null $notified_user_ids
 * @property string $channel
 */
final class ContractDeadlineEscalation extends BaseEnterpriseModel
{
    protected $table = 'clm_contract_escalations';

    protected function casts(): array
    {
        return [
            'threshold_days' => 'integer',
            'target_cancellation_date' => 'immutable_date',
            'notified_at' => 'datetime',
            'notified_user_ids' => 'array',
        ];
    }

    /**
     * @return BelongsTo<ContractAgreement, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(ContractAgreement::class, 'contract_id');
    }
}
