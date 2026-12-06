// <copyright file="GetLegacyComparisonQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="GetLegacyComparisonQuery"/>.
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="bids">The bid repository.</param>
/// <param name="bidLines">The bid line repository.</param>
/// <param name="lookups">The RFQ lookups.</param>
public sealed class GetLegacyComparisonQueryHandler(
    RfqWorkspace workspace,
    IRepository<RfqLine> lines,
    IRepository<RfqBid> bids,
    IRepository<RfqBidLine> bidLines,
    RfqLookups lookups)
    : IRequestHandler<GetLegacyComparisonQuery, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(GetLegacyComparisonQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(GetLegacyComparisonQuery request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rfqLines = await lines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        var quotes = await bids.ListAsync(b => b.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        List<Guid> quoteIds = [.. quotes.Select(q => q.Id)];
        var quoteLines = (await bidLines.ListAsync(l => quoteIds.Contains(l.SupplierQuoteId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.SupplierQuoteId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<RfqBidLine>)[.. g]);
        var suppliers = await lookups.SuppliersAsync(quotes.Select(q => q.SupplierId), cancellationToken).ConfigureAwait(false);
        return RfqLegacyComparisonBuilder.Build(rfq, rfqLines, quotes, quoteLines, suppliers);
    }
}
