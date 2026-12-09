// <copyright file="PpeInspectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// An inspection of an item.
/// </summary>
/// <param name="Id">The inspection.</param>
/// <param name="PpeId">The item.</param>
/// <param name="InspectionType">The kind.</param>
/// <param name="Outcome">The result.</param>
/// <param name="InspectedOn">The day.</param>
/// <param name="InspectorName">The inspector.</param>
/// <param name="InspectorLicenseNumber">The license number.</param>
/// <param name="Signature">The signature image.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Checklist">The checklist.</param>
/// <param name="NextDueDate">The next due date.</param>
public sealed record PpeInspectionDto(
    Guid Id,
    Guid PpeId,
    string InspectionType,
    string Outcome,
    DateOnly InspectedOn,
    string? InspectorName,
    string? InspectorLicenseNumber,
    string? Signature,
    string? Notes,
    IReadOnlyList<InspectionChecklistItem> Checklist,
    DateOnly? NextDueDate)
{
    /// <summary>Builds an inspection.</summary>
    /// <param name="log">The stored inspection.</param>
    /// <returns>The inspection.</returns>
    public static PpeInspectionDto From(PpeInspectionLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        return new PpeInspectionDto(
            log.Id,
            log.PpeAssetId,
            log.InspectionType,
            log.Outcome,
            log.InspectedOn,
            log.InspectorName,
            log.InspectorLicenseNumber,
            log.Signature,
            log.Notes,
            log.Checklist,
            log.NextDueDate);
    }
}
