// <copyright file="GetSalesOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="GetSalesOrderQuery"/>.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetSalesOrderQueryHandler(IRepository<SalesOrder> orders, SalesOrderAssembler assembler) : IRequestHandler<GetSalesOrderQuery, SalesOrderDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(GetSalesOrderQuery request, CancellationToken cancellationToken)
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
