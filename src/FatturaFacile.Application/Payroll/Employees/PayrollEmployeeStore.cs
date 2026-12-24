// <copyright file="PayrollEmployeeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payroll.Employees;

/// <summary>
/// <see cref="IPayrollEmployeeStore"/> over the consolidated employee records.
/// </summary>
/// <param name="employees">The employees.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="contracts">The employment contracts.</param>
/// <param name="components">The salary components of the contracts.</param>
/// <param name="absences">The payroll absences.</param>
/// <param name="children">The children.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="tenant">The active company.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per record the payroll view is composed of.")]
public sealed class PayrollEmployeeStore(
    IRepository<Employee> employees,
    IRepository<PayrollEmployeeProfile> profiles,
    IRepository<EmploymentContract> contracts,
    IRepository<ContractSalaryComponent> components,
    IRepository<PayrollAbsence> absences,
    IRepository<PayrollEmployeeChild> children,
    IUnitOfWork unitOfWork,
    ICurrentTenantService tenant) : IPayrollEmployeeStore
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PayrollEmployee>> ListAsync(CancellationToken cancellationToken = default)
    {
        var all = await employees.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var profileByEmployee = (await profiles.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .ToLookup(static p => p.EmployeeId);
        var contractsByEmployee = (await contracts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .ToLookup(static c => c.EmployeeId);
        var componentsByContract = (await components.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .ToLookup(static c => c.ContractId);

        return
        [
            .. all.Select(employee =>
            {
                var contract = PayrollEmployeeMapper.ContractInForce(contractsByEmployee[employee.Id]);
                return PayrollEmployeeMapper.Compose(
                    employee,
                    profileByEmployee[employee.Id].FirstOrDefault(),
                    contract,
                    contract is null ? [] : [.. componentsByContract[contract.Id]]);
            }),
        ];
    }

    /// <inheritdoc/>
    public async Task<PayrollEmployee?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await employees.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);

        if (employee is null)
        {
            return null;
        }

        var profile = (await profiles.ListAsync(p => p.EmployeeId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var contract = PayrollEmployeeMapper.ContractInForce(await contracts.ListAsync(c => c.EmployeeId == id, cancellationToken).ConfigureAwait(false));
        var lines = contract is null
            ? []
            : await components.ListAsync(c => c.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);

        return PayrollEmployeeMapper.Compose(employee, profile, contract, lines);
    }

    /// <inheritdoc/>
    public Task<Guid> SaveAsync(PayrollEmployee record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        return SaveCoreAsync(record, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await employees.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);

        if (employee is null)
        {
            return false;
        }

        employees.Remove(employee);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PayrollAbsenceRecord>> ListAbsencesAsync(CancellationToken cancellationToken = default) =>
    [
        .. (await absences.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(static a => new PayrollAbsenceRecord
        {
            Id = a.Id,
            TenantId = a.TenantId ?? Guid.Empty,
            EmployeeId = a.EmployeeId,
            AbsenceType = PayrollAbsenceCodes.FromStored(a.AbsenceType),
            StartDate = a.StartDate.ToDateTime(TimeOnly.MinValue),
            EndDate = a.EndDate.ToDateTime(TimeOnly.MinValue),
            Percent = a.Percent,
            Note = a.Note,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt,
        }),
    ];

    /// <inheritdoc/>
    public Task<Guid> SaveAbsenceAsync(PayrollAbsenceRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        return SaveRowAsync(
            absences,
            record.Id,
            () => new PayrollAbsence(),
            row =>
            {
                row.EmployeeId = record.EmployeeId;
                row.AbsenceType = PayrollAbsenceCodes.ToStored(record.AbsenceType);
                row.StartDate = DateOnly.FromDateTime(record.StartDate);
                row.EndDate = DateOnly.FromDateTime(record.EndDate);
                row.Percent = record.Percent;
                row.Note = record.Note;
                row.AssignTenant(tenant.TenantId);
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteAbsenceAsync(Guid id, CancellationToken cancellationToken = default) =>
        DeleteRowAsync(absences, id, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PayrollChildRecord>> ListChildrenAsync(CancellationToken cancellationToken = default) =>
    [
        .. (await children.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(static c => new PayrollChildRecord
        {
            Id = c.Id,
            TenantId = c.TenantId ?? Guid.Empty,
            EmployeeId = c.EmployeeId,
            FirstName = c.FirstName,
            LastName = c.LastName ?? string.Empty,
            DateOfBirth = c.DateOfBirth.ToDateTime(TimeOnly.MinValue),
            InEducation = c.InEducation,
            EducationEndDate = c.EducationEndDate?.ToDateTime(TimeOnly.MinValue),
            AllowanceEligible = c.AllowanceEligible,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt,
        }),
    ];

    /// <inheritdoc/>
    public Task<Guid> SaveChildAsync(PayrollChildRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        return SaveRowAsync(
            children,
            record.Id,
            () => new PayrollEmployeeChild(),
            row =>
            {
                row.EmployeeId = record.EmployeeId;
                row.FirstName = record.FirstName;
                row.LastName = record.LastName;
                row.DateOfBirth = DateOnly.FromDateTime(record.DateOfBirth);
                row.InEducation = record.InEducation;
                row.EducationEndDate = record.EducationEndDate is { } end ? DateOnly.FromDateTime(end) : null;
                row.AllowanceEligible = record.AllowanceEligible;
                row.AssignTenant(tenant.TenantId);
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteChildAsync(Guid id, CancellationToken cancellationToken = default) =>
        DeleteRowAsync(children, id, cancellationToken);

    private async Task<Guid> SaveRowAsync<TRow>(IRepository<TRow> repository, Guid id, Func<TRow> create, Action<TRow> apply, CancellationToken cancellationToken)
        where TRow : Domain.Primitives.BaseEnterpriseEntity
    {
        var existing = id == Guid.Empty ? null : await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        var row = existing ?? create();
        apply(row);

        if (existing is null)
        {
            await repository.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.Id;
    }

    private async Task<bool> DeleteRowAsync<TRow>(IRepository<TRow> repository, Guid id, CancellationToken cancellationToken)
        where TRow : Domain.Primitives.BaseEnterpriseEntity
    {
        var row = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);

        if (row is null)
        {
            return false;
        }

        repository.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<Guid> SaveCoreAsync(PayrollEmployee record, CancellationToken cancellationToken)
    {
        var employee = record.Id == Guid.Empty ? null : await employees.GetByIdAsync(record.Id, cancellationToken).ConfigureAwait(false);
        var isNew = employee is null;
        employee ??= new Employee();
        PayrollEmployeeMapper.Apply(record, employee);
        employee.AssignTenant(tenant.TenantId);

        if (isNew)
        {
            await employees.AddAsync(employee, cancellationToken).ConfigureAwait(false);
        }

        var employeeId = employee.Id;
        var profile = isNew
            ? null
            : (await profiles.ListAsync(p => p.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

        if (profile is null)
        {
            profile = new PayrollEmployeeProfile { EmployeeId = employeeId };
            profile.AssignTenant(tenant.TenantId);
            PayrollEmployeeMapper.Apply(record, profile);
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            PayrollEmployeeMapper.Apply(record, profile);
            profiles.Update(profile);
        }

        var contract = isNew
            ? null
            : PayrollEmployeeMapper.ContractInForce(await contracts.ListAsync(c => c.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false));

        if (contract is null)
        {
            contract = new EmploymentContract
            {
                EmployeeId = employeeId,
                ContractNumber = $"PAY-{employeeId:N}",
                StartDate = DateOnly.FromDateTime(record.HireDate),
            };
            contract.AssignTenant(tenant.TenantId);
            PayrollEmployeeMapper.Apply(record, contract);
            await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            PayrollEmployeeMapper.Apply(record, contract);
            contracts.Update(contract);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return employeeId;
    }
}
