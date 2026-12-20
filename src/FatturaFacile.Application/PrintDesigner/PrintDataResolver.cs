// <copyright file="PrintDataResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Gathers the data a preview is rendered with: the stored document picked by the designer or the sample document, and the captions ({{Caption.Total}})
/// in the language of the document.
/// </summary>
/// <param name="sources">The readers of the stored documents.</param>
/// <param name="translator">The translator.</param>
public sealed class PrintDataResolver(IEnumerable<IPrintDocumentData> sources, ITranslator translator)
{
    private const string DefaultLanguage = "it";

    /// <summary>Gathers the data.</summary>
    /// <param name="documentType">The document type of the template.</param>
    /// <param name="documentId">The stored document, or <see langword="null"/> for the sample document.</param>
    /// <param name="language">The language asked for; the language of the document by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The document does not exist or belongs to another company.</exception>
    public Task<PrintRenderData> ResolveAsync(string documentType, Guid? documentId, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documentType);
        return ResolveCoreAsync(documentType, documentId, language, cancellationToken);
    }

    private static LocaleCode Locale(string language) => language switch
    {
        "de" => LocaleCode.GermanSwitzerland,
        "fr" => LocaleCode.FrenchSwitzerland,
        "en" => LocaleCode.English,
        _ => LocaleCode.ItalianSwitzerland,
    };

    private async Task<PrintRenderData> ResolveCoreAsync(string documentType, Guid? documentId, string? language, CancellationToken cancellationToken)
    {
        var source = documentId is null ? null : sources.FirstOrDefault(candidate => candidate.Supports(documentType));
        var stored = source is null || documentId is not { } id
            ? null
            : await source.LoadAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PrintDesignerErrors.DocumentNotFound();
        var chosen = language ?? stored?.Language ?? DefaultLanguage;
        var data = stored ?? PrintSampleData.For(documentType, chosen);
        var values = new Dictionary<string, string>(data.Values, StringComparer.Ordinal) { ["Document.Language"] = chosen };
        foreach (var caption in PrintBindingCatalog.Captions)
        {
            values["Caption." + caption] = await translator
                .TranslateAsync("printDesigner.caption." + caption, Locale(chosen), parameters: null, cancellationToken)
                .ConfigureAwait(false) ?? caption;
        }

        return new PrintRenderData(values, data.Lines, chosen);
    }
}
