// <copyright file="CorridorFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The figures of an agreement for a fiscal year: the invoiced runs and the costs not yet recharged.</summary>
/// <param name="Revenue">The invoiced revenue.</param>
/// <param name="Eligible">The eligible cost, pending costs included.</param>
/// <param name="PassThrough">The cost recharged at cost, pending costs included.</param>
/// <param name="PendingMarkup">The mark-up of the pending costs.</param>
/// <param name="PendingEligible">The pending eligible cost.</param>
/// <param name="PendingPassThrough">The pending cost recharged at cost.</param>
/// <param name="Factor">The extrapolation to the full year.</param>
public sealed record CorridorFigures(
    decimal Revenue,
    decimal Eligible,
    decimal PassThrough,
    decimal PendingMarkup,
    decimal PendingEligible,
    decimal PendingPassThrough,
    decimal Factor)
{
    /// <summary>Gets the invested capital behind the agreement; zero when no responsibility center gives it.</summary>
    public decimal Capital { get; init; }
}
