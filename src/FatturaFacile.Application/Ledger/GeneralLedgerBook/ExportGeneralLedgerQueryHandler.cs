// <copyright file="ExportGeneralLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Handles <see cref="ExportGeneralLedgerQuery"/>: the CSV file unless "json" was asked for. The Laravel route has no policy beyond
/// the module access, so no accounting role is checked here.
/// </summary>
/// <param name="reader">The general ledger reader.</param>
public sealed class ExportGeneralLedgerQueryHandler(GeneralLedgerReader reader) : IRequestHandler<ExportGeneralLedgerQuery, GeneralLedgerExportOutcome>
{
    /// <inheritdoc/>
    public Task<GeneralLedgerExportOutcome> Handle(ExportGeneralLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeneralLedgerExportOutcome> HandleCoreAsync(ExportGeneralLedgerQuery request, CancellationToken cancellationToken)
    {
        var first = request.FromDate.GetValueOrDefault();
        var last = request.ToDate.GetValueOrDefault();
        var entries = await reader.EntriesAsync(first, last, request.AccountCode, request.Source, cancellationToken).ConfigureAwait(false);
        if (string.Equals(request.Format, ExportGeneralLedgerQuery.JsonFormat, StringComparison.Ordinal))
        {
            var data = new GeneralLedgerExportDto([.. entries.Select(e => GeneralLedgerPresenter.Present(e, request.DateFormat))], GeneralLedgerPresenter.Totals(entries));
            return new GeneralLedgerExportOutcome(data, File: null);
        }

        return new GeneralLedgerExportOutcome(Data: null, GeneralLedgerCsvWriter.Write(entries, request.DateFormat, first, last));
    }
}
