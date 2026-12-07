// <copyright file="ExportWithholdingSettlementF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Handles <see cref="ExportWithholdingSettlementF24Query"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="lines">The settlement line repository.</param>
public sealed class ExportWithholdingSettlementF24QueryHandler(LedgerAccountingAccess access, IRepository<WithholdingSettlement> settlements, IRepository<WithholdingSettlementLine> lines)
    : IRequestHandler<ExportWithholdingSettlementF24Query, WithholdingSettlementF24Dto>
{
    /// <inheritdoc/>
    public Task<WithholdingSettlementF24Dto> Handle(ExportWithholdingSettlementF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WithholdingSettlementF24Dto> HandleCoreAsync(ExportWithholdingSettlementF24Query request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw WithholdingSettlementErrors.Missing();
        var rows = await lines.ListAsync(l => l.WithholdingSettlementId == settlement.Id, cancellationToken).ConfigureAwait(false);
        return WithholdingSettlementF24Dto.From(settlement, rows);
    }
}
