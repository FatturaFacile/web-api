// <copyright file="CreateWarrantyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Registers the warranty of a unit or a batch sold to a customer ("POST /api/v1/returns/warranties").
/// </summary>
public sealed record CreateWarrantyCommand : ICommand<WarrantyDto>, ITransactionalRequest
{
    /// <summary>Gets the product (required).</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the customer (required).</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the invoice of the customer the unit was sold with.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the serial number (required without a lot number).</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the lot number (required without a serial number).</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the first day of the warranty (required).</summary>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <summary>Gets the last day of the warranty (required, not before the first day).</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets what the warranty covers (full, parts, labor or limited; default full).</summary>
    public Optional<string?> CoverageType { get; init; }

    /// <summary>Gets the terms of the coverage (at most 2000 characters).</summary>
    public Optional<string?> CoverageTerms { get; init; }
}
