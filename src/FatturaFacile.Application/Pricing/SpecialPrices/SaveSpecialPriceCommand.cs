// <copyright file="SaveSpecialPriceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Creates a customer special price (no <see cref="Id"/>) or updates one ("POST" and "PUT"/"PATCH" on
/// "/api/v1/pricing/special-prices"); on an update the omitted fields keep their value. The change is written in the price
/// history.
/// </summary>
/// <param name="Id">The special price to update, or <see langword="null"/> to create one.</param>
public sealed record SaveSpecialPriceCommand(Guid? Id = null) : ICommand<CustomerSpecialPriceDto>, ITransactionalRequest
{
    /// <summary>Gets the customer (required on creation, a contact of the tenant).</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the product (required on creation).</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the currency (required on creation, three characters).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the fixed price (0 to 99999999999); a creation needs it or a discount cascade.</summary>
    public Optional<decimal?> FixedPrice { get; init; }

    /// <summary>Gets the discount cascade ("20+5", at most 120 characters).</summary>
    public Optional<string?> DiscountCascade { get; init; }

    /// <summary>Gets the discount mode ("MULTIPLICATIVE" or "ADDITIVE").</summary>
    public Optional<string?> DiscountMode { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity (not before the first).</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets the reason of the change, recorded in the price history (at most 255 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
