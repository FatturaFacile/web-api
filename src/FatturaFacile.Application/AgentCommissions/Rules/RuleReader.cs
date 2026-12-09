// <copyright file="RuleReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Reads commission rules with their zone and their tiers.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="tiers">The tiers.</param>
/// <param name="zones">The zones.</param>
public sealed class RuleReader(IRepository<CommissionRule> rules, IRepository<CommissionRuleTier> tiers, IRepository<CommissionZone> zones)
{
    /// <summary>Gets a rule of the active tenant.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked rule.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such rule.</exception>
    public async Task<CommissionRule> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AgentCommissionsErrors.Rule();

    /// <summary>Gets a rule as returned to the client.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule as the client sees it.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such rule.</exception>
    public async Task<RuleDto> FreshAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = (await rules.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).SingleOrDefault()
            ?? throw AgentCommissionsErrors.Rule();
        return (await AssembleAsync([rule], cancellationToken).ConfigureAwait(false)).Single();
    }

    /// <summary>Lists the rules by priority and name.</summary>
    /// <param name="agentProfileId">Only the rules of this profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    public async Task<IReadOnlyList<RuleDto>> ListAsync(Guid? agentProfileId, CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(r => agentProfileId == null || r.AgentProfileId == agentProfileId, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderBy(r => r.Priority).ThenBy(r => r.Name, StringComparer.Ordinal).ThenBy(r => r.Id).ToList();
        return await AssembleAsync(ordered, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Builds the answers for rules.</summary>
    /// <param name="rows">The rules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules in the same order.</returns>
    public Task<IReadOnlyList<RuleDto>> AssembleAsync(IReadOnlyList<CommissionRule> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return AssembleCoreAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyList<RuleDto>> AssembleCoreAsync(IReadOnlyList<CommissionRule> rows, CancellationToken cancellationToken)
    {
        var ruleIds = rows.Select(r => r.Id).ToList();
        var zoneIds = rows.Select(r => r.ZoneId).OfType<Guid>().Distinct().ToList();
        var tierRows = ruleIds.Count == 0 ? [] : await tiers.ListAsync(t => ruleIds.Contains(t.RuleId), cancellationToken).ConfigureAwait(false);
        var zoneRows = zoneIds.Count == 0 ? [] : await zones.ListAsync(z => zoneIds.Contains(z.Id), cancellationToken).ConfigureAwait(false);
        var byRule = tierRows.ToLookup(t => t.RuleId);
        var byZone = zoneRows.ToDictionary(z => z.Id);
        return
        [
            .. rows.Select(rule => RuleDto.From(
                rule,
                rule.ZoneId is { } zoneId ? byZone.GetValueOrDefault(zoneId) : null,
                byRule[rule.Id])),
        ];
    }
}
