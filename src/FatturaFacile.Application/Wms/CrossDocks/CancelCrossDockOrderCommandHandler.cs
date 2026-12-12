// <copyright file="CancelCrossDockOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="CancelCrossDockOrderCommand"/>.
/// </summary>
/// <param name="scope">The order steps.</param>
public sealed class CancelCrossDockOrderCommandHandler(CrossDockScope scope) : IRequestHandler<CancelCrossDockOrderCommand, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(CancelCrossDockOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(CancelCrossDockOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await scope.LoadAsync(command.OrderId, WmsCrossDockStatuses.Open, cancellationToken).ConfigureAwait(false);
        order.Cancel();
        return await scope.SaveAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
