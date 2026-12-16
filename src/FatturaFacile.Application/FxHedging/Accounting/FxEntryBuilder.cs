// <copyright file="FxEntryBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// Collects the lines of an entry (Laravel "EntryBuilder"). A negative amount turns a debit into a credit and the other way round; a zero amount
/// adds nothing.
/// </summary>
public sealed class FxEntryBuilder
{
    private readonly List<FxEntryLine> _lines = [];

    /// <summary>Gets the lines collected so far.</summary>
    public IReadOnlyList<FxEntryLine> Lines => _lines;

    /// <summary>Adds a debit.</summary>
    /// <param name="role">The posting role.</param>
    /// <param name="amount">The amount; a negative amount is a credit.</param>
    /// <param name="description">The description.</param>
    /// <returns>The builder.</returns>
    public FxEntryBuilder Debit(string role, decimal amount, string description)
    {
        var value = FxFormat.Money(amount);
        if (value == 0m)
        {
            return this;
        }

        _lines.Add(value < 0m ? new FxEntryLine(role, 0m, -value, description) : new FxEntryLine(role, value, 0m, description));
        return this;
    }

    /// <summary>Adds a credit.</summary>
    /// <param name="role">The posting role.</param>
    /// <param name="amount">The amount; a negative amount is a debit.</param>
    /// <param name="description">The description.</param>
    /// <returns>The builder.</returns>
    public FxEntryBuilder Credit(string role, decimal amount, string description) => Debit(role, -amount, description);

    /// <summary>Books a result: a gain (positive) is credited to the derivative gain, a loss (negative) debited to the derivative loss.</summary>
    /// <param name="amount">The result.</param>
    /// <param name="description">The description.</param>
    /// <returns>The builder.</returns>
    public FxEntryBuilder Result(decimal amount, string description)
    {
        var value = FxFormat.Money(amount);
        return value < 0m ? Debit("derivative_loss", -value, description) : Credit("derivative_gain", value, description);
    }

    /// <summary>
    /// Books the change of the carrying amount of the derivative: a positive carrying amount is an asset (replacement value), a negative one a
    /// liability. When the sign does not change the difference is booked on the same account, otherwise the old position is closed and the new one opened.
    /// </summary>
    /// <param name="previous">The previous carrying amount.</param>
    /// <param name="current">The new carrying amount.</param>
    /// <param name="description">The description.</param>
    /// <returns>The builder.</returns>
    public FxEntryBuilder Position(decimal previous, decimal current, string description)
    {
        var before = FxFormat.Money(previous);
        var after = FxFormat.Money(current);
        if (before >= 0m && after >= 0m)
        {
            return Debit("derivative_asset", after - before, description);
        }

        if (before <= 0m && after <= 0m)
        {
            return Credit("derivative_liability", before - after, description);
        }

        _ = Release(before, description);
        return after > 0m ? Debit("derivative_asset", after, description) : Credit("derivative_liability", -after, description);
    }

    /// <summary>Derecognises a carrying amount: an asset is credited, a liability debited.</summary>
    /// <param name="carrying">The carrying amount.</param>
    /// <param name="description">The description.</param>
    /// <returns>The builder.</returns>
    public FxEntryBuilder Release(decimal carrying, string description)
    {
        var value = FxFormat.Money(carrying);
        return value > 0m ? Credit("derivative_asset", value, description) : Debit("derivative_liability", -value, description);
    }
}
