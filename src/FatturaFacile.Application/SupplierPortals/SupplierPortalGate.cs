// <copyright file="SupplierPortalGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Decisions that need more than write access to the module (Laravel "SupplierPortalPolicy").</summary>
/// <param name="memberships">The company memberships.</param>
/// <param name="user">The caller.</param>
/// <param name="tenant">The active company.</param>
public sealed class SupplierPortalGate(IRepository<TenantMembership> memberships, ICurrentUserService user, ITenantProvider tenant)
{
    /// <summary>Only owners, administrators, purchasing and procurement managers decide the change proposals of the suppliers.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireOrderDecisionAsync(CancellationToken cancellationToken) =>
        RequireAsync(["owner", "admin", "purchasing", "procurement_manager"], ["*", "supplier_portal.orders_decide", "supplier_portal.*"], cancellationToken);

    /// <summary>Approving, rejecting and blocking a supplier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireSupplierDecisionAsync(CancellationToken cancellationToken) =>
        RequireAsync(["owner", "admin", "procurement_manager"], ["*", "supplier_portal.approve", "supplier_portal.*"], cancellationToken);

    /// <summary>Confirming, approving and rejecting a bank detail change.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireBankDecisionAsync(CancellationToken cancellationToken) =>
        RequireAsync(["owner", "admin", "accountant"], ["*", "supplier_portal.bank_approve", "supplier_portal.*"], cancellationToken);

    /// <summary>Granting and revoking an emergency override of the compliance block.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireOverrideAsync(CancellationToken cancellationToken) =>
        RequireAsync(["owner", "admin", "procurement_manager"], ["*", "supplier_portal.compliance_override", "supplier_portal.*"], cancellationToken);

    /// <summary>Changing the weights and thresholds of the vendor rating.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireRatingProfileAsync(CancellationToken cancellationToken) =>
        RequireAsync(["owner", "admin", "procurement_manager"], ["*", "supplier_portal.vendor_rating_manage", "supplier_portal.*"], cancellationToken);

    /// <summary>Requires a role that approves, suspends and ends self-billing agreements.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireSelfBillingApprovalAsync(CancellationToken cancellationToken) =>
        RequireAsync(["owner", "admin", "accountant", "procurement_manager"], ["*", "supplier_portal.self_billing_approve", "supplier_portal.*"], cancellationToken);

    /// <summary>Requires a role that issues and cancels self-billed documents.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireSelfBillingIssueAsync(CancellationToken cancellationToken) =>
        RequireAsync(["owner", "admin", "accountant"], ["*", "supplier_portal.self_billing_issue", "supplier_portal.*"], cancellationToken);

    private async Task RequireAsync(string[] roles, string[] permissions, CancellationToken cancellationToken)
    {
        if (user.UserId is { } userId && tenant.TenantId is { } tenantId)
        {
            var found = await memberships
                .ListAsync(m => m.UserId == userId && m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken)
                .ConfigureAwait(false);
            if (found.Count > 0 && (roles.Contains(found[0].Role, StringComparer.Ordinal) || permissions.Any(found[0].Permissions.Contains)))
            {
                return;
            }
        }

        throw new ForbiddenAccessException("supplier_portal.errors.decision_forbidden", "Your role does not allow this decision.");
    }
}
