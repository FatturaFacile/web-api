// <copyright file="BlockStockLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="BlockStockLotCommand"/>.
/// </summary>
/// <param name="restrictions">The lot restrictions.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class BlockStockLotCommandHandler(StockLotRestrictions restrictions, StockLotDtoBuilder builder)
    : IRequestHandler<BlockStockLotCommand, StockLotDto>
{
    /// <inheritdoc/>
    public Task<StockLotDto> Handle(BlockStockLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockLotDto> HandleCoreAsync(BlockStockLotCommand command, CancellationToken cancellationToken)
    {
        await restrictions.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var lot = await restrictions.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        _ = await restrictions.RestrictAsync(
            lot,
            command.ComplianceStatus.Value ?? StockLot.ComplianceBlocked,
            command.Reason.Value,
            command.CascadeDownstream.Value ?? false,
            cancellationToken).ConfigureAwait(false);
        return await builder.BuildOneAsync(lot, includeSerials: false, cancellationToken).ConfigureAwait(false);
    }
}
