// <copyright file="RecordAmendmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Contracts;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Handles <see cref="RecordAmendmentCommand"/>.</summary>
/// <param name="employees">The employees dependency.</param>
/// <param name="contracts">The contracts dependency.</param>
/// <param name="succession">The succession dependency.</param>
/// <param name="views">The views dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class RecordAmendmentCommandHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, ContractSuccession succession, ContractAccess views, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork) : IRequestHandler<RecordAmendmentCommand, EmploymentContractDto>
{
    /// <inheritdoc/>
    public Task<EmploymentContractDto> Handle(RecordAmendmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Snapshot(EmploymentContract contract) => JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["contract_number"] = contract.ContractNumber,
        ["contract_type"] = contract.ContractType,
        ["start_date"] = contract.StartDate,
        ["weekly_hours"] = contract.WeeklyHours,
        ["fte_percentage"] = contract.FtePercentage,
        ["base_annual_salary"] = contract.BaseAnnualSalary,
        ["monthly_gross_salary"] = contract.MonthlyGrossSalary,
        ["currency"] = contract.Currency,
        ["work_location"] = contract.WorkLocation,
        ["ch_quellensteuer_tariff_code"] = contract.ChQuellensteuerTariffCode,
        ["it_ccnl_name"] = contract.CollectiveAgreement,
        ["it_ccnl_level"] = contract.LevelCode,
    });

    private async Task<EmploymentContractDto> HandleCoreAsync(RecordAmendmentCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        if (EmploymentStatuses.Departed.Contains(employee.EmploymentStatus, StringComparer.Ordinal))
        {
            throw HrErrors.EmployeeDeparted(employee.EmploymentStatus);
        }

        var start = request.EffectiveDate.Or(fallback: null) ?? access.Today;
        var employeeId = employee.Id;
        var active = await contracts.ListAsync(x => x.EmployeeId == employeeId && x.IsActive, cancellationToken).ConfigureAwait(false);
        if (active.Any(x => x.StartDate >= start))
        {
            throw HrErrors.ContractStartNotAfter(active.Max(x => x.StartDate));
        }

        var previous = active.MaxBy(x => x.StartDate);
        var contract = AmendedContract.From(request, employee, previous, start);
        var number = contract.ContractNumber;
        if (await contracts.AnyAsync(x => x.ContractNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.ContractNumberExists();
        }

        var before = previous is null ? null : Snapshot(previous);
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        foreach (var item in active)
        {
            await succession.SupersedeAsync(item, contract, cancellationToken).ConfigureAwait(false);
        }

        employee.BaseAnnualSalary = contract.BaseAnnualSalary;
        employee.FteRatio = HrPay.Round(contract.FtePercentage / 100m);
        employees.Update(employee);
        var entry = new DossierHistoryEntry
        {
            EmployeeId = employeeId,
            ContractId = contract.Id,
            ChangeType = request.ChangeType.Or(fallback: null) ?? "salary_amendment",
            EffectiveDate = start,
            PreviousSnapshot = before,
            NewSnapshot = Snapshot(contract),
            Reason = request.Reason.Or(fallback: null) ?? "Contract amendment",
        };
        await recorder.RecordAsync(entry, "HR_CONTRACT_AMENDED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.ViewAsync([contract], cancellationToken).ConfigureAwait(false))[0];
    }
}
