// <copyright file="BreakdownAmount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>An amount to group.</summary>
/// <param name="Key">The group.</param>
/// <param name="Label">The name of the group.</param>
/// <param name="Year">The year of the amount.</param>
/// <param name="Amount">The amount in the accounting currency.</param>
public sealed record BreakdownAmount(string Key, string? Label, int Year, decimal Amount);
