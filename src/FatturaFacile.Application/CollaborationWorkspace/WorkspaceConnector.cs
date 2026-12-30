// <copyright file="WorkspaceConnector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Connects the workspace of the company.</summary>
/// <param name="states">The pending states.</param>
/// <param name="oauth">The providers.</param>
/// <param name="workspaces">The connected workspaces.</param>
/// <param name="integrations">The integrations.</param>
/// <param name="vault">The token vault.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WorkspaceConnector(
    WorkspaceStates states,
    IWorkspaceOAuthGateway oauth,
    WorkspaceIntegrations workspaces,
    IRepository<WorkspaceIntegration> integrations,
    WorkspaceTokenVault vault,
    IUnitOfWork unitOfWork)
{
    /// <summary>Redeems the code, stores the workspace as the integration of the platform and checks it.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="code">The authorisation code.</param>
    /// <param name="state">The state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The integration.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The state or the code is refused.</exception>
    public async Task<WorkspaceIntegration> ConnectAsync(string platform, string code, string state, CancellationToken cancellationToken)
    {
        var nonce = states.Redeem(state, platform, OAuthPurposes.Workspace);
        var result = await oauth.ExchangeAsync(new WorkspaceOAuthExchange(platform, OAuthPurposes.Workspace, code, nonce), cancellationToken).ConfigureAwait(false);
        if (result is null || result.WorkspaceId.Length == 0)
        {
            throw CollaborationWorkspaceErrors.OAuthFailed();
        }

        var integration = await SaveAsync(platform, result, cancellationToken).ConfigureAwait(false);
        await workspaces.CheckHealthAsync(integration, cancellationToken).ConfigureAwait(false);
        integrations.Update(integration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return integration;
    }

    private async Task<WorkspaceIntegration> SaveAsync(string platform, WorkspaceOAuthResult result, CancellationToken cancellationToken)
    {
        var existing = await integrations.ListAsync(i => i.PlatformType == platform, cancellationToken).ConfigureAwait(false);
        var integration = existing.Count > 0 ? existing[0] : null;
        if (integration is null)
        {
            integration = new WorkspaceIntegration { PlatformType = platform };
            await integrations.AddAsync(integration, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            // Nothing of the previous workspace survives a change of workspace.
            if (!string.Equals(integration.ExternalWorkspaceId, result.WorkspaceId, StringComparison.OrdinalIgnoreCase))
            {
                integration.BotUserId = null;
                integration.DefaultAlertsChannelId = null;
                integration.ProtectedTokens = null;
            }

            integrations.Update(integration);
        }

        integration.ExternalWorkspaceId = result.WorkspaceId;
        integration.ExternalWorkspaceName = result.WorkspaceName;
        integration.BotUserId = result.BotUserId ?? integration.BotUserId;
        integration.IsActive = true;
        integration.ConnectedByUserId = states.Caller.GetUserId();
        integration.ProtectedTokens = vault.Merge(integration.ProtectedTokens, result.WorkspaceTokens);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return integration;
    }
}
