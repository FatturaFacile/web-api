// <copyright file="ListManualItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Handles <see cref="ListManualItemsQuery"/>.</summary>
/// <param name="items">The items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListManualItemsQueryHandler(IRepository<ForecastManualItem> items, IMapper mapper)
    : IRequestHandler<ListManualItemsQuery, IReadOnlyList<ManualItemDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ManualItemDto>> Handle(ListManualItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ManualItemDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await items.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(i => i.FirstDate).ThenBy(i => i.Label, StringComparer.Ordinal).Select(mapper.Map<ManualItemDto>)];
    }
}
