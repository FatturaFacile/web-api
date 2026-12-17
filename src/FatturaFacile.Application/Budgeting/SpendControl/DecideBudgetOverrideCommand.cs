// <copyright file="DecideBudgetOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Approves, rejects or withdraws an override.</summary>
public sealed record DecideBudgetOverrideCommand : ICommand<BudgetOverrideDto>, ITransactionalRequest
{
    /// <summary>Gets the override.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the action: approve, reject or cancel.</summary>
    public required string Action { get; init; }

    /// <summary>Gets the comment.</summary>
    public Optional<string?> Comment { get; init; }

    /// <summary>Gets the approved amount.</summary>
    public Optional<decimal?> ApprovedAmount { get; init; }

    /// <summary>Gets the last day of use.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }
}
