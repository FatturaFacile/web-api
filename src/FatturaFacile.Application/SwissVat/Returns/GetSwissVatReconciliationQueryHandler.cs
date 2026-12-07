// <copyright file="GetSwissVatReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="GetSwissVatReconciliationQuery"/>: the stored figures of the return against the VAT postings of its period as
/// the ledger holds them now (<see cref="SwissVatReconciliation"/>).
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="ledger">The ledger reader.</param>
public sealed class GetSwissVatReconciliationQueryHandler(IRepository<SwissVatReturn> returns, SwissVatLedgerReader ledger)
    : IRequestHandler<GetSwissVatReconciliationQuery, SwissVatReconciliationDto>
{
    /// <inheritdoc/>
    public Task<SwissVatReconciliationDto> Handle(GetSwissVatReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatReconciliationDto> HandleCoreAsync(GetSwissVatReconciliationQuery query, CancellationToken cancellationToken)
    {
        var swissReturn = await returns.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        var flow = await ledger.ReadAsync(swissReturn.PeriodFrom, swissReturn.PeriodTo, cancellationToken).ConfigureAwait(false);
        var lines = SwissVatReconciliation.Build(SwissVatReturnJson.ToResult(swissReturn), flow);
        return new SwissVatReconciliationDto(
            swissReturn.Id,
            LedgerDateFormat.Day(swissReturn.PeriodFrom),
            LedgerDateFormat.Day(swissReturn.PeriodTo),
            lines.All(static l => l.Matched),
            lines);
    }
}
