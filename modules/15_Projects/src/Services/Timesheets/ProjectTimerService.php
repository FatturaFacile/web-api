<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Projects\Commands\DiscardProjectTimerCommand;
use Modules\Projects\Commands\PauseProjectTimerCommand;
use Modules\Projects\Commands\ResumeProjectTimerCommand;
use Modules\Projects\Commands\StartProjectTimerCommand;
use Modules\Projects\Commands\StopProjectTimerCommand;
use Modules\Projects\Models\ActiveProjectTimer;
use Modules\Projects\Models\Project;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Models\ProjectWbsNode;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;

/**
 * The live timer of an employee (Mod 080): one per person. Starting a new one stops and logs the running one first, so
 * no time is lost. Stopping rounds the duration up to the block of config/project_timesheets.php and adds it to the
 * grid of the week; when the week can no longer change the timer keeps running instead of losing the time.
 */
final readonly class ProjectTimerService
{
    public function __construct(private WeeklyTimesheetService $weekly, private TenantContext $tenantContext) {}

    public function current(string $employeeId): ?ActiveProjectTimer
    {
        return ActiveProjectTimer::query()->where('employee_id', $employeeId)->first();
    }

    /**
     * @return array{timer: ActiveProjectTimer, stopped_entry: ProjectTimesheet|null}
     *
     * @throws ValidationException when the project, WBS node or activity does not fit
     * @throws ConflictHttpException when the project no longer accepts time
     */
    public function start(StartProjectTimerCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $project = Project::query()->whereKey($command->projectId)->first();

            if (! $project instanceof Project) {
                throw ValidationException::withMessages(['project_id' => __('projects_errors.weekly.unknown_project')]);
            }

            if (! $project->isOpen()) {
                throw new ConflictHttpException(__('projects_errors.timesheet.project_closed', ['number' => $project->project_number, 'status' => $project->status]));
            }

            if ($command->wbsNodeId !== null && ! ProjectWbsNode::query()->whereKey($command->wbsNodeId)->where('project_id', $project->id)->exists()) {
                throw ValidationException::withMessages(['wbs_node_id' => __('projects_errors.wbs.node_not_in_project')]);
            }

            $activities = [...(array) config('project_timesheets.activity_types', []), WeeklyTimesheetService::DefaultActivity];

            if (! in_array($command->activityTypeCode, $activities, true)) {
                throw ValidationException::withMessages(['activity_type_code' => __('projects_errors.weekly.unknown_activity', ['code' => $command->activityTypeCode])]);
            }

            $running = ActiveProjectTimer::query()->where('employee_id', $command->employeeId)->lockForUpdate()->first();
            $stopped = $running instanceof ActiveProjectTimer ? $this->log($running, null) : null;

            $tenantId = (string) $this->tenantContext->getTenantId();
            $timer = ActiveProjectTimer::create([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'employee_id' => $command->employeeId,
                'project_id' => $project->id,
                'wbs_node_id' => $command->wbsNodeId,
                'ticket_id' => $command->ticketId,
                'activity_type_code' => $command->activityTypeCode,
                'is_billable' => $command->isBillable,
                'description' => $command->description,
                'started_at' => now(),
                'accumulated_seconds' => 0,
                'is_paused' => false,
            ]);

            return ['timer' => $timer, 'stopped_entry' => $stopped];
        });
    }

    public function pause(PauseProjectTimerCommand $command): ActiveProjectTimer
    {
        return DB::transaction(function () use ($command): ActiveProjectTimer {
            $timer = $this->lockedTimer($command->employeeId);

            if ($timer->is_paused) {
                throw new ConflictHttpException(__('projects_errors.timer.already_paused'));
            }

            $timer->forceFill(['accumulated_seconds' => $timer->elapsedSeconds(), 'is_paused' => true])->save();

            return $timer;
        });
    }

    public function resume(ResumeProjectTimerCommand $command): ActiveProjectTimer
    {
        return DB::transaction(function () use ($command): ActiveProjectTimer {
            $timer = $this->lockedTimer($command->employeeId);

            if (! $timer->is_paused) {
                throw new ConflictHttpException(__('projects_errors.timer.not_paused'));
            }

            $timer->forceFill(['started_at' => now(), 'is_paused' => false])->save();

            return $timer;
        });
    }

    public function stop(StopProjectTimerCommand $command): ProjectTimesheet
    {
        return DB::transaction(fn (): ProjectTimesheet => $this->log($this->lockedTimer($command->employeeId), $command->description));
    }

    public function discard(DiscardProjectTimerCommand $command): void
    {
        $this->lockedTimer($command->employeeId)->forceDelete();
    }

    /**
     * Rounds the time of the timer up, adds it to the week and removes the timer.
     */
    private function log(ActiveProjectTimer $timer, ?string $description): ProjectTimesheet
    {
        $block = max(1, (int) config('project_timesheets.timer_rounding_minutes', 1));
        $minutes = (int) ceil(max(1, $timer->elapsedSeconds()) / 60);
        $minutes = (int) (ceil($minutes / $block) * $block);
        $hours = number_format(min($minutes / 60, 24), 2, '.', '');

        $entry = $this->weekly->addTime(
            employeeId: (string) $timer->employee_id,
            date: now()->toDateString(),
            projectId: (string) $timer->project_id,
            wbsNodeId: $timer->wbs_node_id,
            ticketId: $timer->ticket_id,
            activity: $timer->activity_type_code,
            isBillable: $timer->is_billable,
            hours: $hours === '0.00' ? '0.01' : $hours,
            description: $description ?? $timer->description,
        );
        $timer->forceDelete();

        return $entry;
    }

    private function lockedTimer(string $employeeId): ActiveProjectTimer
    {
        $timer = ActiveProjectTimer::query()->where('employee_id', $employeeId)->lockForUpdate()->first();

        if (! $timer instanceof ActiveProjectTimer) {
            throw new ConflictHttpException(__('projects_errors.timer.none_running'));
        }

        return $timer;
    }
}
