// <copyright file="GetBidComparisonMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="GetBidComparisonMatrixQuery"/>.
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="scoring">The bid scoring.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="lookups">The RFQ lookups.</param>
public sealed class GetBidComparisonMatrixQueryHandler(
    RfqWorkspace workspace,
    RfqScoring scoring,
    IRepository<RfqInvitation> invitations,
    RfqLookups lookups)
    : IRequestHandler<GetBidComparisonMatrixQuery, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(GetBidComparisonMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(GetBidComparisonMatrixQuery request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await invitations.ListAsync(i => i.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        var context = await scoring.ScoreAsync(rfq, rows.Select(i => i.SupplierId), cancellationToken).ConfigureAwait(false);
        var suppliers = await lookups.SuppliersAsync(rows.Select(i => i.SupplierId).Concat(context.Bids.Select(b => b.SupplierId)), cancellationToken).ConfigureAwait(false);
        return RfqMatrixBuilder.Build(rfq, workspace.UtcNow, context, rows, suppliers);
    }
}
