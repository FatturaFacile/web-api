// <copyright file="TransferEmployeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Handles <see cref="TransferEmployeeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="recorder">The lifecycle recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TransferEmployeeCommandHandler(IRepository<Employee> employees, EmployeeLifecycleRecorder recorder, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<TransferEmployeeCommand, EmployeeLifecycleEventDto>
{
    /// <inheritdoc/>
    public Task<EmployeeLifecycleEventDto> Handle(TransferEmployeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeLifecycleEventDto> HandleCoreAsync(TransferEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (EmploymentStatuses.Departed.Contains(employee.EmploymentStatus, StringComparer.Ordinal))
        {
            throw HrErrors.EmployeeDeparted(employee.EmploymentStatus);
        }

        var entry = new EmployeeLifecycleEvent
        {
            EventType = "transfer",
            EffectiveDate = request.EffectiveDate.Or(fallback: null) ?? DateOnly.FromDateTime(clock.UtcNow),
            FromStatus = employee.EmploymentStatus,
            ToStatus = "transferred",
            FromDepartmentId = employee.DepartmentId,
            ToDepartmentId = request.ToDepartmentId.Or(fallback: null) ?? employee.DepartmentId,
            FromPositionId = employee.PositionId,
            ToPositionId = request.ToPositionId.Or(fallback: null) ?? employee.PositionId,
            FromJobGradeId = employee.JobGradeId,
            ToJobGradeId = employee.JobGradeId,
            FromSalary = employee.BaseAnnualSalary,
            ToSalary = employee.BaseAnnualSalary,
            Reason = request.Reason.Or(fallback: null) ?? "Organizational reassignment",
        };
        employee.EmploymentStatus = entry.ToStatus;
        employee.DepartmentId = entry.ToDepartmentId;
        employee.PositionId = entry.ToPositionId;
        employee.TeamId = request.ToTeamId.Or(fallback: null) ?? employee.TeamId;
        employee.BusinessUnitId = request.ToBusinessUnitId.Or(fallback: null) ?? employee.BusinessUnitId;
        employee.CostCenterId = request.ToCostCenterId.Or(fallback: null) ?? employee.CostCenterId;
        employee.ManagerId = request.ToManagerId.Or(fallback: null) ?? employee.ManagerId;
        employees.Update(employee);
        await recorder.RecordAsync(employee, entry, "HR_EMPLOYEE_TRANSFERRED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeLifecycleEventDto>(entry);
    }
}
