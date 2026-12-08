// <copyright file="PollSdiChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Handles <see cref="PollSdiChannelCommand"/>.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="poller">Reads the channel.</param>
public sealed class PollSdiChannelCommandHandler(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    SdiChannelPoller poller)
    : IRequestHandler<PollSdiChannelCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(PollSdiChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenant = await SdiChannelManagers.RequireTenantAsync(tenants, memberships, tenantProvider, currentUser, cancellationToken).ConfigureAwait(false);
        poller.Poll(tenant);
        return Unit.Value;
    }
}
