// <copyright file="AgentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Reads agent profiles with their sales representative and their parent.
/// </summary>
/// <param name="profiles">The agent profiles.</param>
/// <param name="representatives">The sales representatives.</param>
public sealed class AgentReader(IRepository<AgentProfile> profiles, IRepository<SalesRepresentative> representatives)
{
    /// <summary>Gets a profile of the active tenant.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked profile.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such profile.</exception>
    public async Task<AgentProfile> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await profiles.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AgentCommissionsErrors.Agent();

    /// <summary>Gets a profile as returned to the client.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile as the client sees it.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such profile.</exception>
    public async Task<AgentDto> FreshAsync(Guid id, CancellationToken cancellationToken)
    {
        var rows = await profiles.ListAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false);
        var profile = rows.SingleOrDefault() ?? throw AgentCommissionsErrors.Agent();
        return (await AssembleAsync([profile], cancellationToken).ConfigureAwait(false)).Single();
    }

    /// <summary>Lists the profiles, the oldest first.</summary>
    /// <param name="agentType">Only this type.</param>
    /// <param name="isActive">Only the active or the inactive ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profiles.</returns>
    public async Task<IReadOnlyList<AgentDto>> ListAsync(string? agentType, bool? isActive, CancellationToken cancellationToken)
    {
        var rows = await profiles
            .ListAsync(p => (agentType == null || p.AgentType == agentType) && (isActive == null || p.IsActive == isActive), cancellationToken)
            .ConfigureAwait(false);
        var ordered = rows.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id).ToList();
        return await AssembleAsync(ordered, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the sales representative of a profile.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representative, or <see langword="null"/> when it no longer exists.</returns>
    public Task<SalesRepresentative?> RepresentativeOfAsync(AgentProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return RepresentativeAsync(profile.SalesRepresentativeId, cancellationToken);
    }

    private async Task<SalesRepresentative?> RepresentativeAsync(Guid id, CancellationToken cancellationToken) =>
        (await representatives.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).SingleOrDefault();

    private async Task<List<AgentDto>> AssembleAsync(IReadOnlyList<AgentProfile> rows, CancellationToken cancellationToken)
    {
        var parentIds = rows.Select(p => p.ParentAgentProfileId).OfType<Guid>().Distinct().ToList();
        var parents = parentIds.Count == 0
            ? []
            : await profiles.ListAsync(p => parentIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var representativeIds = rows.Select(p => p.SalesRepresentativeId).Concat(parents.Select(p => p.SalesRepresentativeId)).Distinct().ToList();
        var people = (await representatives.ListAsync(r => representativeIds.Contains(r.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => r.Id);
        var parentById = parents.ToDictionary(p => p.Id);
        return
        [
            .. rows.Select(profile =>
            {
                var representative = people.GetValueOrDefault(profile.SalesRepresentativeId);
                string? parentName = null;
                if (profile.ParentAgentProfileId is { } parentId && parentById.TryGetValue(parentId, out var parent))
                {
                    parentName = people.GetValueOrDefault(parent.SalesRepresentativeId)?.Name;
                }

                return AgentDto.From(profile, representative is null ? null : AgentRepresentativeDto.From(representative), parentName);
            }),
        ];
    }
}
