// <copyright file="GetGeneralLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Handles <see cref="GetGeneralLedgerQuery"/>. The Laravel route has no policy beyond the module access, so no accounting role is
/// checked here.
/// </summary>
/// <param name="reader">The general ledger reader.</param>
public sealed class GetGeneralLedgerQueryHandler(GeneralLedgerReader reader) : IRequestHandler<GetGeneralLedgerQuery, GeneralLedgerPageDto>
{
    /// <inheritdoc/>
    public Task<GeneralLedgerPageDto> Handle(GetGeneralLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeneralLedgerPageDto> HandleCoreAsync(GetGeneralLedgerQuery request, CancellationToken cancellationToken)
    {
        var entries = await reader.EntriesAsync(request.FromDate.GetValueOrDefault(), request.ToDate.GetValueOrDefault(), request.AccountCode, request.Source, cancellationToken).ConfigureAwait(false);
        return GeneralLedgerPresenter.Page(entries, request.Page, request.PerPage, request.DateFormat);
    }
}
