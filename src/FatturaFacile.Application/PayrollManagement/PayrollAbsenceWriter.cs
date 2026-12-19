// <copyright file="PayrollAbsenceWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Writes the fields of a request to an absence.</summary>
/// <param name="absences">The absences.</param>
/// <param name="employees">The employees.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayrollAbsenceWriter(IRepository<PayrollAbsence> absences, PayrollEmployees employees, ITenantProvider tenant, IMapper mapper)
{
    private const decimal WholeTime = 100m;

    /// <summary>Saves an absence.</summary>
    /// <param name="existing">The absence to change, none to create one.</param>
    /// <param name="fields">The fields of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The absence.</returns>
    public Task<PayrollAbsenceDto> SaveAsync(PayrollAbsence? existing, PayrollAbsenceFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return SaveCoreAsync(existing, fields, cancellationToken);
    }

    private async Task<PayrollAbsenceDto> SaveCoreAsync(PayrollAbsence? existing, PayrollAbsenceFields fields, CancellationToken cancellationToken)
    {
        var employeeId = fields.EmployeeId.Value!.Value;
        var known = await employees.ByIdAsync([employeeId], cancellationToken).ConfigureAwait(false);
        if (!known.ContainsKey(employeeId))
        {
            throw PayrollErrors.EmployeeReferenceInvalid();
        }

        var row = existing ?? new PayrollAbsence();
        row.EmployeeId = employeeId;
        row.AbsenceType = fields.AbsenceType.Value!;
        row.StartDate = fields.StartDate.Value!.Value;
        row.EndDate = fields.EndDate.Value!.Value;
        if (fields.Percent.HasValue)
        {
            row.Percent = fields.Percent.Value ?? WholeTime;
        }
        else if (existing is null)
        {
            row.Percent = WholeTime;
        }

        if (fields.Note.HasValue)
        {
            row.Note = fields.Note.Value;
        }

        if (existing is null)
        {
            row.AssignTenant(tenant.TenantId);
            await absences.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            absences.Update(row);
        }

        return mapper.Map<PayrollAbsenceDto>(row);
    }
}
