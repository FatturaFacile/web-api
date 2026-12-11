// <copyright file="ApproveCustomerReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Authorises a requested customer return ("POST /api/v1/returns/customer-returns/{id}/approve"); only an approver of the returns
/// can.
/// </summary>
public sealed record ApproveCustomerReturnCommand : ICommand<CustomerReturnDto>, ITransactionalRequest
{
    /// <summary>Gets the customer return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse the goods come back to (default the one of the return).</summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
