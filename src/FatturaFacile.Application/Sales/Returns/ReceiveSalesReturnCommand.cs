// <copyright file="ReceiveSalesReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Receives an authorised return ("POST /api/v1/sales/returns/{id}/receive", Laravel "ReceiveSalesReturnRequest"). Without
/// lines every line is received in full; a line can be received in part and its condition and restock flag corrected.
/// </summary>
/// <param name="Id">The return identifier.</param>
public sealed record ReceiveSalesReturnCommand(Guid Id) : ICommand<SalesReturnDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse that receives the goods, which must belong to the tenant.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets what was received of each line (at most 500).
    /// </summary>
    public Optional<IReadOnlyList<ReceiveLineInput>?> Items { get; init; }
}
