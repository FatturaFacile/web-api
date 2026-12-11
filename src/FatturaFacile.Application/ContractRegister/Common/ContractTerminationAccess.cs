// <copyright file="ContractTerminationAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// Decides who can terminate a contract (Laravel gate "contracts.terminate"): terminating is final, so only owners, administrators
/// and accountants can, plus the manager of that kind of contract (the procurement manager for a supplier contract).
/// </summary>
/// <param name="memberships">The memberships of the companies.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenants">The active company.</param>
public sealed class ContractTerminationAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private const string ProcurementManager = "procurement_manager";

    private static readonly string[] Everyone = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];

    /// <summary>Checks that the signed-in user can terminate a contract of the kind.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the user is accepted.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user cannot terminate.</exception>
    public async Task RequireAsync(string kind, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var tenantId = tenants.TenantId;
        if (userId is null || tenantId is null)
        {
            throw ContractRegisterErrors.TerminateForbidden();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var supplier = string.Equals(kind, ContractKinds.Supplier, StringComparison.Ordinal);
        if (!rows.Any(m => Allowed(m.Role, supplier)))
        {
            throw ContractRegisterErrors.TerminateForbidden();
        }
    }

    private static bool Allowed(string role, bool supplier) =>
        Everyone.Contains(role, StringComparer.Ordinal) || (supplier && string.Equals(role, ProcurementManager, StringComparison.Ordinal));
}
