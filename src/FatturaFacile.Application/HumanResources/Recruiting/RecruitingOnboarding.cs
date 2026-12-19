// <copyright file="RecruitingOnboarding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Starts the onboarding checklist of a hired candidate from the oldest onboarding template.</summary>
/// <param name="templates">The onboarding templates.</param>
/// <param name="checklists">The onboarding checklists.</param>
/// <param name="tasks">The onboarding tasks.</param>
public sealed class RecruitingOnboarding(IRepository<OnboardingTemplate> templates, IRepository<OnboardingChecklist> checklists, IRepository<OnboardingTask> tasks)
{
    /// <summary>The onboarding was started.</summary>
    public const string Started = "started";

    /// <summary>There is no onboarding template, or the onboarding was not asked for.</summary>
    public const string NotAvailable = "not_available";

    /// <summary>Creates the checklist and its tasks of the oldest onboarding template.</summary>
    /// <param name="employeeId">The new employee.</param>
    /// <param name="start">The first day of work.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was started.</returns>
    public async Task<CandidateOnboardingDto> StartAsync(Guid employeeId, DateOnly start, CancellationToken cancellationToken)
    {
        var template = (await templates.ListAsync(x => x.Kind == OnboardingKinds.Onboarding, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .FirstOrDefault();
        if (template is null)
        {
            return new CandidateOnboardingDto { Status = NotAvailable };
        }

        var checklist = new OnboardingChecklist { EmployeeId = employeeId, OnboardingTemplateId = template.Id, Kind = OnboardingKinds.Onboarding, ReferenceDate = start };
        await checklists.AddAsync(checklist, cancellationToken).ConfigureAwait(false);
        var order = 0;
        foreach (var task in OnboardingTemplateTasks.Read(template.Tasks))
        {
            await tasks.AddAsync(
                new OnboardingTask
                {
                    OnboardingChecklistId = checklist.Id,
                    Title = task.Title,
                    DueOn = start.AddDays(task.DueAfterDays ?? 0),
                    SortOrder = order++,
                },
                cancellationToken).ConfigureAwait(false);
        }

        return new CandidateOnboardingDto { Status = Started, ChecklistId = checklist.Id, TasksCount = order };
    }
}
