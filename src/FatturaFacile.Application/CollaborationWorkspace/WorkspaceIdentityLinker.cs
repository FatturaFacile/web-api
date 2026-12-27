// <copyright file="WorkspaceIdentityLinker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Links the personal account of a member (shared by the callback and the link routes).</summary>
/// <param name="states">The pending states.</param>
/// <param name="oauth">The providers.</param>
/// <param name="workspaces">The connected workspaces.</param>
/// <param name="identities">The linked accounts.</param>
/// <param name="vault">The token vault.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkspaceIdentityLinker(
    WorkspaceStates states,
    IWorkspaceOAuthGateway oauth,
    WorkspaceIntegrations workspaces,
    IRepository<WorkspaceUserIdentity> identities,
    WorkspaceTokenVault vault,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    private const string RefreshToken = "refresh_token";

    /// <summary>Redeems the code and stores the link. The account must be of the workspace the company connected.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="code">The authorisation code.</param>
    /// <param name="state">The state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identity.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The state or the code is refused.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The account is of another workspace.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">Nothing is connected, or another member holds the account.</exception>
    public async Task<WorkspaceUserIdentity> LinkAsync(string platform, string code, string state, CancellationToken cancellationToken)
    {
        var nonce = states.Redeem(state, platform, OAuthPurposes.Identity);
        var integration = await workspaces.RequireActiveAsync(platform, cancellationToken).ConfigureAwait(false);
        var result = await oauth.ExchangeAsync(new WorkspaceOAuthExchange(platform, OAuthPurposes.Identity, code, nonce), cancellationToken).ConfigureAwait(false)
            ?? throw CollaborationWorkspaceErrors.OAuthFailed();

        if (string.IsNullOrEmpty(result.ExternalUserId) || !string.Equals(result.WorkspaceId, integration.ExternalWorkspaceId, StringComparison.OrdinalIgnoreCase))
        {
            throw CollaborationWorkspaceErrors.WorkspaceMismatch();
        }

        var userId = states.Caller.GetUserId();
        var externalUserId = result.ExternalUserId;
        if (await identities.AnyAsync(i => i.PlatformType == platform && i.ExternalUserId == externalUserId && i.UserId != userId, cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationWorkspaceErrors.IdentityInUse();
        }

        var existing = await identities.ListAsync(i => i.UserId == userId && i.PlatformType == platform, cancellationToken).ConfigureAwait(false);
        var identity = existing.Count > 0 ? existing[0] : null;
        if (identity is null)
        {
            identity = new WorkspaceUserIdentity { UserId = userId, PlatformType = platform };
            await identities.AddAsync(identity, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            // Tokens of another account must not survive a change of account.
            if (!string.Equals(identity.ExternalUserId, externalUserId, StringComparison.Ordinal))
            {
                identity.ProtectedTokens = null;
                identity.HasCalendarAccess = false;
            }

            identities.Update(identity);
        }

        identity.ExternalUserId = externalUserId;
        identity.ExternalEmail = result.ExternalEmail;
        identity.VerifiedAt = clock.GetUtcNow().UtcDateTime;
        if (result.UserTokens.Count > 0)
        {
            identity.ProtectedTokens = vault.Merge(identity.ProtectedTokens, result.UserTokens);
            identity.HasCalendarAccess = vault.Open(identity.ProtectedTokens).ContainsKey(RefreshToken);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return identity;
    }
}
