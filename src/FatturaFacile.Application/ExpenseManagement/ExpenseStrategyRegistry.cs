// <copyright file="ExpenseStrategyRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Finds the fiscal strategy of a jurisdiction; an unknown jurisdiction falls back to Italy.</summary>
/// <param name="strategies">The strategies.</param>
public sealed class ExpenseStrategyRegistry(IEnumerable<IExpenseFiscalStrategy> strategies)
{
    private readonly Dictionary<string, IExpenseFiscalStrategy> _byJurisdiction =
        strategies.ToDictionary(s => s.Jurisdiction, StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets the strategy of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>The strategy.</returns>
    public IExpenseFiscalStrategy For(string? jurisdiction) =>
        _byJurisdiction.TryGetValue(jurisdiction?.Trim() ?? string.Empty, out var strategy)
            ? strategy
            : _byJurisdiction[ExpenseJurisdictions.Italy];
}
