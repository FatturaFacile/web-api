// <copyright file="DropshipmentAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Finds the dropshipments of the active tenant and company and applies the rules of the Laravel purchase order policy that
/// concern them: the VAT scheme is a tax decision, taken by owners, administrators, accountants, CFOs and procurement managers
/// only.
/// </summary>
/// <param name="dropships">The dropshipments.</param>
/// <param name="orders">The access to the purchase orders.</param>
/// <param name="memberships">The memberships of the users in the tenants.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class DropshipmentAccess(
    IRepository<PurchaseOrderDropship> dropships,
    PurchaseOrderAccess orders,
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenants)
{
    /// <summary>
    /// Gets the roles that may change the VAT scheme of a dropshipment.
    /// </summary>
    public static IReadOnlyList<string> VatDecisionRoles { get; } =
        [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant, "cfo", "procurement_manager"];

    /// <summary>
    /// Finds a dropshipment.
    /// </summary>
    /// <param name="id">The dropshipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked dropshipment.</returns>
    /// <exception cref="EntityNotFoundException">The dropshipment does not exist in the tenant or company (404).</exception>
    public Task<PurchaseOrderDropship> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Finds the supplier order of a dropshipment.
    /// </summary>
    /// <param name="dropship">The dropshipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked order.</returns>
    /// <exception cref="EntityNotFoundException">The order does not exist (404).</exception>
    public Task<PurchaseOrder> OrderOfAsync(PurchaseOrderDropship dropship, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dropship);
        return orders.RequireAsync(dropship.PurchaseOrderId, cancellationToken);
    }

    /// <summary>
    /// Requires a caller whose role in the tenant decides on taxes (Laravel policy "overrideVatScheme").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the caller is allowed.</returns>
    /// <exception cref="ForbiddenAccessException">The caller has another role (403).</exception>
    public Task RequireVatDecisionAsync(CancellationToken cancellationToken) => RequireVatDecisionCoreAsync(cancellationToken);

    private async Task<PurchaseOrderDropship> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await dropships.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DropshipmentErrors.Missing();

    private async Task RequireVatDecisionCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var tenantId = tenants.TenantId;
        if (userId is null || tenantId is null)
        {
            throw DropshipmentErrors.VatChangeForbidden();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => VatDecisionRoles.Contains(m.Role, StringComparer.Ordinal)))
        {
            throw DropshipmentErrors.VatChangeForbidden();
        }
    }
}
