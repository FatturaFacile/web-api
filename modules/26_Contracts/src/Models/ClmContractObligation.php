<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use App\Models\User;
use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Contracts\Domain\Enums\ObligationStatus;
use Modules\Contracts\Domain\Enums\ObligationType;

/**
 * CLM Contract Obligation with owner, iCal RRULE recurrence, compliance status and evidence attachment.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $contract_id
 * @property string $title
 * @property string|null $description
 * @property ObligationType $obligation_type
 * @property string|null $owner_user_id
 * @property CarbonImmutable $due_date
 * @property string|null $recurrence_rule
 * @property ObligationStatus $status
 * @property Carbon|null $completed_at
 * @property string|null $completed_by_user_id
 * @property string|null $evidence_document_id
 * @property Carbon|null $overdue_notified_at
 * @property string|null $completion_notes
 * @property string|null $parent_obligation_id
 */
final class ClmContractObligation extends BaseEnterpriseModel
{
    protected $table = 'clm_contract_obligations';

    protected function casts(): array
    {
        return [
            'obligation_type' => ObligationType::class,
            'due_date' => 'immutable_date',
            'status' => ObligationStatus::class,
            'completed_at' => 'datetime',
            'overdue_notified_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<ContractAgreement, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(ContractAgreement::class, 'contract_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function owner(): BelongsTo
    {
        return $this->belongsTo(User::class, 'owner_user_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function completedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'completed_by_user_id');
    }
}
