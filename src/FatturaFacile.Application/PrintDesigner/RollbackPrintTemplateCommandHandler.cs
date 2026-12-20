// <copyright file="RollbackPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.PrintDesigner;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="RollbackPrintTemplateCommand"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="validation">The template validation.</param>
/// <param name="writer">The template writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="texts">The texts.</param>
public sealed class RollbackPrintTemplateCommandHandler(
    PrintTemplateLoader loader,
    PrintTemplateValidation validation,
    PrintTemplateWriter writer,
    PrintTemplatePresenter presenter,
    PrintDesignerTexts texts)
    : IRequestHandler<RollbackPrintTemplateCommand, PrintTemplateDetailDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDetailDto> Handle(RollbackPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PrintTemplateDraft Restore(PrintTemplateDraft current, PrintDocumentTemplateVersion version)
    {
        var geometry = PrintTemplateJson.ReadOptional(version.GeometrySnapshotJson);
        var zones = PrintTemplateJson.ReadOptional(version.ProtectedZonesSnapshotJson) is { ValueKind: JsonValueKind.Array } stored
            ? [.. PrintLayoutJson.Objects(stored).Select(Zone)]
            : current.Zones;
        return current with
        {
            DocumentType = Text(geometry, "document_type") ?? current.DocumentType,
            PageSize = Text(geometry, "page_size") ?? current.PageSize,
            Orientation = Text(geometry, "orientation") ?? current.Orientation,
            CustomWidthMm = Dimension(geometry, "custom_width_mm"),
            CustomHeightMm = Dimension(geometry, "custom_height_mm"),
            Layout = PrintTemplateJson.Read(version.LayoutSchemaJson),
            Css = version.CssPrintStyles,
            Zones = zones,
        };
    }

    private static PrintZoneSpec Zone(JsonElement snapshot) => new(
        PrintLayoutJson.GetText(snapshot, "zone_type"),
        PrintLayoutJson.GetString(snapshot, "enforced_font_family") ?? PrintZoneTypes.DefaultFont,
        PrintLayoutJson.Get(snapshot, "perforation_scissors_line_enabled") is not { ValueKind: JsonValueKind.False },
        PrintLayoutJson.Get(snapshot, "is_locked") is not { ValueKind: JsonValueKind.False });

    private static string? Text(JsonElement? geometry, string name) => geometry is { } source ? PrintLayoutJson.GetString(source, name) : null;

    private static decimal? Dimension(JsonElement? geometry, string name) =>
        geometry is { } source && PrintLayoutJson.GetNumber(source, name) is { } number ? (decimal)number : null;

    private async Task<PrintTemplateDetailDto> HandleCoreAsync(RollbackPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await loader.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var state = await loader.StateAsync(template, cancellationToken).ConfigureAwait(false);
        var version = state.Versions.FirstOrDefault(candidate => candidate.VersionNumber == request.VersionNumber) ?? throw PrintDesignerErrors.VersionNotFound();
        var number = request.VersionNumber.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var summary = request.ChangeSummary ?? await texts.TextAsync(
            "printDesigner.message.rollbackSummary",
            $"Rollback to version {number}",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = number },
            cancellationToken).ConfigureAwait(false);
        var draft = Restore(PrintTemplateDraft.FromTemplate(state), version);
        await validation.AssertCompliantAsync(draft, cancellationToken).ConfigureAwait(false);
        var restored = await writer.PersistAsync(template, draft, summary, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(restored, bindingFields: null, cancellationToken).ConfigureAwait(false);
    }
}
