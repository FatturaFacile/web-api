// <copyright file="BudgetVolumeCell.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Lines;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Amounts and quantities of one account, cost center and project.</summary>
/// <param name="key">The combination.</param>
internal sealed class BudgetVolumeCell(BudgetLineKey key)
{
    /// <summary>Gets the combination.</summary>
    public BudgetLineKey Key { get; } = key;

    /// <summary>Gets or sets the budget.</summary>
    public decimal Budget { get; set; }

    /// <summary>Gets or sets the actual.</summary>
    public decimal Actual { get; set; }

    /// <summary>Gets or sets the budget quantity.</summary>
    public decimal? BudgetQuantity { get; set; }

    /// <summary>Gets or sets a value indicating whether a budget line has no quantity.</summary>
    public bool QuantityMissing { get; set; }

    /// <summary>Gets or sets the actual quantity.</summary>
    public decimal? ActualQuantity { get; set; }
}
