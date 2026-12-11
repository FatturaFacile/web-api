// <copyright file="GenerateFinalSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Handles <see cref="GenerateFinalSettlementCommand"/> (Laravel "FinalSettlementService::generate").
/// </summary>
/// <param name="loader">The loader of the chain.</param>
/// <param name="settler">The final settlement.</param>
/// <param name="reader">The reader of the graph.</param>
public sealed class GenerateFinalSettlementCommandHandler(ChainLoader loader, FinalSettler settler, ChainReader reader)
    : IRequestHandler<GenerateFinalSettlementCommand, FinalSettlementResultDto>
{
    /// <inheritdoc/>
    public Task<FinalSettlementResultDto> Handle(GenerateFinalSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinalSettlementResultDto> HandleCoreAsync(GenerateFinalSettlementCommand command, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(command.ChainId, cancellationToken).ConfigureAwait(false);
        var options = new FinalSettlementOptions(command.Date.Value, command.DueDate.Value, command.PaymentMethod.Value, [.. (command.ImputeDepositIds.Value ?? []).Select(Guid.Parse)]);
        var invoice = await settler.GenerateAsync(chain, options, cancellationToken).ConfigureAwait(false);
        return new FinalSettlementResultDto(invoice.Id, invoice.InvoiceNumber, await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false));
    }
}
