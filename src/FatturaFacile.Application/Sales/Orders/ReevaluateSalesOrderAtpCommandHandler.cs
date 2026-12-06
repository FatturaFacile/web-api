// <copyright file="ReevaluateSalesOrderAtpCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ReevaluateSalesOrderAtpCommand"/> (Laravel "SalesOrderFulfillmentService::annotateAtp"). Laravel stores
/// the "atp_status" and the "atp_promised_date" on the open lines and the confirmed delivery date on the header; the .NET
/// order has none of those columns and every line is promisable today (see <see cref="CheckSalesOrderAtpQueryHandler"/>), so the
/// handler only checks that the order exists and returns it.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ReevaluateSalesOrderAtpCommandHandler(IRepository<SalesOrder> orders, SalesOrderAssembler assembler)
    : IRequestHandler<ReevaluateSalesOrderAtpCommand, SalesOrderDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(ReevaluateSalesOrderAtpCommand request, CancellationToken cancellationToken)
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
