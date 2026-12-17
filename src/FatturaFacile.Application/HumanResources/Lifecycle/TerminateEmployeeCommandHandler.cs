// <copyright file="TerminateEmployeeCommandHandler.cs" company="Fattura Facile">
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

/// <summary>Handles <see cref="TerminateEmployeeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="recorder">The lifecycle recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TerminateEmployeeCommandHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, EmployeeLifecycleRecorder recorder, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<TerminateEmployeeCommand, EmployeeDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(TerminateEmployeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDto> HandleCoreAsync(TerminateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (string.Equals(employee.EmploymentStatus, EmploymentStatuses.Terminated, StringComparison.Ordinal))
        {
            throw HrErrors.EmployeeAlreadyTerminated();
        }

        var date = request.TerminationDate.Value!.Value;
        var by = request.TerminatedBy.Or(fallback: null) ?? "employer";
        var notified = request.NoticeGivenOn.Or(fallback: null) ?? DateOnly.FromDateTime(clock.UtcNow);
        var employeeId = employee.Id;
        DateOnly? noticeEnd = null;
        foreach (var contract in await contracts.ListAsync(x => x.EmployeeId == employeeId && x.IsActive, cancellationToken).ConfigureAwait(false))
        {
            noticeEnd = NoticePeriod.EndOf(contract, string.Equals(by, "employee", StringComparison.Ordinal), notified);
            contract.Status = EmploymentStatuses.Terminated;
            contract.IsActive = false;
            contract.EndDate = date;
            contract.NoticeEndDate = noticeEnd;
            contracts.Update(contract);
        }

        var entry = new EmployeeLifecycleEvent
        {
            EventType = (request.StartOffboarding.Or(fallback: null) ?? true) ? "offboarding" : "termination",
            EffectiveDate = date,
            FromStatus = employee.EmploymentStatus,
            ToStatus = EmploymentStatuses.Terminated,
            FromSalary = employee.BaseAnnualSalary,
            ToSalary = 0m,
            Reason = request.Reason.Value,
            Snapshot = JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal) { ["notice_end_date"] = noticeEnd, ["terminated_by"] = by }),
        };
        employee.EmploymentStatus = EmploymentStatuses.Terminated;
        employee.TerminationDate = date;
        employee.TerminationReason = request.Reason.Value;
        employee.StatusStartedOn = null;
        employee.StatusEndsOn = null;
        employee.StatusReason = null;
        employee.StatusPrevious = null;
        employees.Update(employee);
        await recorder.RecordAsync(employee, entry, "HR_EMPLOYEE_TERMINATED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
