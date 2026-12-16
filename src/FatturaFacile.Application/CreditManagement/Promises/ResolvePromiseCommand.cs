// <copyright file="ResolvePromiseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Closes a pending promise as kept (the amount paid is at least the promised amount), broken or cancelled.</summary>
public sealed record ResolvePromiseCommand : ICommand<PromiseToPayDto>, ITransactionalRequest
{
    /// <summary>Gets the promise.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the outcome: kept, broken or cancelled.</summary>
    public Optional<string?> Outcome { get; init; }

    /// <summary>Gets the amount the customer paid.</summary>
    public Optional<decimal?> PaidAmount { get; init; }

    /// <summary>Gets the day the promise is closed; today when left out.</summary>
    public Optional<DateOnly?> ResolvedOn { get; init; }
}
