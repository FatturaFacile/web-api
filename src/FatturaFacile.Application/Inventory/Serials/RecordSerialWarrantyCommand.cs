// <copyright file="RecordSerialWarrantyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Repairs;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Records the sale and the warranty of a serial number: the customer, the purchase and the warranty dates (the legacy
/// "RepairOrderController::recordWarranty"). The period is the seller's: nothing is assumed.
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record RecordSerialWarrantyCommand(Guid Id) : ICommand<SerialWarrantyDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer the serial number was sold to (required).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the purchase date; a purchase date that is not sent stays as it is.
    /// </summary>
    public Optional<DateOnly?> PurchaseDate { get; init; }

    /// <summary>
    /// Gets the purchase value (at least zero, two decimals at most); a value that is not sent stays as it is.
    /// </summary>
    public Optional<decimal?> PurchaseValue { get; init; }

    /// <summary>
    /// Gets the currency of the purchase value (three characters, required with a value).
    /// </summary>
    public Optional<string?> PurchaseCurrency { get; init; }

    /// <summary>
    /// Gets the start of the warranty (required).
    /// </summary>
    public Optional<DateOnly?> WarrantyStartDate { get; init; }

    /// <summary>
    /// Gets the end of the warranty (required, not before the start).
    /// </summary>
    public Optional<DateOnly?> WarrantyEndDate { get; init; }

    /// <summary>
    /// Gets the warranty terms (at most 2000 characters); terms that are not sent stay as they are.
    /// </summary>
    public Optional<string?> WarrantyTerms { get; init; }
}
