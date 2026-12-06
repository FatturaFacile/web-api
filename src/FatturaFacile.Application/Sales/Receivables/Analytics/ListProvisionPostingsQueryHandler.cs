// <copyright file="ListProvisionPostingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="ListProvisionPostingsQuery"/>.
/// </summary>
/// <param name="postings">The provision postings.</param>
public sealed class ListProvisionPostingsQueryHandler(IRepository<ReceivableProvisionPosting> postings)
    : IRequestHandler<ListProvisionPostingsQuery, IReadOnlyList<ProvisionPostingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ProvisionPostingDto>> Handle(ListProvisionPostingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ProvisionPostingDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await postings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderByDescending(p => p.AsOf)
                .ThenByDescending(p => p.CreatedAt)
                .Take(ListProvisionPostingsQuery.Limit)
                .Select(ReceivableProjection.ToDto),
        ];
    }
}
