// <copyright file="SpreadBudgetAmountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Spreads an amount over a range of periods of one combination, replacing the lines already there.</summary>
public sealed record SpreadBudgetAmountCommand : BudgetLineKeyFields, ICommand<IReadOnlyList<BudgetLineDto>>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> TotalAmount { get; init; }

    /// <summary>Gets the allocation rule.</summary>
    public Optional<string?> Method { get; init; }

    /// <summary>Gets the first period.</summary>
    public Optional<int?> StartPeriod { get; init; }

    /// <summary>Gets the last period.</summary>
    public Optional<int?> EndPeriod { get; init; }

    /// <summary>Gets one percentage per period.</summary>
    public Optional<IReadOnlyList<decimal>?> Percentages { get; init; }
}
