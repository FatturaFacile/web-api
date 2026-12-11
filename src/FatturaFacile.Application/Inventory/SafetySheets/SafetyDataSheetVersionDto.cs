// <copyright file="SafetyDataSheetVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// A revision of a safety data sheet (the legacy "SafetyDataSheetVersion" model; the storage location is not exposed).
/// </summary>
/// <param name="Id">The revision.</param>
/// <param name="SafetyDataSheetId">The sheet.</param>
/// <param name="VersionNumber">The revision number.</param>
/// <param name="RevisionDate">The revision date written on the sheet.</param>
/// <param name="HazardClasses">The hazard classes as written on the sheet.</param>
/// <param name="SignalWord">The signal word.</param>
/// <param name="Notes">The notes.</param>
/// <param name="OriginalName">The name of the uploaded file.</param>
/// <param name="MimeType">The MIME type of the file.</param>
/// <param name="Size">The size of the file in bytes.</param>
/// <param name="CreatedBy">The user that uploaded the revision.</param>
/// <param name="CreatedAt">When the revision was uploaded.</param>
/// <param name="UpdatedAt">When the revision was last changed.</param>
public sealed record SafetyDataSheetVersionDto(
    Guid Id,
    Guid SafetyDataSheetId,
    int VersionNumber,
    DateOnly RevisionDate,
    IReadOnlyList<string> HazardClasses,
    string? SignalWord,
    string? Notes,
    string OriginalName,
    string MimeType,
    long Size,
    Guid? CreatedBy,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Maps a revision.
    /// </summary>
    /// <param name="version">The revision.</param>
    /// <returns>The DTO.</returns>
    public static SafetyDataSheetVersionDto From(SafetyDataSheetVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        return new SafetyDataSheetVersionDto(
            version.Id,
            version.SafetyDataSheetId,
            version.VersionNumber,
            version.RevisionDate,
            version.HazardClasses,
            version.SignalWord,
            version.Notes,
            version.OriginalName,
            version.MimeType,
            version.Size,
            version.CreatedBy,
            version.CreatedAt,
            version.UpdatedAt);
    }
}
