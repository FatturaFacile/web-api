// <copyright file="WorkflowRemoteApprovalGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>
/// The door of the public approval page: the secret of the link is the credential and names the company of the request.
/// An unknown, used or expired link is gone; a signed-in user must be the approver the link was issued to.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="tokens">The tokens of the company.</param>
/// <param name="tenants">The company of the request.</param>
/// <param name="currentUser">The signed-in user, when there is one.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkflowRemoteApprovalGate(
    ICrossTenantReader<WorkflowApprovalToken> crossTenant,
    IRepository<WorkflowApprovalToken> tokens,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Opens a link without using it and makes its company the company of the request.</summary>
    /// <param name="secret">The secret of the link.</param>
    /// <param name="action">The action the caller asks for, when one is named.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The token.</returns>
    /// <exception cref="GoneException">The link is unknown, used or expired.</exception>
    /// <exception cref="ForbiddenAccessException">The link is of another user or another decision.</exception>
    public async Task<WorkflowApprovalToken> OpenAsync(string? secret, string? action, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(secret))
        {
            throw WorkflowErrors.LinkInvalid();
        }

        var hash = WorkflowApprovalSecrets.Hash(secret.Trim());
        var found = await crossTenant.ListAsync(t => t.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is not { } tenantId)
        {
            throw WorkflowErrors.LinkInvalid();
        }

        tenants.SetTenant(tenantId);
        var token = await tokens.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.LinkInvalid();
        EnsureUsable(token, action);
        return token;
    }

    private void EnsureUsable(WorkflowApprovalToken token, string? action)
    {
        if (token.UsedAt is not null)
        {
            throw WorkflowErrors.LinkUsed();
        }

        if (token.ExpiresAt < clock.UtcNow)
        {
            throw WorkflowErrors.LinkExpired();
        }

        if (currentUser.UserId is { } signedIn && signedIn != token.AuthorizedUserId)
        {
            throw WorkflowErrors.LinkOfAnotherUser();
        }

        if (!string.IsNullOrEmpty(action) && !string.Equals(token.ActionType, action, StringComparison.OrdinalIgnoreCase))
        {
            throw WorkflowErrors.LinkWrongAction();
        }
    }
}
