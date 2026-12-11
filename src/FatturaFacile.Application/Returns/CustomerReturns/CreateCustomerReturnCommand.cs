// <copyright file="CreateCustomerReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Requests the return of goods sold to a customer ("POST /api/v1/returns/customer-returns").
/// </summary>
public sealed record CreateCustomerReturnCommand : ICommand<CustomerReturnDto>, ITransactionalRequest
{
    /// <summary>The maximum number of lines.</summary>
    public const int MaxLines = 200;

    /// <summary>The maximum quantity of a line.</summary>
    public const decimal MaxQuantity = 999_999_999m;

    /// <summary>Gets the customer (required).</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the invoice the goods were sold with.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the delivery note the goods were delivered with.</summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>Gets the sales order of the goods.</summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>Gets the warehouse the goods come back to.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the reason code (required, active).</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the channel (backoffice, portal_b2b or portal_b2c; default backoffice).</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets the day of the request (default today).</summary>
    public Optional<DateOnly?> RequestedOn { get; init; }

    /// <summary>Gets a value indicating whether an approver accepts the return after its window.</summary>
    public Optional<bool?> OverrideWindow { get; init; }

    /// <summary>Gets the restocking fee percentage (0 to 100; default the one of the settings).</summary>
    public Optional<decimal?> RestockingFeePercent { get; init; }

    /// <summary>Gets the carrier (default "DHL Express Reverse").</summary>
    public Optional<string?> Carrier { get; init; }

    /// <summary>Gets the tracking number of the return shipment.</summary>
    public Optional<string?> ReturnTrackingNumber { get; init; }

    /// <summary>Gets the addresses of the photos.</summary>
    public Optional<IReadOnlyList<string>?> PhotoUrls { get; init; }

    /// <summary>Gets the notes of the customer.</summary>
    public Optional<string?> CustomerNotes { get; init; }

    /// <summary>Gets the internal notes.</summary>
    public Optional<string?> InternalNotes { get; init; }

    /// <summary>Gets the lines (required, at least one).</summary>
    public Optional<IReadOnlyList<CustomerReturnLineInput>?> Lines { get; init; }
}
