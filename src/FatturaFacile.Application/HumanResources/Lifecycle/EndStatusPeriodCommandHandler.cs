// <copyright file="EndStatusPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Handles <see cref="EndStatusPeriodCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="recorder">The lifecycle recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class EndStatusPeriodCommandHandler(IRepository<Employee> employees, EmployeeLifecycleRecorder recorder, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<EndStatusPeriodCommand, EmployeeDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(EndStatusPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDto> HandleCoreAsync(EndStatusPeriodCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (!string.Equals(employee.EmploymentStatus, request.Status, StringComparison.Ordinal))
        {
            throw HrErrors.StatusTransition(employee.EmploymentStatus, EmploymentStatuses.Active);
        }

        var date = request.EffectiveDate.Or(fallback: null) ?? DateOnly.FromDateTime(clock.UtcNow);
        if (date < employee.StatusStartedOn)
        {
            throw HrErrors.StatusEndBeforeStart("effective_date");
        }

        var restored = employee.StatusPrevious is { } held && EmploymentStatuses.Working.Contains(held, StringComparer.Ordinal) ? held : EmploymentStatuses.Active;
        var entry = new EmployeeLifecycleEvent
        {
            EventType = string.Equals(request.Status, EmploymentStatuses.Suspended, StringComparison.Ordinal) ? "reinstatement" : "parental_leave_end",
            EffectiveDate = date,
            FromStatus = employee.EmploymentStatus,
            ToStatus = restored,
            FromSalary = employee.BaseAnnualSalary,
            ToSalary = employee.BaseAnnualSalary,
            Reason = request.Reason.Or(fallback: null),
        };
        employee.EmploymentStatus = restored;
        employee.StatusStartedOn = null;
        employee.StatusEndsOn = null;
        employee.StatusReason = null;
        employee.StatusPrevious = null;
        employees.Update(employee);
        await recorder.RecordAsync(employee, entry, "HR_EMPLOYEE_" + entry.EventType.ToUpperInvariant(), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
