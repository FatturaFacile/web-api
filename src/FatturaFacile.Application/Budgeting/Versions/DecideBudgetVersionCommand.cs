// <copyright file="DecideBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Moves a version along its approval: submit, approve, reject or lock.</summary>
public sealed record DecideBudgetVersionCommand : ICommand<BudgetVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the action.</summary>
    public required string Action { get; init; }

    /// <summary>Gets the comment, required to reject.</summary>
    public Optional<string?> Comment { get; init; }
}
