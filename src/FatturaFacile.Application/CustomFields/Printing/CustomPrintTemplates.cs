// <copyright file="CustomPrintTemplates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The reads and changes of the print templates shared by the handlers.</summary>
/// <param name="templates">The templates of the company and the system ones.</param>
/// <param name="store">The codes in use.</param>
/// <param name="texts">The localized texts.</param>
/// <param name="translator">The translator.</param>
/// <param name="tenantProvider">The current company.</param>
public sealed class CustomPrintTemplates(
    IRepository<CustomPrintTemplate> templates,
    ICustomPrintTemplateStore store,
    CustomFieldTexts texts,
    ITranslator translator,
    ITenantProvider tenantProvider)
{
    /// <summary>Copies the sent fields onto a template; the document type and the code never change.</summary>
    /// <param name="template">The template.</param>
    /// <param name="input">The valid fields.</param>
    public static void Apply(CustomPrintTemplate template, PrintTemplateInput input)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(input);
        template.Name = input.Name.Value ?? template.Name;
        template.Description = input.Description.HasValue ? input.Description.Value : template.Description;
        template.Language = input.Language.HasValue ? input.Language.Value : template.Language;
        template.Brand = input.Brand.HasValue ? input.Brand.Value : template.Brand;
        template.ProductLine = input.ProductLine.HasValue ? input.ProductLine.Value : template.ProductLine;
        template.PageFormat = input.PageFormat.Value ?? template.PageFormat;
        template.Orientation = input.Orientation.Value ?? template.Orientation;
        template.MarginsJson = Json(input.Margins, template.MarginsJson);
        template.FontsJson = Json(input.Fonts, template.FontsJson);
        template.PaletteJson = Json(input.Palette, template.PaletteJson);
        template.BlocksJson = input.Blocks.Value is { } blocks ? blocks.GetRawText() : template.BlocksJson;
        template.CustomCss = input.CustomCss.HasValue ? input.CustomCss.Value : template.CustomCss;
        template.IsDefault = input.IsDefault.Value ?? template.IsDefault;
        template.IsActive = input.IsActive.Value ?? template.IsActive;
    }

    /// <summary>Gets the blocks a document type cannot hold.</summary>
    /// <param name="blocks">The blocks.</param>
    /// <param name="documentType">The document type.</param>
    /// <returns>The position and type of each.</returns>
    public static IEnumerable<(int Index, string Type)> DisallowedBlocks(JsonElement blocks, string documentType)
    {
        var length = blocks.ValueKind == JsonValueKind.Array ? blocks.GetArrayLength() : 0;
        for (var index = 0; index < length; index++)
        {
            var type = PrintJson.Text(blocks[index], "type");
            if (CustomFieldCatalogs.Blocks.TryGetValue(type, out var block) && !block.Documents.Contains(documentType, StringComparer.Ordinal))
            {
                yield return (index, type);
            }
        }
    }

    /// <summary>Gets a template of the company or of the system.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The template is not visible.</exception>
    public async Task<CustomPrintTemplate> GetAsync(Guid id, CancellationToken cancellationToken) =>
        (await templates.ListAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw CustomPrintTemplateErrors.TemplateNotFound();

    /// <summary>Refuses changes of the system templates.</summary>
    /// <param name="template">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The template is a system one.</exception>
    public Task EnsureWritableAsync(CustomPrintTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return EnsureWritableCoreAsync(template, cancellationToken);
    }

    /// <summary>Refuses blocks the document type cannot hold.</summary>
    /// <param name="blocks">The blocks, if sent.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A block is not allowed.</exception>
    public async Task EnsureBlocksAsync(JsonElement? blocks, string documentType, CancellationToken cancellationToken)
    {
        var problems = blocks is { } given
            ? DisallowedBlocks(given, documentType)
                .Select(b => new CustomFieldProblem(string.Create(CultureInfo.InvariantCulture, $"blocks.{b.Index}.type"), "block_not_allowed", b.Type))
                .ToList()
            : [];
        if (problems.Count > 0)
        {
            throw await texts.RejectionAsync(problems, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Adds a new template of the company.</summary>
    /// <param name="input">The valid fields.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    public Task<CustomPrintTemplate> AddAsync(PrintTemplateInput input, string documentType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return AddCoreAsync(input, documentType, cancellationToken);
    }

    /// <summary>Makes a default template the only one of its document type, language, brand and product line.</summary>
    /// <param name="template">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task ClaimDefaultAsync(CustomPrintTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return ClaimDefaultCoreAsync(template, cancellationToken);
    }

    /// <summary>Copies a template, also a system one, into a new template of the company.</summary>
    /// <param name="source">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The copy.</returns>
    public Task<CustomPrintTemplate> CopyAsync(CustomPrintTemplate source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return CopyCoreAsync(source, cancellationToken);
    }

    private static string? Json(Optional<JsonElement?> given, string? current)
    {
        var replaced = given.Value is { } value ? value.GetRawText() : null;
        return given.HasValue ? replaced : current;
    }

    private async Task<string> FreeCodeAsync(string documentType, string wanted, CancellationToken cancellationToken) =>
        PrintTemplateSlug.Unique(wanted, await store.UsedCodesAsync(tenantProvider.TenantId, documentType, cancellationToken).ConfigureAwait(false));

    private async Task<string> TextAsync(string text, CancellationToken cancellationToken) =>
        text.StartsWith("CUSTOM_FIELDS.", StringComparison.Ordinal)
            ? await translator.TranslateAsync(text, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? text
            : text;

    private async Task EnsureWritableCoreAsync(CustomPrintTemplate template, CancellationToken cancellationToken)
    {
        if (template.IsSystem || template.TenantId is null)
        {
            throw await texts.RejectionAsync([new CustomFieldProblem(nameof(template), "system_template_readonly")], cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<CustomPrintTemplate> AddCoreAsync(PrintTemplateInput input, string documentType, CancellationToken cancellationToken)
    {
        var name = input.Name.Value ?? string.Empty;
        var template = new CustomPrintTemplate
        {
            DocumentType = documentType,
            Code = await FreeCodeAsync(documentType, input.Code.Value ?? PrintTemplateSlug.Of(name), cancellationToken).ConfigureAwait(false),
            Name = name,
        };
        template.AssignTenant(tenantProvider.TenantId);
        Apply(template, input);
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        await ClaimDefaultAsync(template, cancellationToken).ConfigureAwait(false);
        return template;
    }

    private async Task ClaimDefaultCoreAsync(CustomPrintTemplate template, CancellationToken cancellationToken)
    {
        if (!template.IsDefault)
        {
            return;
        }

        var (id, type, tenantId) = (template.Id, template.DocumentType, tenantProvider.TenantId);
        var others = await templates.ListAsync(
            t => t.TenantId == tenantId && t.IsDefault && t.DocumentType == type && t.Id != id,
            cancellationToken).ConfigureAwait(false);
        var scope = (template.Language, template.Brand, template.ProductLine);
        foreach (var other in others.Where(o => !o.IsSystem && (o.Language, o.Brand, o.ProductLine) == scope))
        {
            other.IsDefault = false;
            templates.Update(other);
        }
    }

    private async Task<CustomPrintTemplate> CopyCoreAsync(CustomPrintTemplate source, CancellationToken cancellationToken)
    {
        var copy = await texts.LabelAsync("copy", cancellationToken).ConfigureAwait(false);
        var name = await TextAsync(source.Name, cancellationToken).ConfigureAwait(false) + " (" + copy + ")";
        var template = new CustomPrintTemplate
        {
            DocumentType = source.DocumentType,
            Code = await FreeCodeAsync(source.DocumentType, PrintTemplateSlug.Of(name), cancellationToken).ConfigureAwait(false),
            Name = name[..Math.Min(name.Length, 200)],
            Description = source.Description is null ? null : await TextAsync(source.Description, cancellationToken).ConfigureAwait(false),
            Language = source.Language,
            Brand = source.Brand,
            ProductLine = source.ProductLine,
            PageFormat = source.PageFormat,
            Orientation = source.Orientation,
            MarginsJson = source.MarginsJson,
            FontsJson = source.FontsJson,
            PaletteJson = source.PaletteJson,
            BlocksJson = source.BlocksJson,
            CustomCss = source.CustomCss,
        };
        template.AssignTenant(tenantProvider.TenantId);
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        return template;
    }
}
