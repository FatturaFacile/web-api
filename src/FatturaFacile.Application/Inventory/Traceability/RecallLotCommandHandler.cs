// <copyright file="RecallLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="RecallLotCommand"/> (the legacy "StockLotController@recall").
/// </summary>
/// <param name="access">The recall guard.</param>
/// <param name="builder">The dossier builder.</param>
public sealed class RecallLotCommandHandler(LotRecallAccess access, LotRecallReportBuilder builder)
    : IRequestHandler<RecallLotCommand, LotRecallReportDto>
{
    /// <inheritdoc/>
    public Task<LotRecallReportDto> Handle(RecallLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotRecallReportDto> HandleCoreAsync(RecallLotCommand command, CancellationToken cancellationToken)
    {
        var lot = await access.FindAllowedAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var options = new LotRecallOptions(
            command.Quarantine.Value ?? true,
            command.Reason.Value,
            command.ComplianceStatus.Value ?? StockLot.ComplianceQuarantine,
            command.CascadeDownstream.Value ?? true);
        return await builder.BuildAsync(lot, options, cancellationToken).ConfigureAwait(false);
    }
}
