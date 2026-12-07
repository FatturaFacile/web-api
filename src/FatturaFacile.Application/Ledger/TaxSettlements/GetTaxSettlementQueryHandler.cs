// <copyright file="GetTaxSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="GetTaxSettlementQuery"/>: needs accounting access (Laravel policy "view"); a settlement of another tenant does
/// not exist.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
public sealed class GetTaxSettlementQueryHandler(LedgerAccountingAccess access, IRepository<VatSettlement> settlements)
    : IRequestHandler<GetTaxSettlementQuery, VatSettlementDto>
{
    /// <inheritdoc/>
    public Task<VatSettlementDto> Handle(GetTaxSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatSettlementDto> HandleCoreAsync(GetTaxSettlementQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TaxSettlementErrors.Missing();
        return VatSettlementDto.From(settlement);
    }
}
