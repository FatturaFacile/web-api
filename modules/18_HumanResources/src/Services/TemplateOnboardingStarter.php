<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services;

use Illuminate\Support\Carbon;
use Modules\HumanResources\Contracts\OnboardingStarterInterface;
use Modules\HumanResources\DTOs\OnboardingStartResultDTO;
use Modules\HumanResources\Enums\OnboardingStatus;
use Modules\HumanResources\Models\CandidateApplication;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\OnboardingChecklist;
use Modules\HumanResources\Models\OnboardingTask;
use Modules\HumanResources\Models\OnboardingTemplate;

/**
 * Starts the onboarding of a new hire from the oldest onboarding template of the company. Runs inside the hire
 * transaction. Without a template nothing is created (status not available): the task titles are company data.
 */
final readonly class TemplateOnboardingStarter implements OnboardingStarterInterface
{
    public function start(Employee $employee, CandidateApplication $application): OnboardingStartResultDTO
    {
        $template = OnboardingTemplate::query()
            ->where('kind', OnboardingTemplate::KindOnboarding)
            ->orderBy('created_at')
            ->first();

        if ($template === null || $template->tasks === []) {
            return new OnboardingStartResultDTO(OnboardingStatus::NotAvailable);
        }

        $existing = OnboardingChecklist::query()
            ->where('employee_id', $employee->id)
            ->where('kind', OnboardingChecklist::KindOnboarding)
            ->whereNull('completed_at')
            ->first();

        if ($existing !== null) {
            return new OnboardingStartResultDTO(OnboardingStatus::Started, (string) $existing->id);
        }

        $reference = Carbon::parse($employee->hire_date ?? Carbon::today())->startOfDay();

        $checklist = OnboardingChecklist::create([
            'employee_id' => $employee->id,
            'onboarding_template_id' => $template->id,
            'kind' => OnboardingChecklist::KindOnboarding,
            'reference_date' => $reference->format('Y-m-d'),
        ]);

        foreach (array_values($template->tasks) as $order => $task) {
            OnboardingTask::create([
                'onboarding_checklist_id' => $checklist->id,
                'title' => (string) $task['title'],
                'code' => $task['code'] ?? null,
                'due_on' => $reference->copy()->addDays((int) ($task['due_after_days'] ?? 0))->format('Y-m-d'),
                'sort_order' => $order,
            ]);
        }

        return new OnboardingStartResultDTO(OnboardingStatus::Started, (string) $checklist->id);
    }
}
