<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\LeaveManagement\Domain\Enums\ApproverKind;

/**
 * One step of an approval chain.
 *
 * @property string $chain_id
 * @property int $step_order
 * @property string|null $label
 * @property ApproverKind $approver_kind
 * @property string|null $approver_role
 * @property string|null $approver_user_id
 */
final class LeaveApprovalChainStep extends BaseEnterpriseModel
{
    protected $table = 'lm_leave_approval_chain_steps';

    protected function casts(): array
    {
        return ['step_order' => 'integer', 'approver_kind' => ApproverKind::class];
    }
}
