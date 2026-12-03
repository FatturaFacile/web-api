<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use App\Services\Tenancy\TenantContext;
use Enterprise\EventBus\Services\EventDispatcher;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use InvalidArgumentException;
use Modules\Projects\Commands\ApproveProjectTimesheetCommand;
use Modules\Projects\Commands\CopyPreviousWeekTimesheetCommand;
use Modules\Projects\Commands\LogTimesheetBatchCommand;
use Modules\Projects\Commands\RejectProjectTimesheetCommand;
use Modules\Projects\Commands\SubmitWeeklyTimesheetCommand;
use Modules\Projects\Contracts\LineManagerResolverInterface;
use Modules\Projects\Contracts\ProjectTimesheetServiceInterface;
use Modules\Projects\Events\ProjectBillableHoursReadyEvent;
use Modules\Projects\Events\TimesheetPeriodApprovedEvent;
use Modules\Projects\Events\TimesheetPeriodSubmittedEvent;
use Modules\Projects\Models\Project;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Models\ProjectWbsNode;
use Modules\Projects\Models\TimesheetPeriod;
use Modules\Projects\Services\ProjectApprovalRouter;
use Modules\Projects\Support\IsoWeek;
use Modules\Projects\Support\Money;
use Modules\Projects\Support\ProjectAuditTrail;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;

/**
 * Write side of the weekly project timesheets (Mod 080): the grid of the week, copy of the previous week, submission, the
 * two approval levels and the hand-over of final hours to billing and job costing.
 *
 * The daily rows are the existing project_timesheets rows, grouped in a TimesheetPeriod per employee and ISO week.
 * A row of the grid without hours is kept as a zero-hour placeholder on the Monday so that its structure survives a
 * reload; placeholders are dropped when the week is submitted.
 *
 * Approval has two levels: the project manager approves the entries of the projects they manage, the line manager the
 * week of the employee. When both are done the hours are final: the labour cost is booked on the projects (job costing,
 * Mod 082) and the billable entries become ReadyToBill (Mod 081).
 */
