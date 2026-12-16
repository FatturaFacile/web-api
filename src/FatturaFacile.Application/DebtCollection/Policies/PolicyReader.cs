// <copyright file="PolicyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Reads the dunning policies with their levels.</summary>
/// <param name="policies">The policies.</param>
/// <param name="levels">The levels.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PolicyReader(IRepository<DunningPolicy> policies, IRepository<DunningPolicyLevel> levels, IMapper mapper)
{
    /// <summary>Lists the policies by jurisdiction, the default first, then by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    public async Task<IReadOnlyList<PolicyDto>> ListAsync(CancellationToken cancellationToken)
    {
        var found = await policies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var all = await levels.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var byPolicy = all.ToLookup(l => l.PolicyId);
        return
        [
            .. found
                .OrderBy(p => p.Jurisdiction, StringComparer.Ordinal)
                .ThenByDescending(p => p.IsDefault)
                .ThenBy(p => p.Name, StringComparer.Ordinal)
                .Select(p => Build(p, byPolicy[p.Id])),
        ];
    }

    /// <summary>Reads one policy.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy, or <see langword="null"/> when it does not exist.</returns>
    public async Task<PolicyDto?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (policy is null)
        {
            return null;
        }

        var own = await levels.ListAsync(l => l.PolicyId == id, cancellationToken).ConfigureAwait(false);
        return Build(policy, own);
    }

    private PolicyDto Build(DunningPolicy policy, IEnumerable<DunningPolicyLevel> own) =>
        mapper.Map<PolicyDto>(policy) with
        {
            Levels = [.. own.OrderBy(l => l.Level).Select(mapper.Map<PolicyLevelDto>)],
        };
}
