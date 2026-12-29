// <copyright file="GetLetterCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Documents;
using MediatR;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Handles <see cref="GetLetterCatalogQuery"/>.</summary>
/// <param name="texts">The translated labels.</param>
public sealed class GetLetterCatalogQueryHandler(ToolTexts texts) : IRequestHandler<GetLetterCatalogQuery, LetterCatalogDto>
{
    private const string Prefix = "TOOLS.LETTER.";

    /// <inheritdoc/>
    public Task<LetterCatalogDto> Handle(GetLetterCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Language, cancellationToken);
    }

    private async Task<LetterCatalogDto> HandleCoreAsync(string? language, CancellationToken cancellationToken)
    {
        var locale = ToolDocumentLanguages.LocaleOf(language);
        Task<string> Label(string key) => texts.GetAsync(Prefix + key, locale, cancellationToken);

        var salutation = await Label("DEFAULT_SALUTATION").ConfigureAwait(false);
        var closing = await Label("DEFAULT_CLOSING").ConfigureAwait(false);
        List<LetterTemplateDto> templates = [];
        foreach (var id in LetterTemplateIds.All)
        {
            var key = "TEMPLATE_" + id.ToUpperInvariant();
            var certificate = LetterTemplateIds.Certificates.Contains(id);
            var own = string.Equals(id, LetterTemplateIds.Dismissal, StringComparison.Ordinal)
                ? await Label(key + "_SALUTATION").ConfigureAwait(false)
                : salutation;
            templates.Add(new LetterTemplateDto(
                id,
                await Label(key + "_SUBJECT").ConfigureAwait(false),
                await Label(key + "_BODY").ConfigureAwait(false),
                certificate ? string.Empty : own,
                certificate ? string.Empty : closing));
        }

        return new LetterCatalogDto(salutation, closing, templates);
    }
}