final readonly class WeeklyTimesheetService
{
    public const string DefaultActivity = 'GENERAL';

    private const string MaxHoursPerDay = '24';

    public function __construct(
        private TimesheetRateResolver $rates,
        private AttendanceReconciliationService $reconciliation,
        private LineManagerResolverInterface $lineManagers,
        private ProjectTimesheetServiceInterface $timesheets,
        private EventDispatcher $dispatcher,
        private ProjectAuditTrail $audit,
        private ProjectApprovalRouter $approvals,
        private TimesheetDiscrepancyNotifier $notifier,
        private TenantContext $tenantContext,
    ) {}

    /**
     * Saves the whole grid of the week.
     *
     * @throws ValidationException when a project, WBS node, activity, date or the hours do not fit
     * @throws ConflictHttpException when the week can no longer be changed
     */
    public function logBatch(LogTimesheetBatchCommand $command): TimesheetPeriod
    {
        $week = $this->week($command->weekIso);

        return DB::transaction(function () use ($command, $week): TimesheetPeriod {
            $period = $this->period($command->employeeId, $week);
            $this->assertEditable($period);
            $this->attachStrayEntries($period, $week);

            $rows = $this->normaliseRows($command->rows, $week);
            $existing = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->lockForUpdate()->get();
            $kept = [];

            foreach ($rows as $row) {
                $project = $this->project($row['project_id']);
                $this->assertRowTargets($project, $row);
                $positive = false;

                foreach ($row['cells'] as $date => $cell) {
                    if (! Money::isPositive($cell['hours'])) {
                        continue;
                    }

                    $positive = true;
                    $kept[] = $this->upsertEntry($period, $project, $row, $date, $cell['hours'], $cell['description'], $existing)->id;
                }

                if (! $positive) {
                    $kept[] = $this->upsertEntry($period, $project, $row, $week->start()->toDateString(), '0.00', null, $existing)->id;
                }
            }

            foreach ($existing as $entry) {
                if (! in_array($entry->id, $kept, true)) {
                    $entry->delete();
                }
            }

            $this->assertDayCaps($command->employeeId, $week);

            return $this->recalculate($period);
        });
    }

    /**
     * Adds time to the week without touching the rest of the grid: the timer lands here when it stops. The hours are
     * added to the entry of the same row and day when there is one.
     *
     * @throws ConflictHttpException when the week can no longer be changed
     */
    public function addTime(string $employeeId, string $date, string $projectId, ?string $wbsNodeId, ?string $ticketId, string $activity, bool $isBillable, string $hours, ?string $description): ProjectTimesheet
    {
        $week = IsoWeek::fromDate($date);

        return DB::transaction(function () use ($employeeId, $week, $date, $projectId, $wbsNodeId, $ticketId, $activity, $isBillable, $hours, $description): ProjectTimesheet {
            $period = $this->period($employeeId, $week);
            $this->assertEditable($period);
            $this->attachStrayEntries($period, $week);

            $project = $this->project($projectId);
            $row = ['project_id' => $projectId, 'wbs_node_id' => $wbsNodeId, 'ticket_id' => $ticketId, 'activity_type_code' => $activity, 'is_billable' => $isBillable, 'cells' => []];
            $this->assertRowTargets($project, $row);
            $existing = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->lockForUpdate()->get();

            $current = $existing->first(fn (ProjectTimesheet $entry): bool => $this->entryKey($entry) === $this->rowKey($row) && $entry->work_date->toDateString() === $date);
            $total = Money::add($current instanceof ProjectTimesheet ? $current->hours_worked : '0', $hours);
            $text = $description ?? ($current instanceof ProjectTimesheet ? $current->work_summary : null);

            $entry = $this->upsertEntry($period, $project, $row, $date, Money::amount($total), $text, $existing);
            $this->assertDayCaps($employeeId, $week);
            $this->recalculate($period);

            return $entry;
        });
    }

    /**
     * Clones the structure (and optionally the hours) of the previous week into the target week. Rows and days the
     * target week already has are left alone.
     */
    public function copyPreviousWeek(CopyPreviousWeekTimesheetCommand $command): TimesheetPeriod
    {
        $week = $this->week($command->weekIso);
        $previous = $week->previous();

        return DB::transaction(function () use ($command, $week, $previous): TimesheetPeriod {
            $period = $this->period($command->employeeId, $week);
            $this->assertEditable($period);
            $this->attachStrayEntries($period, $week);

            $source = ProjectTimesheet::query()
                ->where('user_id', $command->employeeId)
                ->whereDate('work_date', '>=', $previous->start()->toDateString())
                ->whereDate('work_date', '<=', $previous->end()->toDateString())
                ->orderBy('work_date')
                ->get();
            $existing = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->lockForUpdate()->get();
            $targetKeys = $existing->map(fn (ProjectTimesheet $entry): string => $this->entryKey($entry))->unique()->all();

            foreach ($source->groupBy(fn (ProjectTimesheet $entry): string => $this->entryKey($entry)) as $key => $entries) {
                if (in_array($key, $targetKeys, true)) {
                    continue;
                }

                /** @var ProjectTimesheet $first */
                $first = $entries->first();
                $project = Project::query()->find($first->project_id);

                if (! $project instanceof Project || ! $project->isOpen()) {
                    continue;
                }

                $row = $this->rowOf($first);
                $copied = false;

                if ($command->includeHours) {
                    foreach ($entries as $entry) {
                        if (! Money::isPositive($entry->hours_worked)) {
                            continue;
                        }

                        $date = $entry->work_date->addWeek()->toDateString();
                        $this->upsertEntry($period, $project, $row, $date, (string) $entry->hours_worked, $entry->work_summary, $existing);
                        $copied = true;
                    }
                }

                if (! $copied) {
                    $this->upsertEntry($period, $project, $row, $week->start()->toDateString(), '0.00', null, $existing);
                }
            }

            $this->assertDayCaps($command->employeeId, $week);

            return $this->recalculate($period);
        });
    }

    /**
     * Sends the week for approval after comparing it with the clocked attendance.
     *
     * @throws ValidationException when there is nothing to submit or a discrepancy was not acknowledged
     * @throws ConflictHttpException when the week is not editable or a project no longer accepts time
     */
    public function submit(SubmitWeeklyTimesheetCommand $command): TimesheetPeriod
    {
        $week = $this->week($command->weekIso);
        $notify = false;

        $period = DB::transaction(function () use ($command, $week, &$notify): TimesheetPeriod {
            $period = $this->period($command->employeeId, $week);
            $this->assertEditable($period);
            $this->attachStrayEntries($period, $week);

            ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->where('hours_worked', '<=', 0)->get()->each->delete();
            $entries = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->lockForUpdate()->get();

            if ($entries->isEmpty()) {
                throw ValidationException::withMessages(['week_iso' => __('projects_errors.weekly.nothing_to_submit')]);
            }

            foreach ($entries->pluck('project_id')->unique() as $projectId) {
                $project = Project::query()->whereKey($projectId)->firstOrFail();

                if (! $project->isOpen()) {
                    throw new ConflictHttpException(__('projects_errors.timesheet.project_closed', ['number' => $project->project_number, 'status' => $project->status]));
                }
            }

            $comparison = $this->reconciliation->forWeek($command->employeeId, $week);

            if ($comparison['has_discrepancy'] && ! $command->acknowledgeDiscrepancy) {
                throw ValidationException::withMessages(['acknowledge_discrepancy' => __('projects_errors.weekly.discrepancy_not_acknowledged', ['delta' => $comparison['total']['delta']])]);
            }

            ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->update([
                'status' => 'submitted',
                'submitted_at' => now(),
                'approval_status' => 'Pending',
                'rejection_reason' => null,
                'rejected_by' => null,
                'rejected_at' => null,
                'pm_rejection_reason' => null,
                'pm_approved_by' => null,
                'pm_approved_at' => null,
            ]);

            $period->forceFill([
                'status' => TimesheetPeriod::Submitted,
                'submitted_at' => now(),
                'line_manager_id' => $this->lineManagers->lineManagerUserId($command->employeeId),
                'line_manager_approved_by' => null,
                'line_manager_approved_at' => null,
                'rejected_by' => null,
                'rejected_at' => null,
                'rejection_reason' => null,
                'attendance_hours' => $comparison['total']['attendance_hours'],
                'attendance_delta_hours' => $comparison['total']['delta'],
                'attendance_status' => $comparison['total']['status'],
                'discrepancy_note' => $command->discrepancyNote,
            ])->save();
            $this->recalculate($period);

            $notify = $comparison['has_discrepancy'];
            $companyId = (string) ($period->company_id ?? $period->tenant_id);

            $this->dispatcher->publishAndDispatch(new TimesheetPeriodSubmittedEvent(
                periodId: (string) $period->id,
                employeeId: $command->employeeId,
                weekIso: $period->week_iso,
                totalLoggedHours: (string) $period->total_logged_hours,
                billableHours: (string) $period->billable_hours,
                lineManagerId: $period->line_manager_id,
                attendanceStatus: (string) $period->attendance_status,
                tenantId: (string) $period->tenant_id,
                companyId: $companyId,
            ));

            $this->approvals->routeIfConfigured(
                (string) config('project_timesheets.workflows.timesheet_period'),
                $period,
                ['period_id' => $period->id, 'employee_id' => $command->employeeId, 'week_iso' => $period->week_iso, 'total_hours' => $period->total_logged_hours, 'billable_hours' => $period->billable_hours],
                (string) $period->tenant_id,
                $companyId,
                $command->actorId
            );

            return $period;
        });

        if ($notify) {
            $this->notifier->notify($period);
        }

        return $period;
    }

    /**
     * Project manager level: approves submitted entries (the caller has been authorised for each one). The hours
     * become final when the line manager has approved the week too. Entries that are not waiting are skipped.
     *
     * @return int number of entries approved
     */
    public function approve(ApproveProjectTimesheetCommand $command): int
    {
        return match ($command->level) {
            ApproveProjectTimesheetCommand::ProjectManager => $this->approveEntries($command->ids, $command->approverId),
            ApproveProjectTimesheetCommand::LineManager => $this->approvePeriods($command->ids, $command->approverId),
            default => throw new InvalidArgumentException("Unknown approval level [{$command->level}]."),
        };
    }

    /**
     * Rejects the entry (project manager) or the week (line manager); the whole week returns to the employee.
     */
    public function reject(RejectProjectTimesheetCommand $command): TimesheetPeriod
    {
        return DB::transaction(function () use ($command): TimesheetPeriod {
            if ($command->level === ApproveProjectTimesheetCommand::ProjectManager) {
                $entry = ProjectTimesheet::query()->whereKey($command->id)->whereNotNull('timesheet_period_id')->lockForUpdate()->firstOrFail();

                if ($entry->status !== 'submitted') {
                    throw new ConflictHttpException(__('projects_errors.timesheet.reject_only_submitted', ['status' => $entry->status]));
                }

                $period = TimesheetPeriod::query()->whereKey($entry->timesheet_period_id)->lockForUpdate()->firstOrFail();
                $entry->forceFill(['pm_rejection_reason' => $command->reason])->save();

                return $this->returnToEmployee($period, $command->actorId, $command->reason, $entry->id);
            }

            $period = TimesheetPeriod::query()->whereKey($command->id)->lockForUpdate()->firstOrFail();

            return $this->returnToEmployee($period, $command->actorId, $command->reason, null);
        });
    }

    /**
     * Locks an approved week (for instance when payroll or the period closing consumed it): it cannot change anymore.
     */
    public function lock(TimesheetPeriod $period): TimesheetPeriod
    {
        return DB::transaction(function () use ($period): TimesheetPeriod {
            $locked = TimesheetPeriod::query()->whereKey($period->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== TimesheetPeriod::Approved) {
                throw new ConflictHttpException(__('projects_errors.weekly.lock_only_approved', ['status' => $locked->status]));
            }

            $locked->forceFill(['status' => TimesheetPeriod::Locked])->save();

            return $locked;
        });
    }

    /**
     * Recomputes the weekly totals from the entries.
     */
    public function recalculate(TimesheetPeriod $period): TimesheetPeriod
    {
        $entries = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->get(['hours_worked', 'is_billable']);
        $total = Money::add(...$entries->pluck('hours_worked')->map(fn (mixed $hours): string => (string) $hours)->all());
        $billable = Money::add(...$entries->where('is_billable', true)->pluck('hours_worked')->map(fn (mixed $hours): string => (string) $hours)->all());

        $period->forceFill([
            'total_logged_hours' => Money::amount($total),
            'billable_hours' => Money::amount($billable),
            'non_billable_hours' => Money::amount(Money::sub($total, $billable)),
        ])->save();

        return $period;
    }

    /**
     * The period of the employee and week, created as a draft when it does not exist yet.
     */
    public function period(string $employeeId, IsoWeek $week): TimesheetPeriod
    {
        $period = TimesheetPeriod::query()->where('employee_id', $employeeId)->where('week_iso', $week->toString())->lockForUpdate()->first();

        if ($period instanceof TimesheetPeriod) {
            return $period;
        }

        $tenantId = (string) $this->tenantContext->getTenantId();

        return TimesheetPeriod::create([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'employee_id' => $employeeId,
            'week_iso' => $week->toString(),
            'start_date' => $week->start()->toDateString(),
            'end_date' => $week->end()->toDateString(),
            'status' => TimesheetPeriod::Draft,
        ]);
    }

    /**
     * @param  list<string>  $entryIds
     */
    private function approveEntries(array $entryIds, string $approverId): int
    {
        return DB::transaction(function () use ($entryIds, $approverId): int {
            $entries = ProjectTimesheet::query()->whereIn('id', $entryIds)->whereNotNull('timesheet_period_id')->where('status', 'submitted')->lockForUpdate()->get();
            $periods = [];

            foreach ($entries as $entry) {
                $entry->forceFill(['approval_status' => 'Approved', 'pm_approved_by' => $approverId, 'pm_approved_at' => now(), 'pm_rejection_reason' => null])->save();
                $project = Project::query()->whereKey($entry->project_id)->firstOrFail();
                $this->audit->record($project, $approverId, 'timesheet_pm_approved', "Project manager approved {$entry->hours_worked}h of user {$entry->user_id} on {$entry->work_date->toDateString()}", ['approval_status' => 'Pending'], ['approval_status' => 'Approved'], $entry);
                $periods[(string) $entry->timesheet_period_id] = true;
            }

            foreach (array_keys($periods) as $periodId) {
                $this->finalizeIfComplete(TimesheetPeriod::query()->whereKey($periodId)->lockForUpdate()->firstOrFail(), $approverId);
            }

            return $entries->count();
        });
    }

    /**
     * @param  list<string>  $periodIds
     */
    private function approvePeriods(array $periodIds, string $approverId): int
    {
        return DB::transaction(function () use ($periodIds, $approverId): int {
            $periods = TimesheetPeriod::query()->whereIn('id', $periodIds)->where('status', TimesheetPeriod::Submitted)->lockForUpdate()->get();

            foreach ($periods as $period) {
                $period->forceFill(['line_manager_approved_by' => $approverId, 'line_manager_approved_at' => now()])->save();
                $this->finalizeIfComplete($period, $approverId);
            }

            return $periods->count();
        });
    }

    /**
     * Makes the hours final once both levels approved: labour cost to the projects, billable entries ReadyToBill.
     */
    private function finalizeIfComplete(TimesheetPeriod $period, string $actorId): void
    {
        if ($period->status !== TimesheetPeriod::Submitted || $period->line_manager_approved_at === null) {
            return;
        }

        $entries = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->get();

        if ($entries->isEmpty() || $entries->contains(fn (ProjectTimesheet $entry): bool => $entry->approval_status !== 'Approved')) {
            return;
        }

        $ready = [];

        foreach ($entries as $entry) {
            $approved = $this->timesheets->approveTimesheet($entry, $actorId);

            if ($approved->is_billable) {
                $approved->forceFill(['billing_status' => 'ReadyToBill'])->save();
                $ready[(string) $approved->project_id]['hours'] = Money::add($ready[(string) $approved->project_id]['hours'] ?? '0', $approved->hours_worked);
                $ready[(string) $approved->project_id]['amount'] = Money::add($ready[(string) $approved->project_id]['amount'] ?? '0', $approved->total_charge);
            }
        }

        $period->forceFill(['status' => TimesheetPeriod::Approved])->save();
        $companyId = (string) ($period->company_id ?? $period->tenant_id);

        foreach ($ready as $projectId => $totals) {
            $this->dispatcher->publishAndDispatch(new ProjectBillableHoursReadyEvent($projectId, 'timesheet', (string) $period->id, Money::amount($totals['hours']), Money::amount($totals['amount']), (string) $period->tenant_id, $companyId));
        }

        $this->dispatcher->publishAndDispatch(new TimesheetPeriodApprovedEvent(
            periodId: (string) $period->id,
            employeeId: (string) $period->employee_id,
            weekIso: $period->week_iso,
            totalLoggedHours: (string) $period->total_logged_hours,
            billableHours: (string) $period->billable_hours,
            approverId: $actorId,
            tenantId: (string) $period->tenant_id,
            companyId: $companyId,
        ));
    }

    private function returnToEmployee(TimesheetPeriod $period, string $actorId, string $reason, ?string $flaggedEntryId): TimesheetPeriod
    {
        if ($period->status !== TimesheetPeriod::Submitted) {
            throw new ConflictHttpException(__('projects_errors.weekly.reject_only_submitted', ['status' => $period->status]));
        }

        $entries = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->get();

        foreach ($entries as $entry) {
            $entry->forceFill([
                'status' => 'rejected',
                'approval_status' => $entry->id === $flaggedEntryId ? 'Rejected' : 'Pending',
                'rejected_by' => $actorId,
                'rejected_at' => now(),
                'rejection_reason' => $reason,
            ])->save();
        }

        $period->forceFill([
            'status' => TimesheetPeriod::Rejected,
            'rejected_by' => $actorId,
            'rejected_at' => now(),
            'rejection_reason' => $reason,
            'line_manager_approved_by' => null,
            'line_manager_approved_at' => null,
        ])->save();

        foreach ($entries->pluck('project_id')->unique() as $projectId) {
            $project = Project::query()->whereKey($projectId)->firstOrFail();
            $this->audit->record($project, $actorId, 'timesheet_week_rejected', "Rejected week {$period->week_iso} of user {$period->employee_id}: {$reason}", ['status' => 'submitted'], ['status' => 'rejected'], $period);
        }

        return $period;
    }

    /**
     * @param  Collection<int, ProjectTimesheet>  $existing  rows of the period, updated in place as entries are created
     * @param  array{project_id: string, wbs_node_id: string|null, ticket_id: string|null, activity_type_code: string, is_billable: bool, cells?: array<string, array{hours: string, description: string|null}>}  $row
     */
    private function upsertEntry(TimesheetPeriod $period, Project $project, array $row, string $date, string $hours, ?string $description, Collection $existing): ProjectTimesheet
    {
        $key = $this->rowKey($row);
        $current = $existing->first(fn (ProjectTimesheet $entry): bool => $this->entryKey($entry) === $key && $entry->work_date->toDateString() === $date);
        $positive = Money::isPositive($hours);

        if ($current instanceof ProjectTimesheet) {
            $unchanged = Money::compare($current->hours_worked, $hours) === 0 && $current->work_summary === $description && $current->activity_type_code === $row['activity_type_code'];

            if (! $unchanged) {
                $rates = $positive ? $this->rates->resolve($project, (string) $period->employee_id, $row['wbs_node_id'], $date, $row['is_billable']) : ['cost_rate' => '0.00', 'charge_rate' => '0.00', 'role' => null];
                $current->forceFill($this->amounts($hours, $rates) + ['work_summary' => $description, 'activity_type_code' => $row['activity_type_code']])->save();
            }

            return $current;
        }

        $rates = $positive ? $this->rates->resolve($project, (string) $period->employee_id, $row['wbs_node_id'], $date, $row['is_billable']) : ['cost_rate' => '0.00', 'charge_rate' => '0.00', 'role' => null];

        $entry = ProjectTimesheet::create([
            'tenant_id' => $project->tenant_id,
            'company_id' => $project->company_id,
            'project_id' => $project->id,
            'user_id' => $period->employee_id,
            'role' => $rates['role'],
            'work_date' => $date,
            'overtime_hours' => '0.00',
            'is_billable' => $row['is_billable'],
            'status' => 'draft',
            'work_summary' => $description,
            'timesheet_period_id' => $period->id,
            'wbs_node_id' => $row['wbs_node_id'],
            'ticket_id' => $row['ticket_id'],
            'activity_type_code' => $row['activity_type_code'],
            'approval_status' => 'Pending',
            'billing_status' => 'Unbilled',
        ] + $this->amounts($hours, $rates));
        $existing->push($entry);

        return $entry;
    }

    /**
     * @param  array{cost_rate: string, charge_rate: string, role?: string|null}  $rates
     * @return array<string, string>
     */
    private function amounts(string $hours, array $rates): array
    {
        return [
            'hours_worked' => Money::amount($hours),
            'cost_rate' => $rates['cost_rate'],
            'charge_rate' => $rates['charge_rate'],
            'total_cost' => Money::amount(Money::mul($hours, $rates['cost_rate'])),
            'total_charge' => Money::amount(Money::mul($hours, $rates['charge_rate'])),
        ];
    }

    /**
     * Validates the rows of the grid and merges those with the same key.
     *
     * @param  list<array{project_id: string, wbs_node_id: string|null, ticket_id: string|null, activity_type_code: string, is_billable: bool, cells: array<string, array{hours: string|int|float, description?: string|null}>}>  $rows
     * @return array<string, array{project_id: string, wbs_node_id: string|null, ticket_id: string|null, activity_type_code: string, is_billable: bool, cells: array<string, array{hours: string, description: string|null}>}>
     */
    private function normaliseRows(array $rows, IsoWeek $week): array
    {
        $activities = [...(array) config('project_timesheets.activity_types', []), self::DefaultActivity];
        $merged = [];

        foreach ($rows as $index => $row) {
            $activity = $row['activity_type_code'] !== '' ? $row['activity_type_code'] : self::DefaultActivity;

            if (! in_array($activity, $activities, true)) {
                throw ValidationException::withMessages(["rows.{$index}.activity_type_code" => __('projects_errors.weekly.unknown_activity', ['code' => $activity])]);
            }

            $normalised = [
                'project_id' => $row['project_id'],
                'wbs_node_id' => $row['wbs_node_id'] ?? null,
                'ticket_id' => $row['ticket_id'] ?? null,
                'activity_type_code' => $activity,
                'is_billable' => (bool) $row['is_billable'],
                'cells' => [],
            ];
            $key = $this->rowKey($normalised);
            $merged[$key] ??= $normalised;

            foreach ($row['cells'] as $date => $cell) {
                if (! $week->contains($date)) {
                    throw ValidationException::withMessages(["rows.{$index}.cells.{$date}" => __('projects_errors.weekly.date_outside_week', ['date' => $date, 'week' => $week->toString()])]);
                }

                $hours = Money::of($cell['hours']);

                if (Money::isNegative($hours) || Money::compare($hours, self::MaxHoursPerDay) > 0) {
                    throw ValidationException::withMessages(["rows.{$index}.cells.{$date}.hours" => __('projects_errors.timesheet.hours_range')]);
                }

                $merged[$key]['cells'][$date] = ['hours' => $hours, 'description' => isset($cell['description']) && $cell['description'] !== '' ? (string) $cell['description'] : null];
            }
        }

        return $merged;
    }

    /**
     * @param  array{wbs_node_id: string|null, ticket_id: string|null}  $row
     */
    private function assertRowTargets(Project $project, array $row): void
    {
        if (! $project->isOpen()) {
            throw new ConflictHttpException(__('projects_errors.timesheet.project_closed', ['number' => $project->project_number, 'status' => $project->status]));
        }

        if ($row['wbs_node_id'] !== null && ! ProjectWbsNode::query()->whereKey($row['wbs_node_id'])->where('project_id', $project->id)->exists()) {
            throw ValidationException::withMessages(['wbs_node_id' => __('projects_errors.wbs.node_not_in_project')]);
        }

        if ($row['ticket_id'] !== null && ! DB::table('esm_tickets')->where('id', $row['ticket_id'])->where('tenant_id', $project->tenant_id)->exists()) {
            throw ValidationException::withMessages(['ticket_id' => __('projects_errors.weekly.unknown_ticket')]);
        }
    }

    private function assertDayCaps(string $employeeId, IsoWeek $week): void
    {
        $perDay = ProjectTimesheet::query()
            ->where('user_id', $employeeId)
            ->whereDate('work_date', '>=', $week->start()->toDateString())
            ->whereDate('work_date', '<=', $week->end()->toDateString())
            ->get(['work_date', 'hours_worked'])
            ->groupBy(fn (ProjectTimesheet $entry): string => $entry->work_date->toDateString());

        foreach ($perDay as $date => $entries) {
            $booked = Money::add(...$entries->pluck('hours_worked')->map(fn (mixed $hours): string => (string) $hours)->all());

            if (Money::compare($booked, self::MaxHoursPerDay) > 0) {
                throw ValidationException::withMessages(['hours' => __('projects_errors.timesheet.day_exceeds_24', ['hours' => $booked, 'date' => $date])]);
            }
        }
    }

    private function assertEditable(TimesheetPeriod $period): void
    {
        if (! $period->isEditable()) {
            throw new ConflictHttpException(__('projects_errors.weekly.locked', ['week' => $period->week_iso, 'status' => $period->status]));
        }
    }

    /**
     * Rows logged one by one (outside the grid) join the period of their week.
     */
    private function attachStrayEntries(TimesheetPeriod $period, IsoWeek $week): void
    {
        ProjectTimesheet::query()
            ->where('user_id', $period->employee_id)
            ->whereNull('timesheet_period_id')
            ->whereDate('work_date', '>=', $week->start()->toDateString())
            ->whereDate('work_date', '<=', $week->end()->toDateString())
            ->whereIn('status', ProjectTimesheet::EditableStatuses)
            ->update(['timesheet_period_id' => $period->id, 'activity_type_code' => self::DefaultActivity]);
    }

    private function project(string $projectId): Project
    {
        return Project::query()->whereKey($projectId)->first() ?? throw ValidationException::withMessages(['project_id' => __('projects_errors.weekly.unknown_project')]);
    }

    private function week(string $weekIso): IsoWeek
    {
        try {
            return IsoWeek::parse($weekIso);
        } catch (InvalidArgumentException) {
            throw ValidationException::withMessages(['week_iso' => __('projects_errors.weekly.invalid_week', ['week' => $weekIso])]);
        }
    }

    /**
     * @param  array{project_id: string, wbs_node_id: string|null, ticket_id: string|null, activity_type_code: string, is_billable: bool}  $row
     */
    private function rowKey(array $row): string
    {
        return implode('|', [$row['project_id'], $row['wbs_node_id'] ?? '', $row['ticket_id'] ?? '', $row['activity_type_code'], $row['is_billable'] ? '1' : '0']);
    }

    private function entryKey(ProjectTimesheet $entry): string
    {
        return implode('|', [$entry->project_id, $entry->wbs_node_id ?? '', $entry->ticket_id ?? '', $entry->activity_type_code ?? self::DefaultActivity, $entry->is_billable ? '1' : '0']);
    }

    /**
     * @return array{project_id: string, wbs_node_id: string|null, ticket_id: string|null, activity_type_code: string, is_billable: bool, cells: array<string, array{hours: string, description: string|null}>}
     */
    private function rowOf(ProjectTimesheet $entry): array
    {
        return [
            'project_id' => (string) $entry->project_id,
            'wbs_node_id' => $entry->wbs_node_id,
            'ticket_id' => $entry->ticket_id,
            'activity_type_code' => $entry->activity_type_code ?? self::DefaultActivity,
            'is_billable' => (bool) $entry->is_billable,
            'cells' => [],
        ];
    }
}
