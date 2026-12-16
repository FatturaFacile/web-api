// <copyright file="CreateLimitRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>
/// Asks for a credit limit for a customer. Without a requested limit the automatic proposal of the latest score is asked.
/// </summary>
public sealed record CreateLimitRequestCommand : ICommand<LimitRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the limit asked.</summary>
    public Optional<decimal?> RequestedLimit { get; init; }

    /// <summary>Gets the currency; the currency of the company when left out.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the reason of the request.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the last day the limit is valid.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }
}
