// <copyright file="ShiftWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Places one shift by hand: creates it or moves it, with the values of its type.</summary>
/// <param name="shifts">The shifts.</param>
/// <param name="employees">The personnel records.</param>
/// <param name="types">The shift types.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ShiftWriter(IRepository<Shift> shifts, IRepository<HrEmployeeRecord> employees, IRepository<ShiftType> types, IUnitOfWork unitOfWork)
{
    /// <summary>Creates or moves a shift.</summary>
    /// <param name="shift">The shift, new or existing.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="creating">Whether the shift is new.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored shift.</returns>
    public Task<ShiftDto> SaveAsync(Shift shift, ShiftFields fields, bool creating, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shift);
        ArgumentNullException.ThrowIfNull(fields);
        return SaveCoreAsync(shift, fields, creating, cancellationToken);
    }

    private async Task<ShiftDto> SaveCoreAsync(Shift shift, ShiftFields fields, bool creating, CancellationToken cancellationToken)
    {
        var typeId = fields.ShiftTypeId.Value!.Value;
        var employeeId = fields.EmployeeId.Value!.Value;
        var day = fields.WorkDate.Value!.Value;
        var type = await types.GetByIdAsync(typeId, cancellationToken).ConfigureAwait(false) ?? throw ShiftErrors.ShiftTypeNotFound();
        var employee = await employees.GetByIdAsync(employeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        var id = shift.Id;
        if (await shifts.AnyAsync(x => x.EmployeeId == employeeId && x.WorkDate == day && x.ShiftTypeId == typeId && x.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw ShiftErrors.ShiftExists();
        }

        _ = ShiftPlacer.Fill(shift, employee, type, day, ShiftSources.Manual, fields.Note.Or(fallback: null));
        if (creating)
        {
            await shifts.AddAsync(shift, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            shifts.Update(shift);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftViews.ShiftOf(shift);
    }
}
