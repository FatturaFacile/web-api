// <copyright file="ListWorkspaceChannelsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="ListWorkspaceChannelsQuery"/>.</summary>
/// <param name="workspaces">The connected workspaces.</param>
/// <param name="chat">The chat platforms.</param>
public sealed class ListWorkspaceChannelsQueryHandler(WorkspaceIntegrations workspaces, IWorkspaceChatGateway chat)
    : IRequestHandler<ListWorkspaceChannelsQuery, IReadOnlyList<WorkspaceChannelDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkspaceChannelDto>> Handle(ListWorkspaceChannelsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<IReadOnlyList<WorkspaceChannelDto>> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var integration = await workspaces.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return WorkspacePlatforms.IsChat(integration.PlatformType)
            ? await chat.ChannelsAsync(workspaces.ConnectionOf(integration), cancellationToken).ConfigureAwait(false)
            : [];
    }
}
