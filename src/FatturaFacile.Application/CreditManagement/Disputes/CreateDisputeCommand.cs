// <copyright file="CreateDisputeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>
/// Raises a dispute on an open invoice of a customer, for at most the amount still due. A dispute on an invoice under collection
/// joins that case and makes it disputed.
/// </summary>
public sealed record CreateDisputeCommand : ICommand<DisputeDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the disputed invoice.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the collection case; the open case that holds the invoice when left out.</summary>
    public Optional<Guid?> CaseId { get; init; }

    /// <summary>Gets the amount in dispute.</summary>
    public Optional<decimal?> DisputedAmount { get; init; }

    /// <summary>Gets the reason: pricing, quality, delivery, duplicate or other.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }
}
