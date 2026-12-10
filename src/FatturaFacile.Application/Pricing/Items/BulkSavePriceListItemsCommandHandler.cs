// <copyright file="BulkSavePriceListItemsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Handles <see cref="BulkSavePriceListItemsCommand"/> (Laravel "PriceListItemController::bulk"): a row updates the item of the
/// same product, minimum quantity and validity start, or creates one. Rows are applied in order, so a later row that repeats
/// the key of an earlier one updates it. Every change lands in the price history.
/// </summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="items">The price list items.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="history">The price history recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BulkSavePriceListItemsCommandHandler(
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> items,
    ITenantProvider tenants,
    PriceHistoryRecorder history,
    IUnitOfWork unitOfWork) : IRequestHandler<BulkSavePriceListItemsCommand, BulkPriceListItemsResultDto>
{
    private const string DefaultReason = "bulk update";

    /// <inheritdoc/>
    public Task<BulkPriceListItemsResultDto> Handle(BulkSavePriceListItemsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkPriceListItemsResultDto> HandleCoreAsync(BulkSavePriceListItemsCommand command, CancellationToken cancellationToken)
    {
        var list = await priceLists.GetByIdAsync(command.ListId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PriceList), command.ListId);
        var rows = command.Items.Value ?? [];
        var reason = command.Reason.Value ?? DefaultReason;
        var products = rows.Select(r => r.ProductId.Value!.Value).Distinct().ToList();
        var known = (await items.ListAsync(i => i.PriceListId == list.Id && products.Contains(i.ProductId), cancellationToken).ConfigureAwait(false)).ToList();
        var created = 0;
        var updated = 0;
        foreach (var row in rows)
        {
            var product = row.ProductId.Value!.Value;
            var minQuantity = row.MinQuantity.Value ?? 1m;
            var validFrom = row.ValidFrom.Value;
            var existing = known.Find(i => i.ProductId == product && i.MinQuantity == minQuantity && i.ValidFrom == validFrom);
            if (existing is null)
            {
                var item = new PriceListItem(list.Id, list.TenantId ?? tenants.TenantId, product, row.Price.Value!.Value);
                PriceListItemApplier.Apply(item, row);
                await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
                await history.ItemCreatedAsync(item, reason, cancellationToken).ConfigureAwait(false);
                known.Add(item);
                created++;
            }
            else
            {
                var before = PriceSnapshot.Of(existing);
                PriceListItemApplier.Apply(existing, row);
                items.Update(existing);
                await history.ItemUpdatedAsync(existing, before, reason, cancellationToken).ConfigureAwait(false);
                updated++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BulkPriceListItemsResultDto(created, updated);
    }
}
