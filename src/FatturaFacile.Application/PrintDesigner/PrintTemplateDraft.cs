// <copyright file="PrintTemplateDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The content of a template, saved or not: what the validator checks and the preview renders.</summary>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="DocumentType">The kind of document.</param>
/// <param name="PageSize">The sheet format.</param>
/// <param name="CustomWidthMm">The width of a custom label.</param>
/// <param name="CustomHeightMm">The height of a custom label.</param>
/// <param name="Orientation">The orientation.</param>
/// <param name="LetterheadProfileId">The letterhead profile.</param>
/// <param name="Layout">The layout schema.</param>
/// <param name="Css">The print stylesheet.</param>
/// <param name="IsDefault">Whether the template becomes the default of its document type.</param>
/// <param name="IsActive">Whether the template is in use.</param>
/// <param name="ChangeSummary">What changed.</param>
/// <param name="Zones">The protected zones.</param>
public sealed record PrintTemplateDraft(
    string Name,
    string? Description,
    string DocumentType,
    string PageSize,
    decimal? CustomWidthMm,
    decimal? CustomHeightMm,
    string Orientation,
    Guid? LetterheadProfileId,
    JsonElement Layout,
    string? Css,
    bool IsDefault,
    bool IsActive,
    string? ChangeSummary,
    IReadOnlyList<PrintZoneSpec> Zones)
{
    /// <summary>Gets the sheet of the draft.</summary>
    public PrintPageGeometry Geometry => PrintPageGeometry.Of(PageSize, Orientation, (double?)CustomWidthMm, (double?)CustomHeightMm);

    /// <summary>Builds the draft of a validated request.</summary>
    /// <param name="input">The request content, already validated.</param>
    /// <returns>The draft.</returns>
    public static PrintTemplateDraft From(PrintTemplateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var zones = (input.ProtectedZones ?? [])
            .Select(zone => new PrintZoneSpec(
                zone.ZoneType!,
                zone.EnforcedFontFamily ?? PrintZoneTypes.DefaultFont,
                zone.PerforationScissorsLineEnabled ?? true,
                zone.IsLocked ?? true))
            .GroupBy(zone => zone.Type, StringComparer.Ordinal)
            .Select(group => group.Last())
            .ToList();
        return new PrintTemplateDraft(
            input.Name!,
            input.Description,
            input.DocumentType!,
            input.PageSize!,
            input.CustomWidthMm,
            input.CustomHeightMm,
            input.Orientation ?? PrintOrientations.Portrait,
            input.LetterheadProfileId,
            input.LayoutSchema!.Value,
            input.CssPrintStyles,
            input.IsDefaultForTenant ?? false,
            input.IsActive ?? true,
            input.ChangeSummary,
            zones);
    }

    /// <summary>Builds the draft of a stored template.</summary>
    /// <param name="state">The template with its zones.</param>
    /// <returns>The draft.</returns>
    public static PrintTemplateDraft FromTemplate(PrintTemplateState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        var template = state.Template;
        return new PrintTemplateDraft(
            template.Name,
            template.Description,
            template.DocumentType,
            template.PageSize,
            template.CustomWidthMm,
            template.CustomHeightMm,
            template.Orientation,
            template.LetterheadProfileId,
            PrintTemplateJson.Read(template.LayoutSchemaJson),
            template.CssPrintStyles,
            template.IsDefaultForTenant,
            template.IsActive,
            ChangeSummary: null,
            [.. state.Zones.Select(zone => new PrintZoneSpec(zone.ZoneType, zone.EnforcedFontFamily, zone.PerforationScissorsLineEnabled, zone.IsLocked))]);
    }
}
