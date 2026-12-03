<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\Projects\Commands\StopProjectTimerCommand;
use Modules\Projects\Models\Project;
use Modules\Projects\Services\Timesheets\ProjectTimerService;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Stops the running job order timer of the speaker and logs the elapsed time on the timesheet (Mod 080).
 */
final class StopJobOrderTimerIntentHandler extends AbstractJobOrderIntentHandler
{
    public function intent(): VoiceIntent
    {
        return VoiceIntent::StopJobOrderTimer;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = ProjectTimerService::class.'::stop';
        $employeeId = $this->employeeId($context, $executed);

        if ($employeeId instanceof IntentResult) {
            return $employeeId;
        }

        $timers = app(ProjectTimerService::class);
        $timer = $timers->current($employeeId);

        if ($timer === null) {
            return IntentResult::fail('job.timer_not_running', 'timer_not_running', $executed);
        }

        $elapsedMinutes = (int) ceil(max(0, $timer->elapsedSeconds()) / 60);
        $project = Project::query()->find($timer->project_id);
        $entry = $timers->stop(new StopProjectTimerCommand($employeeId, $context->slotString('description')));

        return IntentResult::say('job.timer_stopped', $executed, [
            'job' => (string) ($project?->name ?: $project?->project_number ?: ''),
            'duration' => SpokenValue::minutes($elapsedMinutes),
            'hours' => (string) $entry->hours_worked,
        ], [
            'project_id' => (string) $timer->project_id,
            'timesheet_entry_id' => (string) $entry->id,
            'hours_worked' => (string) $entry->hours_worked,
            'elapsed_minutes' => $elapsedMinutes,
        ]);
    }
}
