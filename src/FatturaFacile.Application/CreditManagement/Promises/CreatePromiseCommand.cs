// <copyright file="CreatePromiseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>
/// Records a promise of the customer on an open case: for today or later, at most the outstanding amount, one pending promise
/// per case. The case becomes promised.
/// </summary>
public sealed record CreatePromiseCommand : ICommand<PromiseToPayDto>, ITransactionalRequest
{
    /// <summary>Gets the case.</summary>
    public Optional<Guid?> CaseId { get; init; }

    /// <summary>Gets the amount promised.</summary>
    public Optional<decimal?> PromisedAmount { get; init; }

    /// <summary>Gets the day the customer promised to pay.</summary>
    public Optional<DateOnly?> PromisedOn { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
