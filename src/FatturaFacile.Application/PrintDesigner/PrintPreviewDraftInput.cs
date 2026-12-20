// <copyright file="PrintPreviewDraftInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The unsaved changes of the designer a preview is rendered with; a value that is not sent keeps the stored one.</summary>
/// <param name="LayoutSchema">The layout schema.</param>
/// <param name="CssPrintStyles">The print stylesheet; <see langword="null"/> keeps the stored one.</param>
/// <param name="PageSize">The sheet format.</param>
/// <param name="Orientation">The orientation.</param>
/// <param name="CustomWidthMm">The width of a custom label.</param>
/// <param name="CustomHeightMm">The height of a custom label.</param>
/// <param name="ProtectedZones">The protected zones.</param>
public sealed record PrintPreviewDraftInput(
    JsonElement? LayoutSchema,
    string? CssPrintStyles,
    string? PageSize,
    string? Orientation,
    decimal? CustomWidthMm,
    decimal? CustomHeightMm,
    IReadOnlyList<PrintZoneInput>? ProtectedZones);
