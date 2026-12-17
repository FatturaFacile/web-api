// <copyright file="ListOrderEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="ListOrderEntriesQuery"/>.</summary>
/// <param name="entries">The entries.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOrderEntriesQueryHandler(IRepository<ProductionCostLedgerEntry> entries, IMapper mapper)
    : IRequestHandler<ListOrderEntriesQuery, IReadOnlyList<LedgerEntryDto>>
{
    private const int MaxRows = 1000;

    /// <inheritdoc/>
    public Task<IReadOnlyList<LedgerEntryDto>> Handle(ListOrderEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LedgerEntryDto>> HandleCoreAsync(ListOrderEntriesQuery request, CancellationToken cancellationToken)
    {
        var type = string.IsNullOrEmpty(request.EntryType) ? null : request.EntryType;
        var found = await entries.ListAsync(e => e.ProductionOrderId == request.OrderId && (type == null || e.EntryType == type), cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).Take(MaxRows).Select(mapper.Map<LedgerEntryDto>)];
    }
}
