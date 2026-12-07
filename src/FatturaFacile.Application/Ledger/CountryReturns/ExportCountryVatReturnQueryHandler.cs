// <copyright file="ExportCountryVatReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Handles <see cref="ExportCountryVatReturnQuery"/>.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="returns">The national return service.</param>
public sealed class ExportCountryVatReturnQueryHandler(LedgerAccountingAccess access, CountryVatReturnService returns)
    : IRequestHandler<ExportCountryVatReturnQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportCountryVatReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportCountryVatReturnQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var vatReturn = await returns.BuildAsync(request.Form, request.From.GetValueOrDefault(), request.To.GetValueOrDefault(), request.Credit.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        return CountryVatReturnCsvWriter.Write(vatReturn);
    }
}
