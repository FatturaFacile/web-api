// <copyright file="ReleaseStockSerialCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="ReleaseStockSerialCommand"/> (the legacy "StockSerialController::release").
/// </summary>
/// <param name="restrictions">The serial number restrictions.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class ReleaseStockSerialCommandHandler(StockSerialRestrictions restrictions, StockSerialDtoBuilder builder)
    : IRequestHandler<ReleaseStockSerialCommand, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(ReleaseStockSerialCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(ReleaseStockSerialCommand command, CancellationToken cancellationToken)
    {
        await restrictions.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var serial = await restrictions.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        restrictions.Release(serial, command.Reason.Value);
        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
