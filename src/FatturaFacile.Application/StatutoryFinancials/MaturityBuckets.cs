// <copyright file="MaturityBuckets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Open amounts by due date.</summary>
public sealed class MaturityBuckets
{
    /// <summary>Gets the amount due within a year.</summary>
    public decimal WithinOneYear { get; private set; }

    /// <summary>Gets the amount due between one and five years.</summary>
    public decimal BetweenOneAndFiveYears { get; private set; }

    /// <summary>Gets the amount due after five years.</summary>
    public decimal BeyondFiveYears { get; private set; }

    /// <summary>Gets the total.</summary>
    public decimal Total => WithinOneYear + BetweenOneAndFiveYears + BeyondFiveYears;

    /// <summary>Adds an amount to the bucket of its due date.</summary>
    /// <param name="asOf">The balance sheet date.</param>
    /// <param name="due">The due date.</param>
    /// <param name="amount">The amount.</param>
    public void Add(DateOnly asOf, DateOnly due, decimal amount)
    {
        if (due <= asOf.AddYears(1))
        {
            WithinOneYear += amount;
        }
        else if (due <= asOf.AddYears(5))
        {
            BetweenOneAndFiveYears += amount;
        }
        else
        {
            BeyondFiveYears += amount;
        }
    }
}
