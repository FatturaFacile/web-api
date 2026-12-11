// <copyright file="QuarantineStockSerialCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="QuarantineStockSerialCommand"/> (the legacy "StockSerialController::quarantine").
/// </summary>
/// <param name="restrictions">The serial number restrictions.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class QuarantineStockSerialCommandHandler(StockSerialRestrictions restrictions, StockSerialDtoBuilder builder)
    : IRequestHandler<QuarantineStockSerialCommand, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(QuarantineStockSerialCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(QuarantineStockSerialCommand command, CancellationToken cancellationToken)
    {
        await restrictions.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var serial = await restrictions.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        restrictions.Restrict(serial, command.ComplianceStatus.Value ?? StockLot.ComplianceQuarantine, command.Reason.Value);
        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
