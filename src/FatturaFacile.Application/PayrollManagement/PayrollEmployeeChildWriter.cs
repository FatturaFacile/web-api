// <copyright file="PayrollEmployeeChildWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Writes the fields of a request to the child of an employee.</summary>
/// <param name="children">The children.</param>
/// <param name="employees">The employees.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayrollEmployeeChildWriter(IRepository<PayrollEmployeeChild> children, PayrollEmployees employees, ITenantProvider tenant, IMapper mapper)
{
    /// <summary>Saves a child.</summary>
    /// <param name="existing">The child to change, none to create one.</param>
    /// <param name="fields">The fields of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The child.</returns>
    public Task<PayrollEmployeeChildDto> SaveAsync(PayrollEmployeeChild? existing, PayrollEmployeeChildFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return SaveCoreAsync(existing, fields, cancellationToken);
    }

    private async Task<PayrollEmployeeChildDto> SaveCoreAsync(PayrollEmployeeChild? existing, PayrollEmployeeChildFields fields, CancellationToken cancellationToken)
    {
        var employeeId = fields.EmployeeId.Value!.Value;
        var known = await employees.ByIdAsync([employeeId], cancellationToken).ConfigureAwait(false);
        if (!known.ContainsKey(employeeId))
        {
            throw PayrollErrors.EmployeeReferenceInvalid();
        }

        var row = existing ?? new PayrollEmployeeChild();
        row.EmployeeId = employeeId;
        row.FirstName = fields.FirstName.Value!;
        row.DateOfBirth = fields.DateOfBirth.Value!.Value;
        if (fields.LastName.HasValue)
        {
            row.LastName = fields.LastName.Value;
        }

        if (fields.InEducation.HasValue)
        {
            row.InEducation = fields.InEducation.Value ?? false;
        }

        if (fields.EducationEndDate.HasValue)
        {
            row.EducationEndDate = fields.EducationEndDate.Value;
        }

        if (fields.AllowanceEligible.HasValue)
        {
            row.AllowanceEligible = fields.AllowanceEligible.Value ?? true;
        }

        if (existing is null)
        {
            row.AssignTenant(tenant.TenantId);
            await children.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            children.Update(row);
        }

        return mapper.Map<PayrollEmployeeChildDto>(row);
    }
}
