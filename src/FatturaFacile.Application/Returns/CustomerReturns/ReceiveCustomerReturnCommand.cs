// <copyright file="ReceiveCustomerReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Records the goods of a customer return arriving in the warehouse ("POST /api/v1/returns/customer-returns/{id}/receive").
/// </summary>
public sealed record ReceiveCustomerReturnCommand : ICommand<CustomerReturnDto>, ITransactionalRequest
{
    /// <summary>The maximum number of lines.</summary>
    public const int MaxLines = CreateCustomerReturnCommand.MaxLines;

    /// <summary>Gets the customer return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse that received the goods (default the one of the return, else the primary one).</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the quantities received (a line left out is received in full).</summary>
    public Optional<IReadOnlyList<ReceiveLineInput>?> Lines { get; init; }
}
