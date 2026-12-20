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
/// <param name="company">Reads the company and the brand.</param>
public sealed class PrintDataResolver(IEnumerable<IPrintDocumentData> sources, ITranslator translator, IPrintCompanyReader company)
{
    private const string DefaultLanguage = "it";

    /// <summary>Gathers the data.</summary>
    /// <param name="documentType">The document type of the template.</param>
    /// <param name="documentId">The stored document, or <see langword="null"/> for the sample document.</param>
    /// <param name="language">The language asked for; the language of the document by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The document does not exist or belongs to another company.</exception>
    public Task<PrintRenderData> ResolveAsync(string documentType, Guid? documentId, string? language, CancellationToken cancellationToken) =>
        ResolveAsync(documentType, documentId, language, letterheadProfileId: null, cancellationToken);

    /// <summary>Gathers the data with the letterhead profile of the template.</summary>
    /// <param name="documentType">The document type of the template.</param>
    /// <param name="documentId">The stored document, or <see langword="null"/> for the sample document.</param>
    /// <param name="language">The language asked for; the language of the document by default.</param>
    /// <param name="letterheadProfileId">The letterhead profile of the template, or <see langword="null"/> for the default profile of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The document does not exist or belongs to another company.</exception>
    public Task<PrintRenderData> ResolveAsync(string documentType, Guid? documentId, string? language, Guid? letterheadProfileId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documentType);
        return ResolveCoreAsync(documentType, documentId, language, letterheadProfileId, cancellationToken);
    }

    private static LocaleCode Locale(string language) => language switch
    {
        "de" => LocaleCode.GermanSwitzerland,
        "fr" => LocaleCode.FrenchSwitzerland,
        "en" => LocaleCode.English,
        _ => LocaleCode.ItalianSwitzerland,
    };

    private async Task<PrintRenderData> ResolveCoreAsync(string documentType, Guid? documentId, string? language, Guid? letterheadProfileId, CancellationToken cancellationToken)
    {
        var source = documentId is null ? null : sources.FirstOrDefault(candidate => candidate.Supports(documentType));
        var stored = source is null || documentId is not { } id
            ? null
            : await source.LoadAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PrintDesignerErrors.DocumentNotFound();
        var chosen = language ?? stored?.Language ?? DefaultLanguage;
        var data = stored ?? PrintSampleData.For(documentType, chosen);
        var values = new Dictionary<string, string>(data.Values, StringComparer.Ordinal) { ["Document.Language"] = chosen };

        // The company and the brand are the ones of the active company; the sample keeps its invented values where the company has none.
        var brand = await company.ReadAsync(letterheadProfileId, cancellationToken).ConfigureAwait(false);
        foreach (var (path, value) in brand.Values.Where(entry => stored is not null || entry.Value.Length > 0))
        {
            values[path] = value;
        }

        foreach (var caption in PrintBindingCatalog.Captions)
        {
            values["Caption." + caption] = await translator
                .TranslateAsync("printDesigner.caption." + caption, Locale(chosen), parameters: null, cancellationToken)
                .ConfigureAwait(false) ?? caption;
        }

        return new PrintRenderData(values, data.Lines, chosen)
        {
            Images = brand.Images,
            QrBill = data.QrBill is { } bill ? bill with { Labels = await QrBillLabelsAsync(chosen, cancellationToken).ConfigureAwait(false) } : null,
            Attachments = data.Attachments,
        };
    }

    private async Task<IReadOnlyDictionary<string, string>> QrBillLabelsAsync(string language, CancellationToken cancellationToken)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in PrintQrBillLabels.Keys)
        {
            labels[key] = await translator
                .TranslateAsync(PrintQrBillLabels.TranslationKey(key), Locale(language), parameters: null, cancellationToken)
                .ConfigureAwait(false) ?? PrintQrBillLabels.English(key);
        }

        return labels;
    }
}
