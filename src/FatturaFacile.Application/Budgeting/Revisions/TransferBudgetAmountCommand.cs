// <copyright file="TransferBudgetAmountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Moves an amount between two lines of a draft in the same period.</summary>
public sealed record TransferBudgetAmountCommand : ICommand<bool>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the source.</summary>
    public BudgetTransferEnd? From { get; init; }

    /// <summary>Gets the target.</summary>
    public BudgetTransferEnd? To { get; init; }

    /// <summary>Gets the period.</summary>
    public Optional<int?> Period { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets why.</summary>
    public Optional<string?> Comment { get; init; }
}
