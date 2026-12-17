// <copyright file="CreateContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Handles <see cref="CreateContractCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="components">The salary components.</param>
/// <param name="access">The contract access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractCommandHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, IRepository<ContractSalaryComponent> components, ContractAccess access, IUnitOfWork unitOfWork) : IRequestHandler<CreateContractCommand, EmploymentContractDto>
{
    /// <inheritdoc/>
    public Task<EmploymentContractDto> Handle(CreateContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task SupersedeAsync(EmploymentContract previous, EmploymentContract next, CancellationToken cancellationToken)
    {
        var lastDay = next.StartDate.AddDays(-1);
        previous.IsActive = false;
        previous.Status = "amended";
        previous.EndDate = previous.EndDate < next.StartDate ? previous.EndDate : lastDay;
        previous.SupersededByContractId = next.Id;
        contracts.Update(previous);
        var previousId = previous.Id;
        var start = next.StartDate;
        foreach (var component in await components.ListAsync(x => x.ContractId == previousId && (x.ValidTo == null || x.ValidTo >= start), cancellationToken).ConfigureAwait(false))
        {
            component.ValidTo = lastDay;
            components.Update(component);
        }
    }

    private async Task<EmploymentContractDto> HandleCoreAsync(CreateContractCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (EmploymentStatuses.Departed.Contains(employee.EmploymentStatus, StringComparer.Ordinal))
        {
            throw HrErrors.EmployeeDeparted(employee.EmploymentStatus);
        }

        var start = request.StartDate.Value!.Value;
        var number = request.ContractNumber.Or(fallback: null) ?? string.Create(CultureInfo.InvariantCulture, $"CTR-{employee.EmployeeNumber}-{start:yyyyMMdd}");
        var employeeId = employee.Id;
        var active = await contracts.ListAsync(x => x.EmployeeId == employeeId && x.IsActive, cancellationToken).ConfigureAwait(false);
        if (active.Any(x => x.StartDate >= start))
        {
            throw HrErrors.ContractStartNotAfter(active.Max(x => x.StartDate));
        }

        if (await contracts.AnyAsync(x => x.ContractNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.ContractNumberExists();
        }

        var salary = request.BaseAnnualSalary.Value!.Value;
        var fte = request.FtePercentage.Or(fallback: null) ?? 100m;
        var contract = new EmploymentContract
        {
            EmployeeId = employeeId,
            ContractNumber = number,
            ContractType = request.ContractType.Value!,
            JobGradeId = request.JobGradeId.Or(fallback: null),
            StartDate = start,
            WeeklyHours = request.WeeklyHours.Value!.Value,
            FtePercentage = fte,
            BaseAnnualSalary = salary,
            HourlyRate = request.HourlyRate.Or(fallback: null) ?? 0m,
            LoadedHourlyCost = request.LoadedHourlyCost.Or(fallback: null) ?? 0m,
            Currency = request.Currency.Or(fallback: null) ?? employee.Currency,
        };
        ContractChanges.Apply(contract, request);
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        foreach (var previous in active)
        {
            await SupersedeAsync(previous, contract, cancellationToken).ConfigureAwait(false);
        }

        foreach (var fields in request.SalaryComponents)
        {
            var component = new ContractSalaryComponent { ContractId = contract.Id, ValidFrom = start };
            ContractChanges.Apply(component, fields);
            await components.AddAsync(component, cancellationToken).ConfigureAwait(false);
        }

        employee.BaseAnnualSalary = salary;
        employee.FteRatio = HrPay.Round(fte / 100m);
        employee.EmploymentType = request.EmploymentType.Or(fallback: null) ?? employee.EmploymentType;
        employee.JobGradeId = contract.JobGradeId ?? employee.JobGradeId;
        employees.Update(employee);
        await access.AppendAsync("HR_CONTRACT_CREATED", nameof(EmploymentContract), contract.Id, contract.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await access.ViewAsync([contract], cancellationToken).ConfigureAwait(false))[0];
    }
}
