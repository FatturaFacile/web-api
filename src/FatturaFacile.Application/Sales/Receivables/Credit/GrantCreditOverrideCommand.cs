// <copyright file="GrantCreditOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Overrides the credit block of a customer, audited ("POST /api/v1/invoicing/receivables/customers/{customerId}/overrides").
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GrantCreditOverrideCommand(Guid CustomerId) : ICommand<CreditOverrideDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets what the override allows (required: "all", "order" or "delivery_note").
    /// </summary>
    public Optional<string?> Scope { get; init; }

    /// <summary>
    /// Gets the reason (required, 5 to 2000 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the instant the override ends (a future date, or <see langword="null"/> for no end).
    /// </summary>
    public Optional<DateTime?> ExpiresAt { get; init; }
}
