<?php

declare(strict_types=1);

namespace Modules\Projects\Policies;

use App\Models\User;
use Modules\Projects\Models\TimesheetPeriod;

/**
 * Weekly timesheets (Mod 080): the employee edits and submits their own week; the line manager named on the week, or a
 * manager of the company, approves or rejects it; nobody approves their own week unless their role may.
 */
final class TimesheetPeriodPolicy
{
    public function __construct(private readonly ProjectPolicy $projects) {}

    public function view(User $user, TimesheetPeriod $period): bool
    {
        return $this->isOwner($user, $period) || $this->canDecide($user, $period, true);
    }

    public function update(User $user, TimesheetPeriod $period): bool
    {
        return $this->isOwner($user, $period);
    }

    public function approve(User $user, TimesheetPeriod $period): bool
    {
        return $this->canDecide($user, $period, false);
    }

    public function reject(User $user, TimesheetPeriod $period): bool
    {
        return $this->approve($user, $period);
    }

    public function lock(User $user, TimesheetPeriod $period): bool
    {
        return $this->projects->isManager($user);
    }

    private function canDecide(User $user, TimesheetPeriod $period, bool $reading): bool
    {
        if ($this->isOwner($user, $period) && ! $reading && ! $this->projects->canApproveOwnWork($user)) {
            return false;
        }

        return $this->projects->isManager($user) || (string) $period->line_manager_id === (string) $user->id;
    }

    private function isOwner(User $user, TimesheetPeriod $period): bool
    {
        return (string) $period->employee_id === (string) $user->id;
    }
}
