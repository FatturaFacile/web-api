// <copyright file="PrintTemplateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The content of a template as the designer sends it to be saved or validated.</summary>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="DocumentType">The kind of document.</param>
/// <param name="PageSize">The sheet format.</param>
/// <param name="CustomWidthMm">The width of a custom label in millimetres.</param>
/// <param name="CustomHeightMm">The height of a custom label in millimetres.</param>
/// <param name="Orientation">The orientation; defaults to portrait.</param>
/// <param name="LetterheadProfileId">The letterhead profile.</param>
/// <param name="LayoutSchema">The layout schema.</param>
/// <param name="CssPrintStyles">The print stylesheet.</param>
/// <param name="IsDefaultForTenant">Whether the template becomes the default of its document type.</param>
/// <param name="IsActive">Whether the template is in use; defaults to true.</param>
/// <param name="ChangeSummary">What changed.</param>
/// <param name="ProtectedZones">The protected zones.</param>
public sealed record PrintTemplateInput(
    string? Name,
    string? Description,
    string? DocumentType,
    string? PageSize,
    decimal? CustomWidthMm,
    decimal? CustomHeightMm,
    string? Orientation,
    Guid? LetterheadProfileId,
    JsonElement? LayoutSchema,
    string? CssPrintStyles,
    bool? IsDefaultForTenant,
    bool? IsActive,
    string? ChangeSummary,
    IReadOnlyList<PrintZoneInput>? ProtectedZones);
