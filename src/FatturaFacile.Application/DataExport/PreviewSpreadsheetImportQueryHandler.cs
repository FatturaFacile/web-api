// <copyright file="PreviewSpreadsheetImportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Previews an upload.</summary>
public sealed class PreviewSpreadsheetImportQueryHandler
    : IRequestHandler<PreviewSpreadsheetImportQuery, SpreadsheetImportPreviewDto>
{
    private const int SampleRows = 5;

    /// <inheritdoc/>
    public Task<SpreadsheetImportPreviewDto> Handle(PreviewSpreadsheetImportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var sheet = SpreadsheetImport.Read(request.FileName!, request.Content);
        return Task.FromResult(new SpreadsheetImportPreviewDto(
            sheet.Headers,
            [.. sheet.Rows.Take(SampleRows).Select(r => SpreadsheetImport.Values(sheet.Headers, r))],
            sheet.Rows.Count,
            SpreadsheetImport.Suggest(sheet.Headers, SpreadsheetImport.ContactFields),
            SpreadsheetImport.ContactFields));
    }
}
