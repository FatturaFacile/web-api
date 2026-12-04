<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * Outcome of an AI execution in the transparency register.
 */
enum AuditStatus: string
{
    use HasValues;

    case COMPLETED = 'completed';
    case BLOCKED_BUDGET = 'blocked_budget';
    case BLOCKED_OPT_OUT = 'blocked_opt_out';
    case BLOCKED_SOVEREIGNTY_POLICY = 'blocked_sovereignty_policy';
    case PENDING_HITL_APPROVAL = 'pending_hitl_approval';
    case HITL_APPROVED = 'hitl_approved';
    case HITL_REJECTED = 'hitl_rejected';
    case ERROR = 'error';

    /** The execution produced no usable answer: it was stopped by a rule, rejected by a reviewer or failed. */
    public function isBlockedOrFailed(): bool
    {
        return in_array($this, [self::BLOCKED_BUDGET, self::BLOCKED_OPT_OUT, self::BLOCKED_SOVEREIGNTY_POLICY, self::HITL_REJECTED, self::ERROR], true);
    }
}
