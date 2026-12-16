// <copyright file="BudgetVarianceAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The two amounts of a group while they are summed.</summary>
internal sealed class BudgetVarianceAmounts
{
    /// <summary>Gets or sets the first amount (the budget or the base).</summary>
    public decimal Left { get; set; }

    /// <summary>Gets or sets the second amount (the actual or the scenario).</summary>
    public decimal Right { get; set; }
}
