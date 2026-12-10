// <copyright file="InventoryCountGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The authorization of the count workflow (the legacy "InventoryCountSessionPolicy"): which user may do what to a session in its
/// current status. The tenant check is the tenant query filter, which hides the sessions of other tenants.
/// </summary>
/// <param name="access">The roles of the current user.</param>
public sealed class InventoryCountGuard(InventoryManagerAccess access)
{
    /// <summary>
    /// Requires that counts can still be recorded on the session ("recordCount" and "recount").
    /// </summary>
    /// <param name="session">The session.</param>
    /// <exception cref="ForbiddenAccessException">The session is not in progress or a workflow locked it.</exception>
    public static void EnsureCountable(InventoryCountSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (!session.AcceptsCounts())
        {
            throw InventoryCountErrors.Denied();
        }
    }

    /// <summary>
    /// Requires an owner or admin and a session in progress that no workflow locked ("reconcile").
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may submit the differences.</returns>
    public Task EnsureReconcileAsync(InventoryCountSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return RequireManagerAsync(session.AcceptsCounts(), cancellationToken);
    }

    /// <summary>
    /// Requires a session waiting for approval and the approver of the level: the manager for level 1, the finance approver otherwise
    /// ("approveLevel").
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="level">The approval level.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may decide the level.</returns>
    public Task EnsureApproverAsync(InventoryCountSession session, int level, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return RequireApproverAsync(string.Equals(session.Status, InventoryCountSession.PendingApproval, StringComparison.Ordinal), level, cancellationToken);
    }

    /// <summary>
    /// Requires an owner, admin or finance approver ("viewVariance").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may see the reconciliation.</returns>
    /// <exception cref="ForbiddenAccessException">The user is neither a manager nor a finance approver.</exception>
    public async Task EnsureVarianceViewerAsync(CancellationToken cancellationToken)
    {
        var allowed = await access.IsManagerAsync(cancellationToken).ConfigureAwait(false)
            || await access.IsFinanceApproverAsync(cancellationToken).ConfigureAwait(false);
        if (!allowed)
        {
            throw InventoryCountErrors.Denied();
        }
    }

    /// <summary>
    /// Requires an owner or admin and an open session ("administer": freeze, unfreeze, assign).
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may administer the session.</returns>
    public Task EnsureAdministratorAsync(InventoryCountSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return RequireManagerAsync(session.IsOpen(), cancellationToken);
    }

    /// <summary>
    /// Requires an owner or admin and a session in progress that no workflow locked ("cancel").
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may cancel the session.</returns>
    public Task EnsureCancellerAsync(InventoryCountSession session, CancellationToken cancellationToken) => EnsureReconcileAsync(session, cancellationToken);

    private async Task RequireManagerAsync(bool statusAllows, CancellationToken cancellationToken)
    {
        if (!statusAllows || !await access.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw InventoryCountErrors.Denied();
        }
    }

    private async Task RequireApproverAsync(bool waitingForApproval, int level, CancellationToken cancellationToken)
    {
        var allowed = waitingForApproval && (level == 1
            ? await access.IsManagerAsync(cancellationToken).ConfigureAwait(false)
            : await access.IsFinanceApproverAsync(cancellationToken).ConfigureAwait(false));
        if (!allowed)
        {
            throw InventoryCountErrors.Denied();
        }
    }
}
