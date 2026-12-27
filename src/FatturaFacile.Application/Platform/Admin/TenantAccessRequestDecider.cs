// <copyright file="TenantAccessRequestDecider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Governance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The first steps the three decisions on a <see cref="TenantAccessRequest"/> (approve, move, reject) have in common:
/// load the decidable request and give the requester access to a company.
/// </summary>
/// <param name="requests">The access request repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="directory">The platform directory.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="segregation">The segregation of duties rules.</param>
public sealed class TenantAccessRequestDecider(
    IRepository<TenantAccessRequest> requests,
    IRepository<TenantMembership> memberships,
    IPlatformAdminDirectory directory,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    GovernanceSod segregation)
{
    /// <summary>
    /// Gets the platform administrator taking the decision.
    /// </summary>
    /// <returns>The identifier of the current user.</returns>
    /// <exception cref="UnauthenticatedException">Nobody is signed in.</exception>
    public Guid Administrator() => currentUser.UserId ?? throw new UnauthenticatedException();

    /// <summary>
    /// Gets the current instant.
    /// </summary>
    /// <returns>The current instant (UTC).</returns>
    public DateTime Now() => clock.UtcNow;

    /// <summary>
    /// Loads a request that can still be decided.
    /// </summary>
    /// <param name="requestId">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request and its requester.</returns>
    /// <exception cref="EntityNotFoundException">The request does not exist (404).</exception>
    /// <exception cref="ConflictException">The request was decided already or the requester has not verified the e-mail address (409).</exception>
    public async Task<(TenantAccessRequest Request, AdminAccount Account)> LoadDecidableAsync(Guid requestId, CancellationToken cancellationToken)
    {
        var request = await requests.GetByIdAsync(requestId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.AccessRequestNotFound, "The access request does not exist.", parameters: null);
        var account = await directory.FindUserAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        return !request.IsPending || account is null || account.EmailVerifiedAt is null
            ? throw new ConflictException(AdminErrors.AccessRequestNotDecidable, "The request has already been handled, or the user has not confirmed the email address yet.")
            : (request, account);
    }

    /// <summary>
    /// Adds the requester to the company when it is not a member yet and marks the request approved.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="role">The role of a new member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the membership is tracked.</returns>
    public Task GrantAccessAsync(TenantAccessRequest request, Guid tenantId, string role, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GrantAccessCoreAsync(request, tenantId, role, cancellationToken);
    }

    private async Task GrantAccessCoreAsync(TenantAccessRequest request, Guid tenantId, string role, CancellationToken cancellationToken)
    {
        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == request.UserId, cancellationToken).ConfigureAwait(false))
        {
            await segregation.ReviewAssignmentAsync(tenantId, request.UserId, role, [], cancellationToken).ConfigureAwait(false);
            await memberships.AddAsync(new TenantMembership(tenantId, request.UserId, role), cancellationToken).ConfigureAwait(false);
        }

        request.Approve(tenantId, Administrator(), Now());
    }
}
