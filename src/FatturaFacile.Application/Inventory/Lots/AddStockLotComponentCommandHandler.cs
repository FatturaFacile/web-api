// <copyright file="AddStockLotComponentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="AddStockLotComponentCommand"/>: links a lot to a component, refusing a link that would make a lot its own
/// ancestor.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="links">The genealogy links.</param>
public sealed class AddStockLotComponentCommandHandler(IRepository<StockLot> lots, IRepository<StockLotLink> links)
    : IRequestHandler<AddStockLotComponentCommand, StockLotLinkDto>
{
    /// <inheritdoc/>
    public Task<StockLotLinkDto> Handle(AddStockLotComponentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockLotLinkDto> HandleCoreAsync(AddStockLotComponentCommand command, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), command.Id);
        var componentId = command.ComponentLotId.Value!.Value;
        var component = await lots.GetByIdAsync(componentId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), componentId);
        if (lot.Id == component.Id || await ReachesAsync(component.Id, lot.Id, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.LotLoop();
        }

        var link = new StockLotLink(lot.Id, component.Id);
        link.Describe(command.QuantityConsumed.Value, command.ProductionOrderId.Value, command.Notes.Value);
        await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        return new StockLotLinkDto(link.Id, link.LotId, link.ComponentLotId);
    }

    private async Task<bool> ReachesAsync(Guid from, Guid target, CancellationToken cancellationToken)
    {
        var seen = new HashSet<Guid> { from };
        var frontier = new List<Guid> { from };
        while (frontier.Count > 0)
        {
            var current = frontier.ToArray();
            var components = await links.ListAsync(l => current.Contains(l.LotId), cancellationToken).ConfigureAwait(false);
            var next = components.Select(l => l.ComponentLotId).ToList();
            if (next.Contains(target))
            {
                return true;
            }

            frontier = [.. next.Where(seen.Add)];
        }

        return false;
    }
}
