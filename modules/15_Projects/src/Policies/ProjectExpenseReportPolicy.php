<?php

declare(strict_types=1);

namespace Modules\Projects\Policies;

use App\Models\User;
use Modules\Projects\Contracts\LineManagerResolverInterface;
use Modules\Projects\Models\ProjectExpenseReport;

/**
 * Project expense reports (Mod 080): the employee writes, submits and deletes their own report while it can change; the
 * line manager of the employee or a manager of the company approves or rejects it, and managers record the payment.
 */
final class ProjectExpenseReportPolicy
{
    public function __construct(private readonly ProjectPolicy $projects, private readonly LineManagerResolverInterface $lineManagers) {}

    public function view(User $user, ProjectExpenseReport $report): bool
    {
        return $this->isOwner($user, $report) || $this->canDecide($user, $report, true);
    }

    public function update(User $user, ProjectExpenseReport $report): bool
    {
        return $this->isOwner($user, $report) && $report->isEditable();
    }

    public function delete(User $user, ProjectExpenseReport $report): bool
    {
        return $this->isOwner($user, $report) && $report->status === ProjectExpenseReport::Draft;
    }

    public function approve(User $user, ProjectExpenseReport $report): bool
    {
        return $this->canDecide($user, $report, false);
    }

    public function reject(User $user, ProjectExpenseReport $report): bool
    {
        return $this->approve($user, $report);
    }

    public function markPaid(User $user, ProjectExpenseReport $report): bool
    {
        return $this->projects->isManager($user);
    }

    private function canDecide(User $user, ProjectExpenseReport $report, bool $reading): bool
    {
        if ($this->isOwner($user, $report) && ! $reading && ! $this->projects->canApproveOwnWork($user)) {
            return false;
        }

        return $this->projects->isManager($user) || $this->lineManagers->lineManagerUserId((string) $report->employee_id) === (string) $user->id;
    }

    private function isOwner(User $user, ProjectExpenseReport $report): bool
    {
        return (string) $report->employee_id === (string) $user->id;
    }
}
