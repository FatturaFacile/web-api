// <copyright file="CheckCrossDockAdrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="CheckCrossDockAdrCommand"/>.
/// </summary>
/// <param name="scope">The order steps.</param>
/// <param name="adr">The ADR guard.</param>
public sealed class CheckCrossDockAdrCommandHandler(CrossDockScope scope, CrossDockAdrGuard adr) : IRequestHandler<CheckCrossDockAdrCommand, CrossDockOrderDto>
{
    /// <inheritdoc/>
    public Task<CrossDockOrderDto> Handle(CheckCrossDockAdrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrossDockOrderDto> HandleCoreAsync(CheckCrossDockAdrCommand command, CancellationToken cancellationToken)
    {
        var order = await scope.LoadAsync(command.OrderId, WmsCrossDockStatuses.All, cancellationToken).ConfigureAwait(false);
        var rows = await scope.LinesAsync(order.Id, cancellationToken).ConfigureAwait(false);
        await adr.ApplyAsync(order, rows, enforce: false, cancellationToken).ConfigureAwait(false);
        return await scope.SaveAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
