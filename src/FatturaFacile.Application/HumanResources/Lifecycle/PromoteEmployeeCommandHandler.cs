// <copyright file="PromoteEmployeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Handles <see cref="PromoteEmployeeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="events">The history.</param>
/// <param name="recorder">The lifecycle recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PromoteEmployeeCommandHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, IRepository<EmployeeLifecycleEvent> events, EmployeeLifecycleRecorder recorder, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<PromoteEmployeeCommand, EmployeeLifecycleEventDto>
{
    /// <inheritdoc/>
    public Task<EmployeeLifecycleEventDto> Handle(PromoteEmployeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeLifecycleEventDto> HandleCoreAsync(PromoteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (EmploymentStatuses.Departed.Contains(employee.EmploymentStatus, StringComparer.Ordinal))
        {
            throw HrErrors.EmployeeDeparted(employee.EmploymentStatus);
        }

        var date = request.EffectiveDate.Or(fallback: null) ?? DateOnly.FromDateTime(clock.UtcNow);
        var salary = request.NewBaseAnnualSalary.Value!.Value;
        var employeeId = employee.Id;
        if (await events.AnyAsync(x => x.EmployeeId == employeeId && x.EventType == "promotion" && x.EffectiveDate == date && x.ToSalary == salary, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.PromotionDuplicate();
        }

        var entry = new EmployeeLifecycleEvent
        {
            EventType = "promotion",
            EffectiveDate = date,
            FromStatus = employee.EmploymentStatus,
            ToStatus = "promoted",
            FromDepartmentId = employee.DepartmentId,
            ToDepartmentId = employee.DepartmentId,
            FromPositionId = employee.PositionId,
            ToPositionId = request.NewPositionId.Or(fallback: null) ?? employee.PositionId,
            FromJobGradeId = employee.JobGradeId,
            ToJobGradeId = request.NewJobGradeId.Or(fallback: null) ?? employee.JobGradeId,
            FromSalary = employee.BaseAnnualSalary,
            ToSalary = salary,
            Reason = request.Reason.Or(fallback: null) ?? "Merit and performance promotion",
        };
        employee.EmploymentStatus = entry.ToStatus;
        employee.PositionId = entry.ToPositionId;
        employee.JobGradeId = entry.ToJobGradeId;
        employee.BaseAnnualSalary = salary;
        employee.HourlyCostRate = HrPay.LoadedHourlyCost(salary);
        employees.Update(employee);
        foreach (var contract in await contracts.ListAsync(x => x.EmployeeId == employeeId && x.IsActive, cancellationToken).ConfigureAwait(false))
        {
            contract.JobGradeId = entry.ToJobGradeId;
            contract.BaseAnnualSalary = salary;
            contract.HourlyRate = HrPay.HourlyRate(salary);
            contract.LoadedHourlyCost = employee.HourlyCostRate;
            contracts.Update(contract);
        }

        await recorder.RecordAsync(employee, entry, "HR_EMPLOYEE_PROMOTED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeLifecycleEventDto>(entry);
    }
}
