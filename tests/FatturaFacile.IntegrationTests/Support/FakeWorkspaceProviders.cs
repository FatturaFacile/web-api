// <copyright file="FakeWorkspaceProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Stands in for the platforms: what it answers is set by the test.</summary>
public sealed class FakeWorkspaceProviders : IWorkspaceOAuthGateway, IWorkspaceChatGateway
{
    /// <summary>Gets or sets the answer to the next code; null is a refusal.</summary>
    public WorkspaceOAuthResult? Result { get; set; }

    /// <summary>Gets or sets why the credentials fail; null when they work.</summary>
    public string? HealthError { get; set; }

    /// <summary>Gets or sets a value indicating whether the channel list fails.</summary>
    public bool ChannelsFail { get; set; }

    /// <inheritdoc/>
    public Task<WorkspaceOAuthResult?> ExchangeAsync(WorkspaceOAuthExchange exchange, CancellationToken cancellationToken) => Task.FromResult(Result);

    /// <inheritdoc/>
    public Task<string?> CheckAsync(WorkspaceConnection connection, CancellationToken cancellationToken) => Task.FromResult(HealthError);

    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkspaceChannelDto>> ChannelsAsync(WorkspaceConnection connection, CancellationToken cancellationToken) =>
        ChannelsFail
            ? throw new UpstreamFailureException("collab_ws_platform_unreachable", "Down.")
            : Task.FromResult<IReadOnlyList<WorkspaceChannelDto>>([new WorkspaceChannelDto { Id = "C1", Name = "#general" }]);
}
