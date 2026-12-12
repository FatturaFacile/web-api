// <copyright file="CreateAdvanceReplacementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Ships a replacement unit in advance and opens the commitment to get the defective unit back
/// ("POST /api/v1/returns/advance-replacements", Laravel "AdvanceReplacementService::create").
/// </summary>
public sealed record CreateAdvanceReplacementCommand : ICommand<AdvanceReplacementDto>, ITransactionalRequest
{
    /// <summary>Gets the customer return the replacement answers.</summary>
    public Optional<Guid?> CustomerReturnId { get; init; }

    /// <summary>Gets the return authorisation the replacement answers.</summary>
    public Optional<Guid?> RmaId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the invoice of the defective unit.</summary>
    public Optional<Guid?> OriginalInvoiceId { get; init; }

    /// <summary>Gets the product of the defective unit.</summary>
    public Optional<Guid?> FaultyProductId { get; init; }

    /// <summary>Gets the serial number of the defective unit.</summary>
    public Optional<string?> FaultySerialNumber { get; init; }

    /// <summary>Gets the product of the replacement unit (default the product of the defective unit).</summary>
    public Optional<Guid?> ReplacementProductId { get; init; }

    /// <summary>Gets the serial number of the replacement unit.</summary>
    public Optional<string?> ReplacementSerialNumber { get; init; }

    /// <summary>Gets the kind of unit shipped, "new" or "refurbished" (default "new").</summary>
    public Optional<string?> ReplacementUnitType { get; init; }

    /// <summary>Gets the refurbished item shipped.</summary>
    public Optional<Guid?> RefurbishedItemId { get; init; }

    /// <summary>Gets the quantity shipped (default 1).</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the warehouse the replacement leaves (default the primary one).</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the day the replacement ships (default today).</summary>
    public Optional<DateOnly?> ShippedOn { get; init; }

    /// <summary>Gets the days the customer has to send the defective unit back (default the setting of the company).</summary>
    public Optional<int?> SlaDays { get; init; }

    /// <summary>Gets the penalty invoiced when the defective unit does not come back (default the value of the replacement).</summary>
    public Optional<decimal?> PenaltyAmount { get; init; }

    /// <summary>Gets the currency (default EUR).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
