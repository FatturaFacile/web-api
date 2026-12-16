// <copyright file="ReforecastBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Creates a rolling forecast of an approved version: closed periods at actual, the others re-forecast.</summary>
public sealed record ReforecastBudgetVersionCommand : ICommand<BudgetVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the base version.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the first open period.</summary>
    public Optional<int?> FromPeriod { get; init; }

    /// <summary>Gets the mode.</summary>
    public Optional<string?> Mode { get; init; }

    /// <summary>Gets the percentage applied to the open periods.</summary>
    public Optional<decimal?> AdjustmentPercent { get; init; }
}
