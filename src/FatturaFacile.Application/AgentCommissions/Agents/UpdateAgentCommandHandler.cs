// <copyright file="UpdateAgentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Handles <see cref="UpdateAgentCommand"/>.
/// </summary>
/// <param name="references">The checks of the referenced records.</param>
/// <param name="parentGuard">The check of the parent agent.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateAgentCommandHandler(
    AgentCommissionReferences references,
    AgentParentGuard parentGuard,
    AgentReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAgentCommand, AgentDto>
{
    /// <inheritdoc/>
    public Task<AgentDto> Handle(UpdateAgentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgentDto> HandleCoreAsync(UpdateAgentCommand command, CancellationToken cancellationToken)
    {
        var profile = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (command.ParentAgentProfileId.Value is { } parent)
        {
            await references.RequireProfileAsync(parent, AgentCommissionsErrors.ParentInvalid, "parent_agent_profile_id", cancellationToken).ConfigureAwait(false);
        }

        var agentType = command.AgentType.Value ?? profile.AgentType;
        var parentId = command.ParentAgentProfileId.HasValue ? command.ParentAgentProfileId.Value : profile.ParentAgentProfileId;
        await parentGuard.AssertAsync(profile, agentType, parentId, cancellationToken).ConfigureAwait(false);
        command.ApplyTo(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(profile.Id, cancellationToken).ConfigureAwait(false);
    }
}
