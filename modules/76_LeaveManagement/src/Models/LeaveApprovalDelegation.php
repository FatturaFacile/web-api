<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Models;

use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A delegation: the delegate may decide the approval steps of the delegator between the two days (both inclusive).
 *
 * @property string $delegator_user_id
 * @property string $delegate_user_id
 * @property Carbon $valid_from
 * @property Carbon $valid_to
 * @property string|null $reason
 * @property Carbon|null $revoked_at
 */
final class LeaveApprovalDelegation extends BaseEnterpriseModel
{
    protected $table = 'lm_leave_approval_delegations';

    protected function casts(): array
    {
        return ['valid_from' => 'date', 'valid_to' => 'date', 'revoked_at' => 'datetime'];
    }

    public function isActiveAt(CarbonImmutable $day): bool
    {
        $date = $day->toDateString();

        return $this->revoked_at === null && $this->valid_from->toDateString() <= $date && $this->valid_to->toDateString() >= $date;
    }
}
