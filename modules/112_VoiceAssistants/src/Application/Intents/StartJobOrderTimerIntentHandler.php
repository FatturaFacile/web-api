<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Illuminate\Validation\ValidationException;
use Modules\Projects\Commands\StartProjectTimerCommand;
use Modules\Projects\Models\Project;
use Modules\Projects\Services\Timesheets\ProjectTimerService;
use Modules\Projects\Services\Timesheets\WeeklyTimesheetService;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;

/**
 * Starts the live timer of the speaker on a job order, named by its code or customer (Mod 080). A timer that is already running is stopped and logged
 * first by the timer service, and the answer says so.
 */
final class StartJobOrderTimerIntentHandler extends AbstractJobOrderIntentHandler
{
    public function intent(): VoiceIntent
    {
        return VoiceIntent::StartJobOrderTimer;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = ProjectTimerService::class.'::start';
        $employeeId = $this->employeeId($context, $executed);

        if ($employeeId instanceof IntentResult) {
            return $employeeId;
        }

        $project = $this->project($context, $executed);

        if ($project instanceof IntentResult) {
            return $project;
        }

        try {
            $started = app(ProjectTimerService::class)->start(new StartProjectTimerCommand(
                employeeId: $employeeId,
                projectId: (string) $project->id,
                wbsNodeId: null,
                ticketId: null,
                activityTypeCode: WeeklyTimesheetService::DefaultActivity,
                isBillable: true,
                description: $context->slotString('description'),
            ));
        } catch (ConflictHttpException|ValidationException $exception) {
            return IntentResult::fail('job.cannot_start', 'timer_rejected', $executed, ['job' => $this->label($project)]);
        }

        $speech = [['job.timer_started', ['job' => $this->label($project)]]];

        if ($started['stopped_entry'] !== null) {
            $speech[] = ['job.previous_timer_logged', ['hours' => (string) $started['stopped_entry']->hours_worked]];
        }

        return new IntentResult($speech, $executed, [
            'project_id' => (string) $project->id,
            'project_number' => (string) $project->project_number,
            'timer_started_at' => $started['timer']->started_at->toIso8601String(),
            'stopped_entry_id' => $started['stopped_entry']?->id,
        ]);
    }

    private function label(Project $project): string
    {
        return (string) ($project->name ?: $project->project_number);
    }
}
