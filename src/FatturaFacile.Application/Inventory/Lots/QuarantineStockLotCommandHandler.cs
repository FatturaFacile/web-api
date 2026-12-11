// <copyright file="QuarantineStockLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="QuarantineStockLotCommand"/>.
/// </summary>
/// <param name="restrictions">The lot restrictions.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class QuarantineStockLotCommandHandler(StockLotRestrictions restrictions, StockLotDtoBuilder builder)
    : IRequestHandler<QuarantineStockLotCommand, StockLotDto>
{
    /// <inheritdoc/>
    public Task<StockLotDto> Handle(QuarantineStockLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockLotDto> HandleCoreAsync(QuarantineStockLotCommand command, CancellationToken cancellationToken)
    {
        await restrictions.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var lot = await restrictions.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        _ = await restrictions.RestrictAsync(
            lot,
            command.ComplianceStatus.Value ?? StockLot.ComplianceQuarantine,
            command.Reason.Value,
            command.CascadeDownstream.Value ?? false,
            cancellationToken).ConfigureAwait(false);
        return await builder.BuildOneAsync(lot, includeSerials: false, cancellationToken).ConfigureAwait(false);
    }
}
