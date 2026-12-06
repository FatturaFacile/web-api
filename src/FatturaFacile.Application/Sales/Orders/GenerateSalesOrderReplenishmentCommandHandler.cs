// <copyright file="GenerateSalesOrderReplenishmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="GenerateSalesOrderReplenishmentCommand"/> (Laravel "ReplenishmentTriggerService::generateForOrder").
/// Laravel creates a "replenishment_requests" row (purchase requisition or production order) for every stock line with a
/// shortage that was not pegged yet; without inventory tracking no line has a shortage, so the Laravel-shaped empty result is
/// returned: the order, with nothing created and no inventory, procurement or manufacturing side effect. The
/// "replenishment_requests" table is not ported because it only exists to be filled from shortages.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GenerateSalesOrderReplenishmentCommandHandler(IRepository<SalesOrder> orders, SalesOrderAssembler assembler)
    : IRequestHandler<GenerateSalesOrderReplenishmentCommand, SalesOrderDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(GenerateSalesOrderReplenishmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SalesOrderDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), id);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
