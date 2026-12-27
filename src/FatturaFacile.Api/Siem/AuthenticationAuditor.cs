// <copyright file="AuthenticationAuditor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace FatturaFacile.Api.Siem;

/// <summary>Records the authentication events of an account in the access audit log.</summary>
/// <param name="users">The accounts.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="recorder">The access audit log.</param>
public sealed class AuthenticationAuditor(UserManager<ApplicationUser> users, IRepository<TenantMembership> memberships, AccessAuditRecorder recorder)
{
    /// <summary>Records an event.</summary>
    /// <param name="eventType">One of <see cref="Domain.Siem.AccessEventTypes"/>.</param>
    /// <param name="account">The account identifier or e-mail, if known.</param>
    /// <param name="method">The authentication method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RecordAsync(string eventType, (Guid? Id, string? Email) account, string method, CancellationToken cancellationToken)
    {
        ApplicationUser? user = null;
        if (account.Id is { } id)
        {
            user = await users.FindByIdAsync(id.ToString("D")).ConfigureAwait(false);
        }
        else if (!string.IsNullOrWhiteSpace(account.Email))
        {
            user = await users.FindByEmailAsync(account.Email).ConfigureAwait(false);
        }

        var tenantId = user?.ActiveTenantId;
        var administrator = user?.IsPlatformAdmin == true;
        if (!administrator && user is not null && tenantId is { } tenant)
        {
            var userId = user.Id;
            administrator = await memberships
                .AnyAsync(m => m.TenantId == tenant && m.UserId == userId && (m.Role == TenantRoles.Owner || m.Role == TenantRoles.Admin), cancellationToken)
                .ConfigureAwait(false);
        }

        await recorder.RecordAsync(
            new AccessAttempt(eventType)
            {
                TenantId = tenantId,
                UserId = user?.Id,
                Email = account.Email,
                IsSysadminAction = administrator,
                Metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["method"] = method },
            },
            cancellationToken).ConfigureAwait(false);
    }
}
