<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Models;

use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\LeaveManagement\Domain\Enums\ApprovalDecision;
use Modules\LeaveManagement\Domain\Enums\ApproverKind;

/**
 * The approval step of a leave request, copied from the chain at submission so that a later change of the chain does
 * not alter the requests in flight.
 *
 * @property string $leave_request_id
 * @property int $step_order
 * @property string|null $label
 * @property ApproverKind $approver_kind
 * @property string|null $approver_role
 * @property string|null $approver_user_id
 * @property ApprovalDecision $decision
 * @property string|null $decided_by_user_id
 * @property string|null $on_behalf_of_user_id
 * @property string|null $comment
 * @property CarbonImmutable|null $decided_at
 */
final class LeaveRequestApprovalStep extends BaseEnterpriseModel
{
    protected $table = 'lm_leave_request_approval_steps';

    protected function casts(): array
    {
        return [
            'step_order' => 'integer',
            'approver_kind' => ApproverKind::class,
            'decision' => ApprovalDecision::class,
            'decided_at' => 'immutable_datetime',
        ];
    }
}
