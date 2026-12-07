// <copyright file="GetWithholdingSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Handles <see cref="GetWithholdingSettlementQuery"/>: needs accounting access (Laravel policy "viewRegisters"); a settlement of
/// another tenant does not exist.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="lines">The settlement line repository.</param>
public sealed class GetWithholdingSettlementQueryHandler(LedgerAccountingAccess access, IRepository<WithholdingSettlement> settlements, IRepository<WithholdingSettlementLine> lines)
    : IRequestHandler<GetWithholdingSettlementQuery, WithholdingSettlementDto>
{
    /// <inheritdoc/>
    public Task<WithholdingSettlementDto> Handle(GetWithholdingSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WithholdingSettlementDto> HandleCoreAsync(GetWithholdingSettlementQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WithholdingSettlementErrors.Missing();
        var rows = await lines.ListAsync(l => l.WithholdingSettlementId == settlement.Id, cancellationToken).ConfigureAwait(false);
        return WithholdingSettlementDto.From(settlement, [.. rows.OrderBy(l => l.PaidAt).ThenBy(l => l.Id)]);
    }
}
