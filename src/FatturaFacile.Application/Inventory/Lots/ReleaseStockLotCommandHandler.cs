// <copyright file="ReleaseStockLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="ReleaseStockLotCommand"/>.
/// </summary>
/// <param name="restrictions">The lot restrictions.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class ReleaseStockLotCommandHandler(StockLotRestrictions restrictions, StockLotDtoBuilder builder)
    : IRequestHandler<ReleaseStockLotCommand, StockLotDto>
{
    /// <inheritdoc/>
    public Task<StockLotDto> Handle(ReleaseStockLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockLotDto> HandleCoreAsync(ReleaseStockLotCommand command, CancellationToken cancellationToken)
    {
        await restrictions.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var lot = await restrictions.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await restrictions.ReleaseAsync(lot, command.Reason.Value, command.CascadeDownstream.Value ?? false, cancellationToken).ConfigureAwait(false);
        return await builder.BuildOneAsync(lot, includeSerials: false, cancellationToken).ConfigureAwait(false);
    }
}
