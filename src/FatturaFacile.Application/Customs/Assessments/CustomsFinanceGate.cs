// <copyright file="CustomsFinanceGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Posting to the ledger is an accounting act, whatever the access to the module (Laravel "CustomsPolicy").</summary>
/// <param name="memberships">The company memberships.</param>
/// <param name="user">The caller.</param>
/// <param name="tenant">The active company.</param>
public sealed class CustomsFinanceGate(IRepository<TenantMembership> memberships, ICurrentUserService user, ITenantProvider tenant)
{
    private static readonly string[] Roles = ["owner", "admin", "accountant"];

    private static readonly string[] Permissions = ["*", "gl.*", "customs.ledger"];

    /// <summary>Refuses a caller who is not finance.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The caller is not finance.</exception>
    public async Task RequireAsync(CancellationToken cancellationToken)
    {
        if (user.UserId is { } userId && tenant.TenantId is { } tenantId)
        {
            var found = await memberships
                .ListAsync(m => m.UserId == userId && m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken)
                .ConfigureAwait(false);
            if (found.Count > 0 && (Roles.Contains(found[0].Role, StringComparer.Ordinal) || Permissions.Any(found[0].Permissions.Contains)))
            {
                return;
            }
        }

        throw CustomsErrors.LedgerForbidden();
    }
}
