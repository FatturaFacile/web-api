// <copyright file="ListSupplierOpenItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>Handles <see cref="ListSupplierOpenItemsQuery"/> (Laravel "PortfolioQueries::supplierOpenItems").</summary>
/// <param name="items">The supplier open items.</param>
/// <param name="synchronizer">The open item synchronizer.</param>
public sealed class ListSupplierOpenItemsQueryHandler(IRepository<PayableOpenItem> items, PayableOpenItemSynchronizer synchronizer)
    : IRequestHandler<ListSupplierOpenItemsQuery, IReadOnlyList<SupplierOpenItemDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SupplierOpenItemDto>> Handle(ListSupplierOpenItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierOpenItemDto>> HandleCoreAsync(ListSupplierOpenItemsQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.SupplierId, out var supplier))
        {
            return [];
        }

        await synchronizer.EnsureAsync(supplier, cancellationToken).ConfigureAwait(false);
        var found = await items.ListAsync(
            i => i.SupplierId == supplier && i.Kind == PayableKinds.Invoice && i.Status == PayableItemStatuses.Open,
            cancellationToken).ConfigureAwait(false);
        return found
            .Where(i => i.OpenAmount > 0m)
            .OrderBy(i => i.DueDate)
            .Select(i => new SupplierOpenItemDto(i.Id, i.SupplierId, i.DocumentNumber, i.DueDate, i.OpenAmount, i.Currency))
            .ToList();
    }
}
