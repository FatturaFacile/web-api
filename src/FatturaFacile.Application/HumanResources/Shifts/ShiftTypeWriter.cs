// <copyright file="ShiftTypeWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Applies the values of a shift type, checks the code against the types of the company and saves.</summary>
/// <param name="types">The shift types.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ShiftTypeWriter(IRepository<ShiftType> types, IUnitOfWork unitOfWork)
{
    /// <summary>Stores a new or changed shift type.</summary>
    /// <param name="type">The shift type.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="creating">Whether the type is new.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored type.</returns>
    public Task<ShiftTypeDto> SaveAsync(ShiftType type, ShiftTypeFields fields, bool creating, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(fields);
        return SaveCoreAsync(type, fields, creating, cancellationToken);
    }

    private static void Apply(ShiftType type, ShiftTypeFields fields)
    {
        type.Code = fields.Code.Or(fallback: null)?.Trim() ?? type.Code;
        type.Name = fields.Name.Or(fallback: null)?.Trim() ?? type.Name;
        type.Category = fields.Category.Or(fallback: null) ?? type.Category;
        type.StartTime = fields.StartTime.HasValue ? ShiftValidation.ParseClock(fields.StartTime.Value) : type.StartTime;
        type.EndTime = fields.EndTime.HasValue ? ShiftValidation.ParseClock(fields.EndTime.Value) : type.EndTime;
        type.BreakMinutes = fields.BreakMinutes.Or(fallback: null) ?? type.BreakMinutes;
        type.IsPaidAbsence = fields.IsPaidAbsence.Or(fallback: null) ?? type.IsPaidAbsence;
        type.Color = fields.Color.Or(type.Color);
        type.IsActive = fields.IsActive.Or(fallback: null) ?? type.IsActive;
    }

    private async Task<ShiftTypeDto> SaveCoreAsync(ShiftType type, ShiftTypeFields fields, bool creating, CancellationToken cancellationToken)
    {
        Apply(type, fields);
        var (id, code) = (type.Id, type.Code);
        if (await types.AnyAsync(x => x.Code == code && x.Id != id && x.TenantId != null, cancellationToken).ConfigureAwait(false))
        {
            throw ShiftErrors.ShiftTypeCodeExists();
        }

        if (creating)
        {
            await types.AddAsync(type, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            types.Update(type);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftViews.TypeOf(type);
    }
}
