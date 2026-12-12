// <copyright file="DeleteCrossDockOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="DeleteCrossDockOrderCommand"/>.
/// </summary>
/// <param name="scope">The order steps.</param>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrossDockOrderCommandHandler(CrossDockScope scope, IRepository<CrossDockOrder> orders, IRepository<CrossDockLine> lines, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrossDockOrderCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrossDockOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrossDockOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await scope.LoadAsync(command.OrderId, [WmsCrossDockStatuses.Planned, WmsCrossDockStatuses.Cancelled], cancellationToken).ConfigureAwait(false);
        foreach (var line in await scope.LinesAsync(order.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        orders.Remove(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
