// <copyright file="ExportTranslationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ExportTranslationsQuery"/>.</summary>
/// <param name="dictionary">The dictionary.</param>
public sealed class ExportTranslationsQueryHandler(ITranslationDictionaryReader dictionary) : IRequestHandler<ExportTranslationsQuery, TranslationFileDto>
{
    /// <inheritdoc/>
    public Task<TranslationFileDto> Handle(ExportTranslationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TranslationFileDto> HandleCoreAsync(ExportTranslationsQuery request, CancellationToken cancellationToken)
    {
        var columns = new List<Dictionary<string, string>>();
        foreach (var code in request.Locales)
        {
            var rows = await dictionary.ReadAsync(LocaleCodes.Get(code), cancellationToken).ConfigureAwait(false);

            // A key without a text in the locale stays empty, so that the sheet shows what is left to translate.
            columns.Add(rows.ToDictionary(r => r.Key, r => r.IsMissing ? string.Empty : r.Value, StringComparer.Ordinal));
        }

        List<string> header = [TranslationSheet.KeyColumn, .. request.Locales];
        var lines = columns[0].Keys
            .Order(StringComparer.Ordinal)
            .Select(key => (IReadOnlyList<string>)[key, .. columns.Select(c => c.GetValueOrDefault(key) ?? string.Empty)])
            .ToList();
        if (string.Equals(request.Format, "csv", StringComparison.Ordinal))
        {
            return new TranslationFileDto(Encoding.UTF8.GetBytes(TranslationSheet.ToCsv(header, lines)), "text/csv", "translations.csv");
        }

        var workbook = new XlsxWorkbookWriter().AddSheet("translations", header, [.. lines.Select(l => (IReadOnlyList<object?>)[.. l])]);
        return new TranslationFileDto(workbook.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "translations.xlsx");
    }
}
