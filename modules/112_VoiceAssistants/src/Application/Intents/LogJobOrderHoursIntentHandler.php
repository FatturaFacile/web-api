<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Carbon\CarbonImmutable;
use Illuminate\Validation\ValidationException;
use Modules\Projects\Models\Project;
use Modules\Projects\Services\Timesheets\WeeklyTimesheetService;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Support\SpokenNumber;
use Symfony\Component\HttpKernel\Exception\HttpException;

/**
 * Logs a number of hours directly on a job order or a customer ("register 2 hours of intervention at the customer Bianchi", Mod 080 and Mod 084) on the
 * weekly timesheet of the speaker, for today or for the date they gave.
 */
final class LogJobOrderHoursIntentHandler extends AbstractJobOrderIntentHandler
{
    public function intent(): VoiceIntent
    {
        return VoiceIntent::LogJobOrderHours;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = WeeklyTimesheetService::class.'::addTime';
        $hours = SpokenNumber::decimal($context->slot('hours'));

        if ($hours === null) {
            return $this->ask('job.ask_hours', $executed, 'hours_missing');
        }

        if ($hours <= 0 || $hours > 24) {
            return $this->ask('job.hours_invalid', $executed, 'hours_invalid', ['hours' => SpokenValue::number($hours)]);
        }

        $employeeId = $this->employeeId($context, $executed);

        if ($employeeId instanceof IntentResult) {
            return $employeeId;
        }

        $project = $this->project($context, $executed);

        if ($project instanceof IntentResult) {
            return $project;
        }

        $date = $this->date($context->slotString('date'));

        try {
            $entry = app(WeeklyTimesheetService::class)->addTime(
                employeeId: $employeeId,
                date: $date,
                projectId: (string) $project->id,
                wbsNodeId: null,
                ticketId: null,
                activity: WeeklyTimesheetService::DefaultActivity,
                isBillable: true,
                hours: number_format($hours, 2, '.', ''),
                description: $context->slotString('description'),
            );
        } catch (HttpException|ValidationException $exception) {
            return IntentResult::fail('job.hours_rejected', 'hours_rejected', $executed, ['job' => $this->label($project)]);
        }

        return IntentResult::say('job.hours_logged', $executed, [
            'hours' => SpokenValue::number($hours),
            'job' => $this->label($project),
        ], [
            'project_id' => (string) $project->id,
            'timesheet_entry_id' => (string) $entry->id,
            'work_date' => $date,
            'hours' => number_format($hours, 2, '.', ''),
        ]);
    }

    private function date(?string $spoken): string
    {
        if ($spoken !== null && preg_match('/^\d{4}-\d{2}-\d{2}$/', $spoken) === 1) {
            return CarbonImmutable::parse($spoken)->min(CarbonImmutable::today())->toDateString();
        }

        return CarbonImmutable::today()->toDateString();
    }

    private function label(Project $project): string
    {
        return (string) ($project->name ?: $project->project_number);
    }
}
