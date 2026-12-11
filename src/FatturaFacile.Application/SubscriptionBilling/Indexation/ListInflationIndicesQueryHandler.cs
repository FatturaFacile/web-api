// <copyright file="ListInflationIndicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Handles <see cref="ListInflationIndicesQuery"/> (Laravel "IndexationController::indices").
/// </summary>
/// <param name="indices">The index values.</param>
public sealed class ListInflationIndicesQueryHandler(IRepository<InflationIndex> indices)
    : IRequestHandler<ListInflationIndicesQuery, IReadOnlyList<InflationIndexDto>>
{
    private const int Limit = 240;

    /// <inheritdoc/>
    public Task<IReadOnlyList<InflationIndexDto>> Handle(ListInflationIndicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InflationIndexDto>> HandleCoreAsync(ListInflationIndicesQuery request, CancellationToken cancellationToken)
    {
        var type = request.IndexType;
        var found = await indices.ListAsync(i => type == null || i.IndexType == type, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(i => i.ReferenceMonth).Take(Limit).Select(InflationIndexDto.From)];
    }
}
