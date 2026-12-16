// <copyright file="BudgetVolumeGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The sums of the cells of one group.</summary>
internal sealed class BudgetVolumeGroup
{
    /// <summary>Gets or sets the budget.</summary>
    public decimal Budget { get; set; }

    /// <summary>Gets or sets the actual.</summary>
    public decimal Actual { get; set; }

    /// <summary>Gets or sets the variance that could not be split.</summary>
    public decimal Undecomposed { get; set; }

    /// <summary>Gets or sets the budget of the split cells.</summary>
    public decimal SplitBudget { get; set; }

    /// <summary>Gets or sets the actual of the split cells.</summary>
    public decimal SplitActual { get; set; }

    /// <summary>Gets or sets the volume effect.</summary>
    public decimal? Volume { get; set; }

    /// <summary>Gets or sets the price effect.</summary>
    public decimal Price { get; set; }

    /// <summary>Gets or sets the budget quantity of the split cells.</summary>
    public decimal BudgetQuantity { get; set; }

    /// <summary>Gets or sets the actual quantity of the split cells.</summary>
    public decimal ActualQuantity { get; set; }

    /// <summary>Adds a cell.</summary>
    /// <param name="cell">The cell.</param>
    public void Add(BudgetVolumeCell cell)
    {
        Budget += cell.Budget;
        Actual += cell.Actual;
        var effects = BudgetVarianceMath.Effects(cell.Budget, cell.Actual, cell.QuantityMissing ? null : cell.BudgetQuantity, cell.ActualQuantity);
        if (effects is null)
        {
            Undecomposed += cell.Actual - cell.Budget;
            return;
        }

        SplitBudget += cell.Budget;
        SplitActual += cell.Actual;
        Volume = (Volume ?? 0m) + effects.Volume;
        Price += effects.Price;
        BudgetQuantity += cell.BudgetQuantity!.Value;
        ActualQuantity += cell.ActualQuantity!.Value;
    }
}
