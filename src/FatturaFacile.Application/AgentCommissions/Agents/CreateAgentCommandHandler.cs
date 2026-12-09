// <copyright file="CreateAgentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Handles <see cref="CreateAgentCommand"/>: one profile per sales representative.
/// </summary>
/// <param name="profiles">The agent profiles.</param>
/// <param name="references">The checks of the referenced records.</param>
/// <param name="parentGuard">The check of the parent agent.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateAgentCommandHandler(
    IRepository<AgentProfile> profiles,
    AgentCommissionReferences references,
    AgentParentGuard parentGuard,
    AgentReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAgentCommand, AgentDto>
{
    /// <inheritdoc/>
    public Task<AgentDto> Handle(CreateAgentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgentDto> HandleCoreAsync(CreateAgentCommand command, CancellationToken cancellationToken)
    {
        var representativeId = command.SalesRepresentativeId.Value!.Value;
        await references.RequireRepresentativeAsync(representativeId, cancellationToken).ConfigureAwait(false);
        if (await profiles.AnyAsync(p => p.SalesRepresentativeId == representativeId, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.RepresentativeAlreadyProfiled();
        }

        if (command.ParentAgentProfileId.Value is { } parent)
        {
            await references.RequireProfileAsync(parent, AgentCommissionsErrors.ParentInvalid, "parent_agent_profile_id", cancellationToken).ConfigureAwait(false);
        }

        var agentType = command.AgentType.Value!;
        await parentGuard.AssertAsync(profile: null, agentType, command.ParentAgentProfileId.Value, cancellationToken).ConfigureAwait(false);
        var profile = new AgentProfile(representativeId, agentType, command.FiscalRegime.Value!);
        command.ApplyTo(profile);
        await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(profile.Id, cancellationToken).ConfigureAwait(false);
    }
}
