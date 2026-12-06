// <copyright file="CreateSalesReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Records a return request ("POST /api/v1/sales/returns", Laravel "StoreSalesReturnRequest"): it names the delivery note or the
/// invoice the goods came with and the lines returned, each naming the line of that document.
/// </summary>
public sealed record CreateSalesReturnCommand : ICommand<SalesReturnDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the delivery note the goods came with (required without an invoice, must be issued).
    /// </summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>
    /// Gets the invoice the goods came with (required without a delivery note, must be posted).
    /// </summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>
    /// Gets the warehouse that receives the goods, which must belong to the tenant.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the document date; today on the calendar of the company when missing.
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the reason of the return (required, at most 500 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the returned lines (required, 1 to 500).
    /// </summary>
    public Optional<IReadOnlyList<SalesReturnLineInput>?> Items { get; init; }
}
