// <copyright file="BudgetLineFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>The fields of a line of one period.</summary>
public abstract record BudgetLineFields : BudgetLineKeyFields
{
    /// <summary>Gets the fiscal period.</summary>
    public Optional<int?> Period { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public Optional<decimal?> UnitPrice { get; init; }
}
