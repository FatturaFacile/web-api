// <copyright file="DeleteRoutingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Deletes a routing and clears it from its item.</summary>
/// <param name="routings">The routings.</param>
/// <param name="items">The items.</param>
/// <param name="writer">The writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRoutingCommandHandler(
    IRepository<ManufacturingRouting> routings,
    IRepository<ManufacturingItem> items,
    RoutingWriter writer,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteRoutingCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRoutingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRoutingCommand request, CancellationToken cancellationToken)
    {
        var routing = await routings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.RoutingNotFound();
        if (await items.GetByIdAsync(routing.ItemId, cancellationToken).ConfigureAwait(false) is { } item && item.DefaultRoutingId == routing.Id)
        {
            item.DefaultRoutingId = null;
            items.Update(item);
        }

        await writer.RemoveOperationsAsync(routing.Id, cancellationToken).ConfigureAwait(false);
        routings.Remove(routing);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
