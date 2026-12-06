// <copyright file="CallOffBlanketAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Orders;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Releases a call-off sales order against an active blanket agreement ("POST /api/v1/blanket-agreements/{id}/call-off",
/// Laravel "CallOffRequest"): the order inherits the contract price, discount, payment terms and currency, and the balance of
/// the agreement is consumed.
/// </summary>
/// <param name="Id">The agreement identifier.</param>
public sealed record CallOffBlanketAgreementCommand(Guid Id) : ICommand<SalesOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the lines to release (required, at least one).
    /// </summary>
    public Optional<IReadOnlyList<CallOffLineInput>?> Lines { get; init; }

    /// <summary>
    /// Gets the delivery date requested by the customer.
    /// </summary>
    public Optional<DateOnly?> RequestedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the warehouse the order ships from (must be a warehouse of the tenant).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the notes of the order.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
