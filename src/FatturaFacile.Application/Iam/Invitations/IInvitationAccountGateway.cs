// <copyright file="IInvitationAccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// The account operations needed to accept an invitation, implemented over ASP.NET Core Identity in Infrastructure.
/// </summary>
public interface IInvitationAccountGateway
{
    /// <summary>
    /// Creates an active account.
    /// </summary>
    /// <param name="request">The account to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<AccountCreationResult> CreateAsync(NewAccountRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Makes a tenant the preferred tenant of an account that has none yet.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the account is updated.</returns>
    public Task AdoptTenantIfNoneAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken);
}
