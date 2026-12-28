// <copyright file="IWorkspaceChatGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What the administration needs from a chat platform (Teams or Slack).</summary>
public interface IWorkspaceChatGateway
{
    /// <summary>Checks that the credentials still work.</summary>
    /// <param name="connection">The workspace.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Null when they work, otherwise the reason.</returns>
    public Task<string?> CheckAsync(WorkspaceConnection connection, CancellationToken cancellationToken);

    /// <summary>Lists the channels.</summary>
    /// <param name="connection">The workspace.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channels.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">The platform cannot be reached or refuses (502).</exception>
    public Task<IReadOnlyList<WorkspaceChannelDto>> ChannelsAsync(WorkspaceConnection connection, CancellationToken cancellationToken);
}
