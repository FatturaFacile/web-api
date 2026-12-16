// <copyright file="PolicyWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Saves a dunning policy and replaces its levels (Laravel "ConfigurationService::savePolicy").</summary>
/// <param name="policies">The policies.</param>
/// <param name="levels">The levels.</param>
public sealed class PolicyWriter(IRepository<DunningPolicy> policies, IRepository<DunningPolicyLevel> levels)
{
    /// <summary>Saves the policy; the changes are tracked, the caller saves them.</summary>
    /// <param name="policy">The policy, new or loaded.</param>
    /// <param name="isNew">Whether the policy is new.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are tracked.</returns>
    public Task SaveAsync(DunningPolicy policy, bool isNew, IPolicyBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(body);
        return SaveCoreAsync(policy, isNew, body, cancellationToken);
    }

    private static void AssertAscending(IReadOnlyList<PolicyLevelInput> inputs)
    {
        int? previous = null;
        foreach (var input in inputs.OrderBy(i => i.Level.Value))
        {
            var days = input.MinDaysOverdue.Value ?? 0;
            if (previous is { } before && days < before)
            {
                throw DebtCollectionErrors.LevelsNotAscending();
            }

            previous = days;
        }
    }

    private async Task SaveCoreAsync(DunningPolicy policy, bool isNew, IPolicyBody body, CancellationToken cancellationToken)
    {
        var inputs = body.Levels.Value ?? [];
        AssertAscending(inputs);
        PolicyRules.Apply(policy, body);
        if (policy.IsDefault)
        {
            var others = await policies.ListAsync(p => p.Jurisdiction == policy.Jurisdiction && p.IsDefault && p.Id != policy.Id, cancellationToken).ConfigureAwait(false);
            foreach (var other in others)
            {
                other.IsDefault = false;
                policies.Update(other);
            }
        }

        if (isNew)
        {
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
            foreach (var old in await levels.ListAsync(l => l.PolicyId == policy.Id, cancellationToken).ConfigureAwait(false))
            {
                levels.Remove(old);
            }
        }

        foreach (var input in inputs)
        {
            var level = new DunningPolicyLevel { PolicyId = policy.Id };
            PolicyRules.Apply(level, input);
            await levels.AddAsync(level, cancellationToken).ConfigureAwait(false);
        }
    }
}
