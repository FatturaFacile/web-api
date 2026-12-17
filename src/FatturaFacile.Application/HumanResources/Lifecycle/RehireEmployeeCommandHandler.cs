// <copyright file="RehireEmployeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Handles <see cref="RehireEmployeeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="recorder">The lifecycle recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RehireEmployeeCommandHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, EmployeeLifecycleRecorder recorder, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<RehireEmployeeCommand, EmployeeDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(RehireEmployeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDto> HandleCoreAsync(RehireEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (!string.Equals(employee.EmploymentStatus, EmploymentStatuses.Terminated, StringComparison.Ordinal))
        {
            throw HrErrors.EmployeeNotTerminated();
        }

        var date = request.RehireDate.Or(fallback: null) ?? DateOnly.FromDateTime(clock.UtcNow);
        var salary = request.NewBaseAnnualSalary.Or(fallback: null) ?? employee.BaseAnnualSalary;
        var entry = new EmployeeLifecycleEvent
        {
            EventType = "rehire",
            EffectiveDate = date,
            FromStatus = employee.EmploymentStatus,
            ToStatus = EmploymentStatuses.Active,
            FromSalary = 0m,
            ToSalary = salary,
            Reason = "Employee Rehired",
        };
        employee.EmploymentStatus = EmploymentStatuses.Active;
        employee.RehireDate = date;
        employee.TerminationDate = null;
        employee.TerminationReason = null;
        employee.BaseAnnualSalary = salary;
        employee.HourlyCostRate = HrPay.LoadedHourlyCost(salary);
        employees.Update(employee);
        await contracts.AddAsync(
            new EmploymentContract
            {
                EmployeeId = employee.Id,
                ContractNumber = "CTR-REHIRE-" + RandomNumberGenerator.GetString("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", 6),
                JobTitle = "Rehired Specialist",
                JobGradeId = employee.JobGradeId,
                StartDate = date,
                BaseAnnualSalary = salary,
                HourlyRate = HrPay.HourlyRate(salary),
                LoadedHourlyCost = employee.HourlyCostRate,
                Currency = employee.Currency,
            },
            cancellationToken).ConfigureAwait(false);
        await recorder.RecordAsync(employee, entry, "HR_EMPLOYEE_REHIRED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
