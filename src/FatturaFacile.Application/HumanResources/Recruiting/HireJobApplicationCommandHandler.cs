// <copyright file="HireJobApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="HireJobApplicationCommand"/>: the candidate becomes an employee through the ordinary hire, the application is
/// closed with the hired stage and kept only until its retention ends, and the onboarding starts from the template when one is given.
/// </summary>
/// <param name="sender">Sends the ordinary hire.</param>
/// <param name="postings">The postings.</param>
/// <param name="templates">The onboarding templates.</param>
/// <param name="checklists">The onboarding checklists.</param>
/// <param name="tasks">The onboarding tasks.</param>
/// <param name="decider">Ends the application.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class HireJobApplicationCommandHandler(
    ISender sender,
    IRepository<JobPosting> postings,
    IRepository<OnboardingTemplate> templates,
    IRepository<OnboardingChecklist> checklists,
    IRepository<OnboardingTask> tasks,
    JobApplicationDecider decider,
    ISecretProtector protector,
    IUnitOfWork unitOfWork) : IRequestHandler<HireJobApplicationCommand, HiredEmployeeDto>
{
    /// <inheritdoc/>
    public Task<HiredEmployeeDto> Handle(HireJobApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HiredEmployeeDto> HandleCoreAsync(HireJobApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await decider.ActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var posting = await postings.GetByIdAsync(application.JobPostingId, cancellationToken).ConfigureAwait(false);
        var hireDate = request.HireDate.Value!.Value;
        var employee = await sender.Send(
            new HireEmployeeCommand
            {
                FirstName = new Optional<string?>(protector.Unprotect(application.FirstName)),
                LastName = new Optional<string?>(protector.Unprotect(application.LastName)),
                WorkEmail = new Optional<string?>(request.WorkEmail.Or(fallback: null) ?? protector.Unprotect(application.Email)),
                BaseAnnualSalary = new Optional<decimal?>(request.BaseAnnualSalary.Value),
                HireDate = new Optional<DateOnly?>(hireDate),
                DepartmentId = new Optional<Guid?>(request.DepartmentId.Or(fallback: null) ?? posting?.DepartmentId),
                PositionId = new Optional<Guid?>(request.PositionId.Or(fallback: null) ?? posting?.PositionId),
                EmploymentType = new Optional<string?>(request.EmploymentType.Or(fallback: null) ?? posting?.EmploymentType ?? "full_time"),
                ContractType = new Optional<string?>(request.ContractType.Or(fallback: null) ?? "permanent"),
                WeeklyHours = new Optional<decimal?>(request.WeeklyHours.Or(fallback: null) ?? 40m),
                ProbationMonths = new Optional<int?>(request.ProbationMonths.Or(fallback: null) ?? 3),
            },
            cancellationToken).ConfigureAwait(false);
        application.EmployeeId = employee.Id;
        await decider.CloseAsync(application, JobApplicationStatuses.Hired, PipelineOutcomes.Hired, cancellationToken).ConfigureAwait(false);
        if (request.OnboardingTemplateId.Or(fallback: null) is { } templateId)
        {
            await StartOnboardingAsync(employee.Id, templateId, hireDate, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new HiredEmployeeDto { EmployeeId = employee.Id, EmployeeNumber = employee.EmployeeNumber };
    }

    private async Task StartOnboardingAsync(Guid employeeId, Guid templateId, DateOnly start, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(templateId, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.OnboardingTemplateNotFound();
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
    }
}
