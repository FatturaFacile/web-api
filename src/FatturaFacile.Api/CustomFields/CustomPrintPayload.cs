// <copyright file="CustomPrintPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CustomFields.Printing;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.CustomFields;

/// <summary>Reads the bodies of the print template requests.</summary>
public static class CustomPrintPayload
{
    /// <summary>Reads the body of a new template.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomPrintTemplateCommand> CreateAsync(
        JsonElement body,
        IValidator<CreateCustomPrintTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCustomPrintTemplateCommand(Template(reader, body, string.Empty));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCustomPrintTemplateCommand> UpdateAsync(
        Guid id,
        JsonElement body,
        IValidator<UpdateCustomPrintTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCustomPrintTemplateCommand(id, Template(reader, body, string.Empty));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an import.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportCustomPrintTemplateCommand> ImportAsync(
        JsonElement body,
        IValidator<ImportCustomPrintTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ImportCustomPrintTemplateCommand(
            reader.ReadStructure(body, "envelope").Value,
            reader.ReadString(body, "strategy").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewCustomPrintTemplateQuery> PreviewAsync(
        JsonElement body,
        IValidator<PreviewCustomPrintTemplateQuery> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var template = reader.ReadStructure(body, "template").Value;
        var query = new PreviewCustomPrintTemplateQuery(
            reader.ReadString(body, "document_type").Value,
            template is { } given ? Template(reader, given, "template.") : null,
            reader.ReadGuid(body, "template_id").Value,
            reader.ReadGuid(body, "document_id").Value,
            reader.ReadString(body, "locale").Value,
            reader.ReadString(body, "format").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a template choice; the field must be present, null clears the choice.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command and whether the field was sent.</returns>
    public static async Task<(AssignCustomDocumentTemplateCommand Command, bool Present)> AssignAsync(
        string documentType,
        Guid id,
        JsonElement body,
        IValidator<AssignCustomDocumentTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var template = reader.ReadGuid(body, "print_template_id");
        var command = new AssignCustomDocumentTemplateCommand(documentType, id, template.Value);
        return (await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), template.HasValue);
    }

    private static PrintTemplateInput Template(JsonFieldReader reader, JsonElement body, string prefix)
    {
        Optional<string?> Text(string name) => reader.ReadString(body, name, prefix + name);
        Optional<JsonElement?> Structure(string name) => reader.ReadStructure(body, name, prefix + name);
        return new PrintTemplateInput
        {
            DocumentType = Text("document_type"),
            Code = Text("code"),
            Name = Text("name"),
            Description = Text("description"),
            Language = Text("language"),
            Brand = Text("brand"),
            ProductLine = Text("product_line"),
            PageFormat = Text("page_format"),
            Orientation = Text("orientation"),
            Margins = Structure("margins"),
            Fonts = Structure("fonts"),
            Palette = Structure("palette"),
            Blocks = Structure("blocks"),
            CustomCss = Text("custom_css"),
            IsDefault = reader.ReadBoolean(body, "is_default", prefix + "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active", prefix + "is_active"),
        };
    }
}
