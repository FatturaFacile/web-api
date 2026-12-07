// <copyright file="ExportTaxSettlementF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="ExportTaxSettlementF24Query"/>: needs accounting access (Laravel policy "export").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
public sealed class ExportTaxSettlementF24QueryHandler(LedgerAccountingAccess access, IRepository<VatSettlement> settlements)
    : IRequestHandler<ExportTaxSettlementF24Query, TaxSettlementF24Dto>
{
    /// <inheritdoc/>
    public Task<TaxSettlementF24Dto> Handle(ExportTaxSettlementF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxSettlementF24Dto> HandleCoreAsync(ExportTaxSettlementF24Query request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TaxSettlementErrors.Missing();
        return TaxSettlementF24Dto.From(settlement);
    }
}
