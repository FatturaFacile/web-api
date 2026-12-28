// <copyright file="GetPosCatalogSnapshotQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetPosCatalogSnapshotQuery"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The snapshot builder.</param>
public sealed class GetPosCatalogSnapshotQueryHandler(IRepository<PosTerminal> terminals, IRepository<Warehouse> warehouses, PosCatalogBuilder builder) : IRequestHandler<GetPosCatalogSnapshotQuery, PosCatalogSnapshotDto>
{
    /// <inheritdoc/>
    public Task<PosCatalogSnapshotDto> Handle(GetPosCatalogSnapshotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosCatalogSnapshotDto> HandleCoreAsync(GetPosCatalogSnapshotQuery request, CancellationToken cancellationToken)
    {
        var terminal = await terminals.GetByIdAsync(request.PosTerminalId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new FieldRuleViolationException("pos_reference_not_found", "pos_terminal_id", "The selected record does not exist.");
        var warehouse = (terminal.WarehouseId is { } id ? await warehouses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null)
            ?? throw new BusinessRuleViolationException("pos_terminal_without_warehouse", "The terminal has no warehouse assigned.");
        return await builder.BuildAsync(terminal, warehouse, cancellationToken).ConfigureAwait(false);
    }
}
