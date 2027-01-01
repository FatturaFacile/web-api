// <copyright file="RtiCycleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A sanitation cycle.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="RtiSerializedUnitId">The rti serialized unit identifier.</param>
/// <param name="CycleType">The cycle type.</param>
/// <param name="Status">The status.</param>
/// <param name="PreviousHazardOrAllergen">The previous hazard or allergen.</param>
/// <param name="StartedAt">The started at.</param>
/// <param name="CompletedAt">The completed at.</param>
/// <param name="CertificateNumber">The certificate number.</param>
/// <param name="PerformedBy">The performed by.</param>
/// <param name="NextInspectionValidUntil">The next inspection valid until.</param>
/// <param name="Notes">The notes.</param>
public sealed record RtiCycleDto(
    Guid Id,
    Guid RtiSerializedUnitId,
    string CycleType,
    string Status,
    string? PreviousHazardOrAllergen,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    string? CertificateNumber,
    string? PerformedBy,
    DateOnly? NextInspectionValidUntil,
    string? Notes)
{
    /// <summary>The view of a cycle.</summary>
    /// <param name="c">The c.</param>
    /// <returns>The result.</returns>
    public static RtiCycleDto From(RtiSanitationCycle c)
    {
        ArgumentNullException.ThrowIfNull(c);
        return new(c.Id, c.UnitId, c.CycleType, c.Status, c.PreviousHazardOrAllergen, c.StartedAt, c.CompletedAt, c.CertificateNumber, c.PerformedBy, c.NextInspectionValidUntil, c.Notes);
    }
}
