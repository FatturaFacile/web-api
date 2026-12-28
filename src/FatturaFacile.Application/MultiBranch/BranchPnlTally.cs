// <copyright file="BranchPnlTally.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The running sums of a branch.</summary>
public sealed class BranchPnlTally
{
    /// <summary>Gets or sets the revenues.</summary>
    public decimal Revenue { get; set; }

    /// <summary>Gets or sets the transport surcharges.</summary>
    public decimal TransportSurcharges { get; set; }

    /// <summary>Gets or sets the cost of goods sold.</summary>
    public decimal Cogs { get; set; }

    /// <summary>Gets or sets the direct expenses.</summary>
    public decimal DirectExpenses { get; set; }

    /// <summary>Gets a value indicating whether nothing was added.</summary>
    public bool IsEmpty => Revenue == 0m && TransportSurcharges == 0m && Cogs == 0m && DirectExpenses == 0m;

    /// <summary>Adds another tally.</summary>
    /// <param name="other">The other tally.</param>
    public void Add(BranchPnlTally other)
    {
        ArgumentNullException.ThrowIfNull(other);
        Revenue += other.Revenue;
        TransportSurcharges += other.TransportSurcharges;
        Cogs += other.Cogs;
        DirectExpenses += other.DirectExpenses;
    }

    /// <summary>Rounds the sums and computes the margins.</summary>
    /// <returns>The figures.</returns>
    public BranchPnlFiguresDto ToFigures()
    {
        var revenue = Round(Revenue);
        var gross = Round(revenue - Cogs);
        var net = Round(gross - DirectExpenses);
        return new BranchPnlFiguresDto
        {
            Revenue = revenue,
            TransportSurcharges = Round(TransportSurcharges),
            Cogs = Round(Cogs),
            DirectExpenses = Round(DirectExpenses),
            GrossMargin = gross,
            GrossMarginPct = revenue == 0m ? 0m : Round(gross / revenue * 100m),
            NetMargin = net,
            NetMarginPct = revenue == 0m ? 0m : Round(net / revenue * 100m),
        };
    }

    private static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
