// <copyright file="ListApprovalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Approvals;

/// <summary>
/// Handles <see cref="ListApprovalsQuery"/>.
/// </summary>
/// <param name="approvals">The approval workflow gateway.</param>
/// <param name="memberships">The members of the companies.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="tenant">The current company.</param>
public sealed class ListApprovalsQueryHandler(IMobileApprovalGateway approvals, IRepository<TenantMembership> memberships, ICurrentUserService user, ITenantProvider tenant)
    : IRequestHandler<ListApprovalsQuery, MobileApprovalPage>
{
    /// <inheritdoc/>
    public Task<MobileApprovalPage> Handle(ListApprovalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MobileApprovalPage> HandleCoreAsync(ListApprovalsQuery request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        var tenantId = tenant.TenantId;
        var membership = (await memberships.ListAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        IReadOnlyCollection<string> roles = membership is null ? [] : [membership.Role.ToLowerInvariant()];
        return await approvals.ListPendingAsync(userId, roles, request.Page, request.PerPage, cancellationToken).ConfigureAwait(false);
    }
}
