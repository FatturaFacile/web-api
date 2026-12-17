// <copyright file="StartStatusPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Handles <see cref="StartStatusPeriodCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="recorder">The lifecycle recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class StartStatusPeriodCommandHandler(IRepository<Employee> employees, EmployeeLifecycleRecorder recorder, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<StartStatusPeriodCommand, EmployeeDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(StartStatusPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDto> HandleCoreAsync(StartStatusPeriodCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        var previous = employee.EmploymentStatus;
        if (!EmploymentStatuses.Working.Contains(previous, StringComparer.Ordinal))
        {
            throw HrErrors.StatusTransition(previous, request.Status);
        }

        var date = request.EffectiveDate.Or(fallback: null) ?? DateOnly.FromDateTime(clock.UtcNow);
        var endsOn = request.EndsOn.Or(fallback: null);
        if (endsOn < date)
        {
            throw HrErrors.StatusEndBeforeStart("ends_on");
        }

        var entry = new EmployeeLifecycleEvent
        {
            EventType = string.Equals(request.Status, EmploymentStatuses.Suspended, StringComparison.Ordinal) ? "suspension" : "parental_leave_start",
            EffectiveDate = date,
            FromStatus = previous,
            ToStatus = request.Status,
            FromSalary = employee.BaseAnnualSalary,
            ToSalary = employee.BaseAnnualSalary,
            Reason = request.Reason.Or(fallback: null),
            Snapshot = JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal) { ["ends_on"] = endsOn }),
        };
        employee.EmploymentStatus = request.Status;
        employee.StatusStartedOn = date;
        employee.StatusEndsOn = endsOn;
        employee.StatusReason = entry.Reason;
        employee.StatusPrevious = previous;
        employees.Update(employee);
        await recorder.RecordAsync(employee, entry, "HR_EMPLOYEE_" + entry.EventType.ToUpperInvariant(), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
