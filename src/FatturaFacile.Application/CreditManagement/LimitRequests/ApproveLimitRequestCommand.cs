// <copyright file="ApproveLimitRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Approves a credit limit request and puts the limit in force.</summary>
public sealed record ApproveLimitRequestCommand : ICommand<LimitRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the limit granted; the limit asked when left out.</summary>
    public Optional<decimal?> ApprovedLimit { get; init; }

    /// <summary>Gets the note of the decision, required above the proposal.</summary>
    public Optional<string?> DecisionNote { get; init; }

    /// <summary>Gets the last day the limit is valid; the one of the request when left out.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }
}
