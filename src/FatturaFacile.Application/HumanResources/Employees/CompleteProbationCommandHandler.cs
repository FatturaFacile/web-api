// <copyright file="CompleteProbationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Handles <see cref="CompleteProbationCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="events">The events.</param>
/// <param name="audit">The audit.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CompleteProbationCommandHandler(IRepository<Employee> employees, IRepository<EmployeeLifecycleEvent> events, HrAudit audit, IDateTimeProvider clock, ICurrentUserService currentUser, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CompleteProbationCommand, EmployeeDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(CompleteProbationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDto> HandleCoreAsync(CompleteProbationCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        var previous = employee.EmploymentStatus;
        if (!EmploymentStatuses.Working.Contains(previous, StringComparer.Ordinal))
        {
            throw HrErrors.ProbationNotCompletable(previous);
        }

        var date = request.ConfirmationDate ?? DateOnly.FromDateTime(clock.UtcNow);
        employee.EmploymentStatus = EmploymentStatuses.Active;
        employee.ConfirmationDate = date;
        employees.Update(employee);
        await events.AddAsync(
            new EmployeeLifecycleEvent
            {
                EmployeeId = employee.Id,
                EventType = "probation_passed",
                EffectiveDate = date,
                FromStatus = previous,
                ToStatus = EmploymentStatuses.Active,
                FromSalary = employee.BaseAnnualSalary,
                ToSalary = employee.BaseAnnualSalary,
                Reason = "Probation period successfully completed",
                InitiatedByUserId = currentUser.UserId,
            },
            cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_number"] = employee.EmployeeNumber, ["from"] = previous };
        await audit.AppendAsync("HR_PROBATION_COMPLETED", nameof(Employee), employee.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
