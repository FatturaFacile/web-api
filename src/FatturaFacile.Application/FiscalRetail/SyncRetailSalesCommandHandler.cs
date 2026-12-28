// <copyright file="SyncRetailSalesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="SyncRetailSalesCommand"/>.</summary>
/// <param name="sales">The intake of offline sales.</param>
/// <param name="terminals">The tills.</param>
public sealed class SyncRetailSalesCommandHandler(RetailOfflineSales sales, IRepository<PosTerminal> terminals)
    : IRequestHandler<SyncRetailSalesCommand, IReadOnlyList<RetailSyncOutcomeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RetailSyncOutcomeDto>> Handle(SyncRetailSalesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RetailSyncOutcomeDto>> HandleCoreAsync(SyncRetailSalesCommand request, CancellationToken cancellationToken)
    {
        if (request.PosTerminalId is { } terminal && !await terminals.AnyAsync(t => t.Id == terminal, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("pos_reference_not_found", "pos_terminal_id", "The selected record does not exist.");
        }

        // Oldest first: the server numbers the receipts in the order the till made the sales.
        var results = new List<RetailSyncOutcomeDto>();
        foreach (var sale in request.Sales!.OrderBy(s => s.OfflineCreatedAt))
        {
            results.Add(await sales.IngestAsync(sale, request.PosTerminalId, retry: false, cancellationToken).ConfigureAwait(false));
        }

        return results;
    }
}
