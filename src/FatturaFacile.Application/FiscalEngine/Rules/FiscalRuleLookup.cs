// <copyright file="FiscalRuleLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Looks up the rule that applies on a supply date: a rule of the active company wins over the shared one, then the one that
/// started last (Laravel "FiscalRuleRepository").
/// </summary>
/// <param name="rules">The rules visible to the company (its own and the shared ones).</param>
public sealed class FiscalRuleLookup(IRepository<FiscalRule> rules)
{
    /// <summary>Gets the rule of a code valid on a date.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="ruleType">The kind of rule.</param>
    /// <param name="code">The code.</param>
    /// <param name="on">The supply date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule, or <see langword="null"/>.</returns>
    public Task<FiscalRule?> FindAsync(string country, string ruleType, string code, DateOnly on, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(country);
        return FindCoreAsync(country, ruleType, code, on, cancellationToken);
    }

    /// <summary>Gets every rule of a kind valid on a date, one per code.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="ruleType">The kind of rule.</param>
    /// <param name="on">The supply date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules keyed by code.</returns>
    public Task<IReadOnlyDictionary<string, FiscalRule>> ForTypeAsync(string country, string ruleType, DateOnly on, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(country);
        return ForTypeCoreAsync(country, ruleType, on, cancellationToken);
    }

    private static FiscalRule? Pick(IEnumerable<FiscalRule> candidates) => candidates
        .OrderByDescending(r => r.TenantId is not null)
        .ThenByDescending(r => r.ValidFrom)
        .FirstOrDefault();

    private async Task<IReadOnlyList<FiscalRule>> CandidatesAsync(string country, string ruleType, DateOnly on, CancellationToken cancellationToken)
    {
        var normalized = country.ToUpperInvariant();
        var active = await rules.ListAsync(
            r => r.Country == normalized && r.RuleType == ruleType && r.IsActive && r.ValidFrom <= on,
            cancellationToken).ConfigureAwait(false);
        return [.. active.Where(r => r.ValidTo is null || r.ValidTo >= on)];
    }

    private async Task<FiscalRule?> FindCoreAsync(string country, string ruleType, string code, DateOnly on, CancellationToken cancellationToken)
    {
        var candidates = await CandidatesAsync(country, ruleType, on, cancellationToken).ConfigureAwait(false);
        return Pick(candidates.Where(r => string.Equals(r.Code, code, StringComparison.Ordinal)));
    }

    private async Task<IReadOnlyDictionary<string, FiscalRule>> ForTypeCoreAsync(string country, string ruleType, DateOnly on, CancellationToken cancellationToken)
    {
        var candidates = await CandidatesAsync(country, ruleType, on, cancellationToken).ConfigureAwait(false);
        return candidates
            .GroupBy(r => r.Code, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => Pick(g)!, StringComparer.Ordinal);
    }
}
