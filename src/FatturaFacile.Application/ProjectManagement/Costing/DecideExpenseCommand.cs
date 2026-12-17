// <copyright file="DecideExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Approves or rejects a pending expense.</summary>
public sealed record DecideExpenseCommand : ICommand<CostEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the expense.</summary>
    public Guid ExpenseId { get; init; }

    /// <summary>Gets a value indicating whether it is approved.</summary>
    public bool Approve { get; init; }

    /// <summary>Gets the reason of a rejection.</summary>
    public Optional<string?> Reason { get; init; }
}
