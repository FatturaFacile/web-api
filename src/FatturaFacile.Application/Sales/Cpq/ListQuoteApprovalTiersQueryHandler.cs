// <copyright file="ListQuoteApprovalTiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="ListQuoteApprovalTiersQuery"/>.
/// </summary>
/// <param name="tiers">The approval tiers.</param>
public sealed class ListQuoteApprovalTiersQueryHandler(IRepository<QuoteApprovalTier> tiers)
    : IRequestHandler<ListQuoteApprovalTiersQuery, IReadOnlyList<QuoteApprovalTierDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<QuoteApprovalTierDto>> Handle(ListQuoteApprovalTiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<QuoteApprovalTierDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await tiers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.Level).Select(QuoteApprovalTierDto.From)];
    }
}
