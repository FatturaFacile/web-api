// <copyright file="IntercompanyAccountFigure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A consolidated account of a run: what the entities hold, what the adjustments change and the result (debit positive).
/// </summary>
/// <param name="Code">The group account code.</param>
/// <param name="Name">The account name.</param>
/// <param name="Type">The account type.</param>
/// <param name="Aggregated">The sum of the consolidated entities.</param>
/// <param name="Adjustments">The generated and manual adjustments.</param>
public sealed record IntercompanyAccountFigure(string Code, string Name, string Type, decimal Aggregated, decimal Adjustments)
{
    /// <summary>Gets the consolidated amount.</summary>
    public decimal Net => Aggregated + Adjustments;
}
