// <copyright file="BlockStockSerialCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="BlockStockSerialCommand"/> (the legacy "StockSerialController::block").
/// </summary>
/// <param name="restrictions">The serial number restrictions.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class BlockStockSerialCommandHandler(StockSerialRestrictions restrictions, StockSerialDtoBuilder builder)
    : IRequestHandler<BlockStockSerialCommand, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(BlockStockSerialCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(BlockStockSerialCommand command, CancellationToken cancellationToken)
    {
        await restrictions.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var serial = await restrictions.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        restrictions.Restrict(serial, command.ComplianceStatus.Value ?? StockLot.ComplianceBlocked, command.Reason.Value);
        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
