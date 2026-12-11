// <copyright file="CheckReturnEligibilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Checks whether goods can be returned and what the return would cost ("POST /api/v1/returns/eligibility-check"); nothing is
/// stored.
/// </summary>
public sealed record CheckReturnEligibilityQuery : IQuery<ReturnEligibilityDto>
{
    /// <summary>Gets the customer (required).</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the invoice the goods were sold with.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the delivery note the goods were delivered with.</summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>Gets the reason code (required).</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the day of the request (default today).</summary>
    public Optional<DateOnly?> RequestedOn { get; init; }

    /// <summary>Gets the restocking fee percentage (0 to 100; default the one of the settings).</summary>
    public Optional<decimal?> RestockingFeePercent { get; init; }

    /// <summary>Gets the lines (required, at least one).</summary>
    public Optional<IReadOnlyList<CustomerReturnLineInput>?> Lines { get; init; }
}
