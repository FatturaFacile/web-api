// <copyright file="AgentParentGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Checks the parent of a sub-agent: only a sub-agent has a parent, the parent is no sub-agent itself and an agent that
/// has sub-agents cannot become one.
/// </summary>
/// <param name="profiles">The agent profiles.</param>
public sealed class AgentParentGuard(IRepository<AgentProfile> profiles)
{
    /// <summary>Checks the parent of a profile.</summary>
    /// <param name="profile">The profile that is changed, or <see langword="null"/> for a new one.</param>
    /// <param name="agentType">The type the profile will have.</param>
    /// <param name="parentId">The parent the profile will have.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check passes.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The parent is not valid.</exception>
    public async Task AssertAsync(AgentProfile? profile, string agentType, Guid? parentId, CancellationToken cancellationToken)
    {
        if (parentId is not { } id)
        {
            return;
        }

        var parent = (await profiles.ListAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false)).SingleOrDefault();
        if (parent is null || (profile is not null && parent.Id == profile.Id) || parent.ParentAgentProfileId is not null)
        {
            throw AgentCommissionsErrors.ParentRefused("Invalid parent agent.");
        }

        if (!string.Equals(agentType, AgentTypes.SubAgent, StringComparison.Ordinal))
        {
            throw AgentCommissionsErrors.ParentRefused("Only a sub-agent has a parent agent.");
        }

        if (profile is not null && await profiles.AnyAsync(p => p.ParentAgentProfileId == profile.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.ParentRefused("An agent with sub-agents cannot become a sub-agent.");
        }
    }
}
