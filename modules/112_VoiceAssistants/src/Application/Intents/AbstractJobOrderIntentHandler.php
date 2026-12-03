<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\Projects\Models\Project;
use Modules\VoiceAssistants\Application\Services\VoiceEntityFinder;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;

/**
 * Common ground of the job order intents (Mod 080): the speaker is an employee, and a job order is named by its code or by its customer.
 */
abstract class AbstractJobOrderIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(protected readonly AttendanceDirectory $directory, protected readonly VoiceEntityFinder $finder) {}

    /**
     * The employee record of the speaker, or the spoken refusal.
     */
    protected function employeeId(VoiceExecutionContext $context, string $executed): string|IntentResult
    {
        try {
            return (string) $this->directory->employeeOfUser($context->user)->id;
        } catch (AttendanceException $exception) {
            return IntentResult::fail('job.no_employee', $exception->errorCode(), $executed);
        }
    }

    /**
     * The one open job order the speaker named, or the spoken question (which job? not found, several).
     */
    protected function project(VoiceExecutionContext $context, string $executed): Project|IntentResult
    {
        $query = $context->slotString('job') ?? $context->slotString('customer');

        if ($query === null) {
            return $this->ask('job.ask_job', $executed, 'job_missing');
        }

        $matches = $this->finder->openProjects($query);

        if ($matches->isEmpty()) {
            return $this->ask('job.not_found', $executed, 'job_not_found', ['query' => $query]);
        }

        if ($matches->count() > 1) {
            return $this->ask('job.ambiguous', $executed, 'job_ambiguous', $this->candidateParams($matches, static fn (object $project): string => (string) ($project->name ?: $project->project_number)));
        }

        /** @var Project $project */
        $project = $matches->first();

        return $project;
    }
}
