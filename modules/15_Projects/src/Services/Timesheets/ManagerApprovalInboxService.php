<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use App\Models\User;
use Modules\Projects\Contracts\LineManagerResolverInterface;
use Modules\Projects\Http\Resources\ProjectExpenseReportResource;
use Modules\Projects\Models\ProjectExpenseReport;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Models\TimesheetPeriod;
use Modules\Projects\Policies\ProjectPolicy;
use Modules\Projects\Queries\GetManagerApprovalInboxQuery;
use Modules\Projects\Support\Money;

/**
 * What waits for a manager (Mod 080). A project manager sees the submitted entries of the projects they manage with the
 * revenue and cost they carry; a line manager sees the submitted weeks and expense reports of their reports. Managers of
 * the company see everything. Nobody sees their own hours unless the role may approve its own work.
 */
final readonly class ManagerApprovalInboxService
{
    public function __construct(private ProjectPolicy $projects, private LineManagerResolverInterface $lineManagers) {}

    /**
     * @return array{pm: array{entries: list<array<string, mixed>>, summary: array{revenue: string, cost: string, margin: string}}, line_manager: array{periods: list<array<string, mixed>>, expense_reports: list<array<string, mixed>>}}
     */
    public function handle(GetManagerApprovalInboxQuery $query, User $user): array
    {
        $all = $query->scope === GetManagerApprovalInboxQuery::ScopeAll;
        $companyManager = $this->projects->isManager($user);
        $ownWork = $this->projects->canApproveOwnWork($user);

        return [
            'pm' => $all || $query->scope === GetManagerApprovalInboxQuery::ScopeProjectManager ? $this->projectManagerQueue($user, $companyManager, $ownWork) : ['entries' => [], 'summary' => ['revenue' => '0.00', 'cost' => '0.00', 'margin' => '0.00']],
            'line_manager' => $all || $query->scope === GetManagerApprovalInboxQuery::ScopeLineManager ? $this->lineManagerQueue($user, $companyManager, $ownWork) : ['periods' => [], 'expense_reports' => []],
        ];
    }

    /**
     * @return array{entries: list<array<string, mixed>>, summary: array{revenue: string, cost: string, margin: string}}
     */
    private function projectManagerQueue(User $user, bool $companyManager, bool $ownWork): array
    {
        $entries = ProjectTimesheet::query()
            ->with(['project', 'wbsNode'])
            ->whereNotNull('timesheet_period_id')
            ->where('status', 'submitted')
            ->where('approval_status', 'Pending')
            ->when(! $companyManager, fn ($builder) => $builder->whereHas('project', fn ($projects) => $projects->where('project_manager_user_id', $user->id)))
            ->when(! $ownWork, fn ($builder) => $builder->where('user_id', '!=', $user->id))
            ->orderBy('work_date')
            ->get();
        $names = $this->names($entries->pluck('user_id')->all());
        $revenue = '0';
        $cost = '0';
        $rows = [];

        foreach ($entries as $entry) {
            $entryRevenue = $entry->is_billable ? (string) $entry->total_charge : '0';
            $revenue = Money::add($revenue, $entryRevenue);
            $cost = Money::add($cost, $entry->total_cost);
            $rows[] = [
                'entry_id' => (string) $entry->id,
                'period_id' => (string) $entry->timesheet_period_id,
                'project_id' => (string) $entry->project_id,
                'project_name' => $entry->project?->name,
                'wbs_name' => $entry->wbsNode?->title,
                'employee_id' => (string) $entry->user_id,
                'employee_name' => $names[(string) $entry->user_id] ?? null,
                'work_date' => $entry->work_date->toDateString(),
                'hours' => (string) $entry->hours_worked,
                'is_billable' => (bool) $entry->is_billable,
                'description' => $entry->work_summary,
                'revenue' => Money::amount($entryRevenue),
                'cost' => (string) $entry->total_cost,
                'margin' => Money::amount(Money::sub($entryRevenue, $entry->total_cost)),
            ];
        }

        return ['entries' => $rows, 'summary' => ['revenue' => Money::amount($revenue), 'cost' => Money::amount($cost), 'margin' => Money::amount(Money::sub($revenue, $cost))]];
    }

    /**
     * @return array{periods: list<array<string, mixed>>, expense_reports: list<array<string, mixed>>}
     */
    private function lineManagerQueue(User $user, bool $companyManager, bool $ownWork): array
    {
        $periods = TimesheetPeriod::query()
            ->where('status', TimesheetPeriod::Submitted)
            ->whereNull('line_manager_approved_at')
            ->when(! $companyManager, fn ($builder) => $builder->where('line_manager_id', $user->id))
            ->when(! $ownWork, fn ($builder) => $builder->where('employee_id', '!=', $user->id))
            ->orderBy('week_iso')
            ->get();
        $reports = ProjectExpenseReport::query()
            ->with('items')
            ->where('status', ProjectExpenseReport::Submitted)
            ->when(! $ownWork, fn ($builder) => $builder->where('employee_id', '!=', $user->id))
            ->orderBy('submitted_at')
            ->get()
            ->filter(fn (ProjectExpenseReport $report): bool => $companyManager || $this->lineManagers->lineManagerUserId((string) $report->employee_id) === (string) $user->id)
            ->values();
        $names = $this->names([...$periods->pluck('employee_id')->all(), ...$reports->pluck('employee_id')->all()]);

        return [
            'periods' => $periods->map(fn (TimesheetPeriod $period): array => [
                'id' => (string) $period->id,
                'employee_id' => (string) $period->employee_id,
                'employee_name' => $names[(string) $period->employee_id] ?? null,
                'week_iso' => $period->week_iso,
                'total_logged_hours' => (string) $period->total_logged_hours,
                'billable_hours' => (string) $period->billable_hours,
                'non_billable_hours' => (string) $period->non_billable_hours,
                'status' => $period->status,
                'attendance_status' => $period->attendance_status,
                'attendance_delta' => $period->attendance_delta_hours === null ? null : (string) $period->attendance_delta_hours,
                'discrepancy_note' => $period->discrepancy_note,
                'pending_pm_entries' => ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->where('approval_status', '!=', 'Approved')->count(),
            ])->all(),
            'expense_reports' => $reports->map(fn (ProjectExpenseReport $report): array => (new ProjectExpenseReportResource($report))->resolve() + ['employee_name' => $names[(string) $report->employee_id] ?? null])->all(),
        ];
    }

    /**
     * @param  list<mixed>  $ids
     * @return array<string, string>
     */
    private function names(array $ids): array
    {
        return User::query()->whereIn('id', array_values(array_unique(array_map('strval', $ids))))->pluck('name', 'id')->map(fn (mixed $name): string => (string) $name)->all();
    }
}
