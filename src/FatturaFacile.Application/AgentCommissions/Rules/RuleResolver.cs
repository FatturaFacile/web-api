// <copyright file="RuleResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Picks the commission rule of an invoice line. A rule matches when each of its dimensions (product category, customer,
/// zone) is empty or equals the line, it is active and inside its validity window, and it belongs to the agent or to everybody.
/// Among the matching rules the winner is deterministic: the lowest priority number, then the highest specificity (customer 4,
/// product category 2, zone 1), then the rule of the agent over a general rule, then the lowest identifier.
/// </summary>
/// <param name="rules">The rules.</param>
public sealed class RuleResolver(IRepository<CommissionRule> rules)
{
    /// <summary>Gets the winning rule.</summary>
    /// <param name="profile">The agent profile.</param>
    /// <param name="customerId">The customer of the line.</param>
    /// <param name="categoryId">The product category of the line.</param>
    /// <param name="zoneIds">The zones of the customer.</param>
    /// <param name="on">The day of the line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule, or <see langword="null"/> when none matches and the fallback rate of the agent applies.</returns>
    public Task<CommissionRule?> ResolveAsync(
        AgentProfile profile,
        Guid? customerId,
        Guid? categoryId,
        IReadOnlyList<Guid> zoneIds,
        DateOnly on,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(zoneIds);
        return ResolveCoreAsync(profile.Id, customerId, categoryId, zoneIds, on, cancellationToken);
    }

    private static bool Matches(CommissionRule rule, Guid? customerId, Guid? categoryId, IReadOnlyList<Guid> zoneIds, DateOnly on) =>
        TargetMatches(rule, customerId, categoryId, zoneIds) && IsValidOn(rule, on);

    private static bool TargetMatches(CommissionRule rule, Guid? customerId, Guid? categoryId, IReadOnlyList<Guid> zoneIds) =>
        OwnerMatches(rule, customerId, categoryId) && ZoneMatches(rule, zoneIds);

    private static bool OwnerMatches(CommissionRule rule, Guid? customerId, Guid? categoryId) =>
        (rule.CustomerId is null || rule.CustomerId == customerId) && (rule.ProductCategoryId is null || rule.ProductCategoryId == categoryId);

    private static bool ZoneMatches(CommissionRule rule, IReadOnlyList<Guid> zoneIds) => rule.ZoneId is not { } zone || zoneIds.Contains(zone);

    private static bool IsValidOn(CommissionRule rule, DateOnly on) => HasStarted(rule, on) && !HasEnded(rule, on);

    private static bool HasStarted(CommissionRule rule, DateOnly on) => rule.ValidFrom is null || on >= rule.ValidFrom;

    private static bool HasEnded(CommissionRule rule, DateOnly on) => rule.ValidTo is not null && on > rule.ValidTo;

    private async Task<CommissionRule?> ResolveCoreAsync(
        Guid agentId,
        Guid? customerId,
        Guid? categoryId,
        IReadOnlyList<Guid> zoneIds,
        DateOnly on,
        CancellationToken cancellationToken)
    {
        var candidates = await rules
            .ListAsync(r => r.IsActive && (r.AgentProfileId == null || r.AgentProfileId == agentId), cancellationToken)
            .ConfigureAwait(false);
        return candidates
            .Where(rule => Matches(rule, customerId, categoryId, zoneIds, on))
            .OrderBy(rule => rule.Priority)
            .ThenByDescending(rule => rule.Specificity())
            .ThenBy(rule => rule.AgentProfileId is null ? 1 : 0)
            .ThenBy(rule => rule.Id.ToString(), StringComparer.Ordinal)
            .FirstOrDefault();
    }
}
