// <copyright file="LmApprovalAuthority.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Decides who may decide an approval step: the designated approver, a member with the role of a role step, the owners,
/// administrators and human resources for a line manager step without a designated manager, or a substitute with an active
/// delegation from one of those.
/// </summary>
/// <param name="delegations">The delegations.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
public sealed class LmApprovalAuthority(IRepository<LmApprovalDelegation> delegations, LmActors actors, TimeProvider clock)
{
    private static readonly string[] ManagerFallbackRoles = [TenantRoles.Owner, TenantRoles.Admin, LmApproverRoles.Hr];

    /// <summary>Tells whether a user may decide a step, directly or as a substitute.</summary>
    /// <param name="step">The step.</param>
    /// <param name="userId">The user.</param>
    /// <param name="role">The role of the user in the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<LmStepAuthority> AuthoriseAsync(LmRequestApprovalStep step, Guid userId, string? role, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(step);
        return AuthoriseCoreAsync(step, userId, role, cancellationToken);
    }

    private static bool IsDirect(LmRequestApprovalStep step, Guid userId, string? role) =>
        string.Equals(step.ApproverKind, LmApproverKinds.Role, StringComparison.Ordinal)
            ? role is not null && string.Equals(role, step.ApproverRole, StringComparison.Ordinal)
            : IsDirectUser(step, userId, role);

    private static bool IsDirectUser(LmRequestApprovalStep step, Guid userId, string? role) =>
        step.ApproverUserId is { } approver
            ? approver == userId
            : string.Equals(step.ApproverKind, LmApproverKinds.LineManager, StringComparison.Ordinal) && role is not null && ManagerFallbackRoles.Contains(role, StringComparer.Ordinal);

    private async Task<LmStepAuthority> AuthoriseCoreAsync(LmRequestApprovalStep step, Guid userId, string? role, CancellationToken cancellationToken)
    {
        if (IsDirect(step, userId, role))
        {
            return LmStepAuthority.Direct;
        }

        var designated = step.ApproverUserId;

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var mine = await delegations.ListAsync(x => x.DelegateUserId == userId && x.RevokedAt == null && x.ValidFrom <= today && x.ValidTo >= today, cancellationToken).ConfigureAwait(false);
        foreach (var delegation in mine)
        {
            var covers = string.Equals(step.ApproverKind, LmApproverKinds.Role, StringComparison.Ordinal)
                ? string.Equals(await actors.RoleOfAsync(delegation.DelegatorUserId, cancellationToken).ConfigureAwait(false), step.ApproverRole, StringComparison.Ordinal)
                : designated == delegation.DelegatorUserId;
            if (covers)
            {
                return LmStepAuthority.OnBehalfOf(delegation.DelegatorUserId);
            }
        }

        return LmStepAuthority.None;
    }
}
