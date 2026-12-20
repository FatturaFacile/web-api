// <copyright file="PrintDesignerPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PrintDesigner;
using FluentValidation;

namespace FatturaFacile.Api.PrintDesigner;

/// <summary>Reads the query strings and the bodies of the routes of the print designer module.</summary>
public static class PrintDesignerPayload
{
    /// <summary>Reads the filters of a list route.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static PrintTemplateFilter Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var reader = new QueryReader(query);
        return new PrintTemplateFilter(reader.ReadText("document_type"), reader.ReadText("page_size"), reader.ReadText("search"), reader.ReadText("page"), reader.ReadText("per_page"));
    }

    /// <summary>Reads the body of <see cref="SavePrintTemplateCommand"/>.</summary>
    /// <param name="id">The template to change, or <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePrintTemplateCommand> SaveAsync(Guid? id, JsonElement body, IValidator<SavePrintTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new SavePrintTemplateCommand(id, ReadTemplate(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ValidatePrintTemplateQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ValidatePrintTemplateQuery> ValidateAsync(JsonElement body, IValidator<ValidatePrintTemplateQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new ValidatePrintTemplateQuery(ReadTemplate(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PreviewPrintTemplateQuery"/>.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The request body, which may be missing.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewPrintTemplateQuery> PreviewAsync(Guid id, JsonElement? body, IValidator<PreviewPrintTemplateQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var source = body ?? default;
        var draft = reader.ReadStructure(source, "draft").Value is { ValueKind: JsonValueKind.Object } sent ? ReadDraft(reader, sent) : null;
        var input = new PrintPreviewInput(
            reader.ReadGuid(source, "document_id").Value,
            reader.ReadString(source, "language").Value,
            reader.ReadString(source, "format").Value,
            draft);
        return reader.EnsureTypesAsync(new PreviewPrintTemplateQuery(id, input), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RollbackPrintTemplateCommand"/>.</summary>
    /// <param name="id">The template.</param>
    /// <param name="versionNumber">The version to restore.</param>
    /// <param name="body">The request body, which may be missing.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RollbackPrintTemplateCommand> RollbackAsync(Guid id, int versionNumber, JsonElement? body, IValidator<RollbackPrintTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RollbackPrintTemplateCommand(id, versionNumber, reader.ReadString(body ?? default, "change_summary").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveLetterheadProfileCommand"/>; the IBANs are normalised before they are validated.</summary>
    /// <param name="id">The profile to change, or <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveLetterheadProfileCommand> LetterheadAsync(Guid? id, JsonElement body, IValidator<SaveLetterheadProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveLetterheadProfileCommand(
            id,
            reader.ReadString(body, "brand_name").Value,
            reader.ReadString(body, "logo_asset_path"),
            reader.ReadString(body, "secondary_logo_path"),
            reader.ReadStructure(body, "header_html_json"),
            reader.ReadStructure(body, "footer_html_json"),
            reader.ReadString(body, "primary_color_hex"),
            reader.ReadString(body, "accent_color_hex"),
            Iban(reader.ReadString(body, "iban_chf")),
            Iban(reader.ReadString(body, "iban_eur")),
            Iban(reader.ReadString(body, "qr_iban")),
            reader.ReadBoolean(body, "is_default"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<string?> Iban(Optional<string?> value) =>
        value.Value is { } text ? new Optional<string?>(Normalised(text)) : value;

    private static string? Normalised(string text)
    {
        var compact = new string([.. text.Where(c => !char.IsWhiteSpace(c))]).ToUpperInvariant();
        return compact.Length == 0 ? null : compact;
    }

    private static PrintTemplateInput ReadTemplate(JsonFieldReader reader, JsonElement body)
    {
        var zones = reader.ReadArray(body, "protected_zones").Select((item, index) => ReadZone(reader, item, index, string.Empty)).Value;
        return new PrintTemplateInput(
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadString(body, "document_type").Value,
            reader.ReadString(body, "page_size").Value,
            reader.ReadDecimal(body, "custom_width_mm").Value,
            reader.ReadDecimal(body, "custom_height_mm").Value,
            reader.ReadString(body, "orientation").Value,
            reader.ReadGuid(body, "letterhead_profile_id").Value,
            reader.ReadStructure(body, "layout_schema_json").Value,
            reader.ReadString(body, "css_print_styles").Value,
            reader.ReadBoolean(body, "is_default_for_tenant").Value,
            reader.ReadBoolean(body, "is_active").Value,
            reader.ReadString(body, "change_summary").Value,
            zones);
    }

    private static PrintPreviewDraftInput ReadDraft(JsonFieldReader reader, JsonElement draft)
    {
        var zones = reader.ReadArray(draft, "protected_zones", "draft.protected_zones").Select((item, index) => ReadZone(reader, item, index, "draft.")).Value;
        return new PrintPreviewDraftInput(
            reader.ReadStructure(draft, "layout_schema_json", "draft.layout_schema_json").Value,
            reader.ReadString(draft, "css_print_styles", "draft.css_print_styles").Value,
            reader.ReadString(draft, "page_size", "draft.page_size").Value,
            reader.ReadString(draft, "orientation", "draft.orientation").Value,
            reader.ReadDecimal(draft, "custom_width_mm", "draft.custom_width_mm").Value,
            reader.ReadDecimal(draft, "custom_height_mm", "draft.custom_height_mm").Value,
            zones);
    }

    private static PrintZoneInput ReadZone(JsonFieldReader reader, JsonElement item, int index, string root)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"{root}protected_zones.{index}.");
        return new PrintZoneInput(
            reader.ReadString(item, "zone_type", prefix + "zone_type").Value,
            reader.ReadBoolean(item, "perforation_scissors_line_enabled", prefix + "perforation_scissors_line_enabled").Value,
            reader.ReadString(item, "enforced_font_family", prefix + "enforced_font_family").Value,
            reader.ReadBoolean(item, "is_locked", prefix + "is_locked").Value);
    }
}
