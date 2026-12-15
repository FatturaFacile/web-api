// <copyright file="GetSmartSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Counts the lines and proposals.</summary>
/// <param name="data">The repositories.</param>
public sealed class GetSmartSummaryQueryHandler(SmartRepositories data) : IRequestHandler<GetSmartSummaryQuery, SmartSummaryDto>
{
    private const int HighConfidence = 95;

    /// <inheritdoc/>
    public async Task<SmartSummaryDto> Handle(GetSmartSummaryQuery request, CancellationToken cancellationToken)
    {
        var open = await data.Lines.CountAsync(l => !l.Reconciled, cancellationToken).ConfigureAwait(false);
        var reconciled = await data.Lines.CountAsync(l => l.Reconciled, cancellationToken).ConfigureAwait(false);
        var pending = await data.Proposals.ListAsync(p => p.Status == ReconciliationProposalStatuses.Pending, cancellationToken).ConfigureAwait(false);
        var applied = await data.Proposals.CountAsync(p => p.Status == ReconciliationProposalStatuses.Applied, cancellationToken).ConfigureAwait(false);
        return new SmartSummaryDto(
            open,
            reconciled,
            pending.Select(p => p.BankStatementLineId).Distinct().Count(),
            pending.Where(p => p.Confidence >= HighConfidence).Select(p => p.BankStatementLineId).Distinct().Count(),
            applied);
    }
}
