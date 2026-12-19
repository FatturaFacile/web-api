// <copyright file="PayrollInputWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Creates and changes the variable inputs of the payroll.</summary>
/// <param name="inputs">The inputs.</param>
/// <param name="employees">The employees.</param>
/// <param name="tenant">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayrollInputWriter(IRepository<PayrollTimeInput> inputs, PayrollEmployees employees, ITenantProvider tenant, IDateTimeProvider clock, IMapper mapper)
{
    /// <summary>Saves an input; a new input for a wage type, employee and month that already has one changes that one.</summary>
    /// <param name="existing">The input to change, none to create one.</param>
    /// <param name="fields">The fields of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The input.</returns>
    public Task<PayrollInputDto> SaveAsync(PayrollTimeInput? existing, PayrollInputFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return SaveCoreAsync(existing, fields, cancellationToken);
    }

    private async Task<PayrollInputDto> SaveCoreAsync(PayrollTimeInput? existing, PayrollInputFields fields, CancellationToken cancellationToken)
    {
        var employeeId = fields.EmployeeId.Value!.Value;
        var known = await employees.ByIdAsync([employeeId], cancellationToken).ConfigureAwait(false);
        if (!known.ContainsKey(employeeId))
        {
            throw PayrollErrors.EmployeeReferenceInvalid();
        }

        var code = fields.WageTypeCode.Value!.Trim();
        var now = clock.UtcNow;
        var year = fields.Year.Value ?? existing?.Year ?? now.Year;
        var month = fields.Month.Value ?? existing?.Month ?? now.Month;
        var sameKey = (await inputs.ListAsync(i => i.EmployeeId == employeeId && i.Year == year && i.Month == month && i.WageTypeCode == code, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(i => existing is null || i.Id != existing.Id);
        if (sameKey is not null && existing is not null)
        {
            throw PayrollErrors.InputDuplicate();
        }

        var row = existing ?? sameKey ?? new PayrollTimeInput();
        var isNew = existing is null && sameKey is null;
        row.EmployeeId = employeeId;
        row.WageTypeCode = code;
        row.Year = year;
        row.Month = month;
        if (fields.Quantity.HasValue)
        {
            row.Quantity = fields.Quantity.Value!.Value;
        }

        if (fields.Rate.HasValue)
        {
            row.Rate = fields.Rate.Value!.Value;
        }

        if (fields.Amount.HasValue)
        {
            row.Amount = fields.Amount.Value!.Value;
        }
        else if (fields.Quantity.HasValue || fields.Rate.HasValue || isNew)
        {
            row.Amount = decimal.Round(row.Quantity * row.Rate, 2, MidpointRounding.AwayFromZero);
        }

        if (fields.Note.HasValue)
        {
            row.Note = fields.Note.Value;
        }

        if (isNew)
        {
            row.AssignTenant(tenant.TenantId);
            await inputs.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            inputs.Update(row);
        }

        return mapper.Map<PayrollInputDto>(row);
    }
}
