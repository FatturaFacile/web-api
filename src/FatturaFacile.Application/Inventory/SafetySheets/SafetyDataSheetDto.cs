// <copyright file="SafetyDataSheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// A safety data sheet of a product in one language with its current revision (the legacy "SafetyDataSheet" model).
/// </summary>
/// <param name="Id">The sheet.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Language">The language code.</param>
/// <param name="Title">The title.</param>
/// <param name="CurrentVersionId">The identifier of the current revision, if a file was uploaded.</param>
/// <param name="CurrentVersion">The current revision, if a file was uploaded.</param>
/// <param name="CreatedAt">When the sheet was created.</param>
/// <param name="UpdatedAt">When the sheet was last changed.</param>
public sealed record SafetyDataSheetDto(
    Guid Id,
    Guid ProductId,
    string Language,
    string Title,
    Guid? CurrentVersionId,
    SafetyDataSheetVersionDto? CurrentVersion,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Maps a sheet.
    /// </summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="current">The current revision, if any.</param>
    /// <returns>The DTO.</returns>
    public static SafetyDataSheetDto From(SafetyDataSheet sheet, SafetyDataSheetVersion? current)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        return new SafetyDataSheetDto(
            sheet.Id,
            sheet.ProductId,
            sheet.Language,
            sheet.Title,
            sheet.CurrentVersionId,
            current is null ? null : SafetyDataSheetVersionDto.From(current),
            sheet.CreatedAt,
            sheet.UpdatedAt);
    }
}
