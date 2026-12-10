// <copyright file="ShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// A planned shift of an employee.
/// </summary>
/// <param name="Id">The shift.</param>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The employee.</param>
/// <param name="WorkSiteId">The work site.</param>
/// <param name="StartsAt">When the shift starts.</param>
/// <param name="EndsAt">When the shift ends.</param>
/// <param name="ShiftType">The kind of the shift.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">When the shift was created.</param>
/// <param name="UpdatedAt">When the shift was last changed.</param>
/// <param name="WorkSite">The id and the name of the work site.</param>
public sealed record ShiftDto(
    Guid Id,
    Guid? TenantId,
    Guid UserId,
    Guid? WorkSiteId,
    DateTime StartsAt,
    DateTime EndsAt,
    string ShiftType,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    ShiftWorkSiteDto? WorkSite)
{
    /// <summary>Builds the answer from a shift.</summary>
    /// <param name="shift">The shift.</param>
    /// <param name="site">The work site of the shift, when it has one.</param>
    /// <returns>The answer.</returns>
    public static ShiftDto From(EmployeeShift shift, WorkSite? site)
    {
        ArgumentNullException.ThrowIfNull(shift);
        return new ShiftDto(
            shift.Id,
            shift.TenantId,
            shift.UserId,
            shift.WorkSiteId,
            shift.StartsAt,
            shift.EndsAt,
            shift.ShiftType,
            shift.Notes,
            shift.CreatedAt,
            shift.UpdatedAt,
            site is null ? null : new ShiftWorkSiteDto(site.Id, site.Name));
    }
}
