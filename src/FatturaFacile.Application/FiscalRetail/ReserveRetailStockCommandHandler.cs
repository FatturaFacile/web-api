// <copyright file="ReserveRetailStockCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Handles <see cref="ReserveRetailStockCommand"/>. One counter of the tenant is locked for the transaction, so two channels asking
/// for the last unit are served one after the other.
/// </summary>
/// <param name="reservations">The holds.</param>
/// <param name="products">The products.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="stock">The stock.</param>
/// <param name="feed">The channel feed.</param>
/// <param name="sequence">The counter used as lock.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReserveRetailStockCommandHandler(
    IRepository<RetailStockReservation> reservations,
    IRepository<CatalogProduct> products,
    IRepository<Warehouse> warehouses,
    RetailStockReader stock,
    RetailChannelFeed feed,
    IDocumentSequence sequence,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<ReserveRetailStockCommand, IReadOnlyList<RetailStockReservationDto>>
{
    private const int DefaultTtlMinutes = 30;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RetailStockReservationDto>> Handle(ReserveRetailStockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Field(int index, string name) => string.Create(CultureInfo.InvariantCulture, $"lines[{index}].{name}");

    private async Task<IReadOnlyList<RetailStockReservationDto>> HandleCoreAsync(ReserveRetailStockCommand request, CancellationToken cancellationToken)
    {
        if (request.WarehouseId is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("pos_reference_not_found", "warehouse_id", "The selected record does not exist.");
        }

        var lines = request.Lines!;
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        _ = await sequence.NextAsync("retail_stock_holds", 0, cancellationToken).ConfigureAwait(false);
        await feed.ExpireHoldsAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var ids = lines.Select(l => l.ProductId!.Value).Distinct().ToArray();
        var found = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var sellable = await stock.SellableAsync(request.WarehouseId, ids, cancellationToken).ConfigureAwait(false);
        var ttl = request.TtlMinutes ?? DefaultTtlMinutes;
        DateTime? expires = ttl > 0 ? clock.UtcNow.AddMinutes(ttl) : null;
        var held = new List<RetailStockReservation>(lines.Count);
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var product = found.GetValueOrDefault(line.ProductId!.Value)
                ?? throw new FieldRuleViolationException("pos_reference_not_found", Field(index, "product_id"), "The selected record does not exist.");
            var quantity = line.Quantity!.Value;
            if (product.TrackInventory)
            {
                if (sellable[product.Id] < quantity)
                {
                    throw new FieldRuleViolationException("retail_stock_not_available", Field(index, "quantity"), "Not enough stock to hold this quantity.");
                }

                sellable[product.Id] -= quantity;
            }

            var reservation = new RetailStockReservation
            {
                ProductId = product.Id,
                WarehouseId = request.WarehouseId,
                Channel = request.Channel!,
                Quantity = quantity,
                Reference = request.Reference!,
                ExpiresAt = expires,
            };
            await reservations.AddAsync(reservation, cancellationToken).ConfigureAwait(false);
            held.Add(reservation);
        }

        await feed.StageAsync(
            RetailChannelEventTypes.OrderPlaced,
            request.Channel!,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["reference"] = request.Reference,
                ["lines"] = held.ConvertAll(r => new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["product_id"] = r.ProductId,
                    ["quantity"] = r.Quantity.ToString("F4", CultureInfo.InvariantCulture),
                }),
            },
            cancellationToken).ConfigureAwait(false);
        foreach (var product in held.Select(r => r.ProductId).Distinct())
        {
            await feed.StageAsync(RetailChannelEventTypes.StockUpdated, request.Channel!, RetailChannelFeed.StockPayload(product, request.WarehouseId), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return held.ConvertAll(mapper.Map<RetailStockReservationDto>);
    }
}
