// <copyright file="PreviewPrintTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.PrintDesigner;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="PreviewPrintTemplateQuery"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="validation">The template validation.</param>
/// <param name="data">The data resolver.</param>
/// <param name="engine">The render engine.</param>
/// <param name="texts">The texts.</param>
public sealed class PreviewPrintTemplateQueryHandler(
    PrintTemplateLoader loader,
    PrintTemplateValidation validation,
    PrintDataResolver data,
    PrintRenderEngine engine,
    PrintDesignerTexts texts)
    : IRequestHandler<PreviewPrintTemplateQuery, PrintPreviewDto>
{
    /// <inheritdoc/>
    public Task<PrintPreviewDto> Handle(PreviewPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PrintTemplateDraft Apply(PrintTemplateDraft stored, PrintPreviewDraftInput? changes)
    {
        if (changes is null)
        {
            return stored;
        }

        var zones = stored.Zones;
        if (changes.ProtectedZones is { } sent)
        {
            zones = [.. sent.Select(zone => new PrintZoneSpec(zone.ZoneType!, zone.EnforcedFontFamily ?? PrintZoneTypes.DefaultFont, zone.PerforationScissorsLineEnabled ?? true, zone.IsLocked ?? true))];
        }

        return stored with
        {
            Layout = changes.LayoutSchema ?? stored.Layout,
            Css = changes.CssPrintStyles ?? stored.Css,
            PageSize = changes.PageSize ?? stored.PageSize,
            Orientation = changes.Orientation ?? stored.Orientation,
            CustomWidthMm = changes.CustomWidthMm ?? stored.CustomWidthMm,
            CustomHeightMm = changes.CustomHeightMm ?? stored.CustomHeightMm,
            Zones = zones,
        };
    }

    private static string FileName(string name, string number, string extension)
    {
        var slug = new string([.. $"{name}-{number}".ToLowerInvariant().Select(character => char.IsAsciiLetterOrDigit(character) ? character : '-')]);
        return $"{string.Join('-', slug.Split('-', StringSplitOptions.RemoveEmptyEntries))}.{extension}";
    }

    private async Task<PrintPreviewDto> HandleCoreAsync(PreviewPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await loader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var state = await loader.StateAsync(template, cancellationToken).ConfigureAwait(false);
        var draft = Apply(PrintTemplateDraft.FromTemplate(state), request.Input.Draft);
        if (request.Input.Draft is not null)
        {
            await validation.AssertCompliantAsync(draft, cancellationToken).ConfigureAwait(false);
        }

        var values = await data.ResolveAsync(draft.DocumentType, request.Input.DocumentId, request.Input.Language, draft.LetterheadProfileId, cancellationToken).ConfigureAwait(false);
        var format = request.Input.Format ?? PrintOutputFormats.Pdf;
        var output = engine.Render(format, PrintLayoutResolver.Resolve(draft, values));
        var name = await texts.NameAsync(template, cancellationToken).ConfigureAwait(false);
        var binary = PrintOutputFormats.IsBinary(format);
        return new PrintPreviewDto
        {
            Format = format,
            MimeType = PrintOutputFormats.MimeType(format),
            Filename = FileName(name, values.Values.GetValueOrDefault("Document.Number", string.Empty), PrintOutputFormats.Extension(format)),
            Language = values.Language,
            Encoding = binary ? "base64" : "text",
            Content = binary ? Convert.ToBase64String(output.Content.Span) : Encoding.UTF8.GetString(output.Content.Span),
            PageCount = output.PageCount,
            XmlEmbedded = output.XmlEmbedded,
            Formats = PrintOutputFormats.All,
        };
    }
}
