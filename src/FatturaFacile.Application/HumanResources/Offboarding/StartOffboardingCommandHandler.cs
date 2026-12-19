// <copyright file="StartOffboardingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="StartOffboardingCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="templates">The templates.</param>
/// <param name="checklists">The checklists.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="planner">The task planner.</param>
/// <param name="reader">The checklist reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class StartOffboardingCommandHandler(
    IRepository<Employee> employees,
    IRepository<OnboardingTemplate> templates,
    IRepository<OnboardingChecklist> checklists,
    IRepository<OnboardingTask> tasks,
    OffboardingTaskPlanner planner,
    OffboardingChecklistReader reader,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<StartOffboardingCommand, OffboardingChecklistDto>
{
    /// <inheritdoc/>
    public Task<OffboardingChecklistDto> Handle(StartOffboardingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OffboardingChecklistDto> HandleCoreAsync(StartOffboardingCommand request, CancellationToken cancellationToken)
    {
        var template = await TemplateAsync(request, cancellationToken).ConfigureAwait(false);
        var employeeId = request.EmployeeId.Value!.Value;
        var employee = await employees.GetByIdAsync(employeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (!string.Equals(employee.EmploymentStatus, EmploymentStatuses.Terminated, StringComparison.Ordinal))
        {
            throw OffboardingErrors.EmployeeNotLeaving();
        }

        if (await checklists.AnyAsync(x => x.EmployeeId == employeeId && x.Kind == OnboardingKinds.Offboarding && x.CompletedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw OffboardingErrors.AlreadyStarted();
        }

        template ??= (await templates.ListAsync(x => x.Kind == OnboardingKinds.Offboarding, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id).FirstOrDefault();
        var reference = employee.TerminationDate ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var checklist = new OnboardingChecklist
        {
            EmployeeId = employeeId,
            OnboardingTemplateId = template?.Id,
            Kind = OnboardingKinds.Offboarding,
            ReferenceDate = reference,
        };
        await checklists.AddAsync(checklist, cancellationToken).ConfigureAwait(false);
        var plans = await planner.PlanAsync(template, OffboardingAssets.NamesOf(employee.Metadata), cancellationToken).ConfigureAwait(false);
        var order = 0;
        foreach (var plan in plans)
        {
            await tasks.AddAsync(
                new OnboardingTask
                {
                    OnboardingChecklistId = checklist.Id,
                    Title = plan.Title,
                    Code = plan.Code,
                    DueOn = reference.AddDays(plan.DueAfterDays),
                    SortOrder = order++,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.ViewAsync([checklist], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<OnboardingTemplate?> TemplateAsync(StartOffboardingCommand request, CancellationToken cancellationToken)
    {
        if (request.TemplateId.Or(fallback: null) is not { } templateId)
        {
            return null;
        }

        var template = await templates.GetByIdAsync(templateId, cancellationToken).ConfigureAwait(false);
        return template is { } found && string.Equals(found.Kind, OnboardingKinds.Offboarding, StringComparison.Ordinal)
            ? found
            : throw OffboardingErrors.TemplateNotFound();
    }
}
