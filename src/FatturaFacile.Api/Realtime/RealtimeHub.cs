// <copyright file="RealtimeHub.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Claims;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Realtime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FatturaFacile.Api.Realtime;

/// <summary>
/// The single server-to-client hub of the SPA. Clients never invoke methods on it: the server pushes the events named in
/// <see cref="RealtimeEventNames"/> to the groups tenant:{tenantId} and user:{userId}.
/// </summary>
/// <remarks>
/// Authentication is the Identity cookie (or bearer token) of the HTTP request that opens the connection. The tenant is the one
/// TenantContextMiddleware resolved for that request, so a connection can only join groups of a tenant the user belongs to.
/// Scale-out: with several API instances add a SignalR backplane (for example AddStackExchangeRedis on the
/// AddSignalR() builder in ApiHostRegistration); no code outside that registration needs to change.
/// </remarks>
[Authorize]
public sealed class RealtimeHub : Hub
{
    /// <inheritdoc/>
    public override async Task OnConnectedAsync()
    {
        var identity = ResolveIdentity(Context);
        if (identity is not { } resolved)
        {
            // No tenant membership resolved for this request: refuse instead of joining a wrong or empty group.
            Context.Abort();
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.Tenant(resolved.TenantId), Context.ConnectionAborted).ConfigureAwait(false);
        await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.User(resolved.UserId), Context.ConnectionAborted).ConfigureAwait(false);
        await base.OnConnectedAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Resolves the user and tenant of a connection.
    /// </summary>
    /// <param name="context">The connection context.</param>
    /// <returns>The identifiers, or <see langword="null"/> when the user or the tenant is unknown.</returns>
    internal static (Guid UserId, Guid TenantId)? ResolveIdentity(HubCallerContext context)
    {
        var tenant = context.GetHttpContext()?.Features.Get<TenantContext>();
        return tenant is not null && Guid.TryParse(context.User?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? (userId, tenant.Tenant.Id)
            : null;
    }
}
