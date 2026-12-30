// <copyright file="WorkspaceIntegrations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The connected workspaces of the company.</summary>
/// <param name="integrations">The integrations.</param>
/// <param name="vault">The token vault.</param>
/// <param name="chat">The chat platforms.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkspaceIntegrations(
    IRepository<WorkspaceIntegration> integrations,
    WorkspaceTokenVault vault,
    IWorkspaceChatGateway chat,
    TimeProvider clock)
{
    private const string Healthy = "healthy";

    private const string Failing = "failing";

    /// <summary>Gets an integration of the company.</summary>
    /// <param name="id">The integration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The company has none with this identifier.</exception>
    public async Task<WorkspaceIntegration> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await integrations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CollaborationWorkspaceErrors.IntegrationNotFound();

    /// <summary>Gets the active integration of a platform.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The company has not connected the platform.</exception>
    public async Task<WorkspaceIntegration> RequireActiveAsync(string platform, CancellationToken cancellationToken)
    {
        var matches = await integrations.ListAsync(i => i.PlatformType == platform && i.IsActive, cancellationToken).ConfigureAwait(false);
        return matches.Count > 0 ? matches[0] : throw CollaborationWorkspaceErrors.WorkspaceNotConnected();
    }

    /// <summary>Builds what the chat client needs.</summary>
    /// <param name="integration">The integration.</param>
    /// <returns>The connection.</returns>
    public WorkspaceConnection ConnectionOf(WorkspaceIntegration integration)
    {
        ArgumentNullException.ThrowIfNull(integration);
        return new WorkspaceConnection(integration.PlatformType, integration.ExternalWorkspaceId, vault.Open(integration.ProtectedTokens));
    }

    /// <summary>Checks the credentials and records the result; the caller saves.</summary>
    /// <param name="integration">The integration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckHealthAsync(WorkspaceIntegration integration, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integration);
        return CheckHealthCoreAsync(integration, cancellationToken);
    }

    private async Task CheckHealthCoreAsync(WorkspaceIntegration integration, CancellationToken cancellationToken)
    {
        // Google Workspace has no chat to call: its health is the switch of the integration.
        var error = WorkspacePlatforms.IsChat(integration.PlatformType)
            ? await chat.CheckAsync(ConnectionOf(integration), cancellationToken).ConfigureAwait(false)
            : null;
        var ok = WorkspacePlatforms.IsChat(integration.PlatformType) ? error is null : integration.IsActive;
        integration.LastHealthCheckAt = clock.GetUtcNow().UtcDateTime;
        integration.LastHealthStatus = ok ? Healthy : Failing;
        integration.LastHealthError = error is { Length: > WorkspaceIntegration.HealthErrorMaxLength } ? error[..WorkspaceIntegration.HealthErrorMaxLength] : error;
    }
}
