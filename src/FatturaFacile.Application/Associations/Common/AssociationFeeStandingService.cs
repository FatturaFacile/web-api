// <copyright file="AssociationFeeStandingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Computes the fee standing ("settled", "attention", "overdue") of an association member.
/// </summary>
/// <param name="assignments">The fee assignment repository.</param>
/// <param name="instalments">The fee instalment repository.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class AssociationFeeStandingService(
    IRepository<AssociationFeeAssignment> assignments,
    IRepository<AssociationFeeInstalment> instalments,
    TimeProvider timeProvider)
{
    /// <summary>Standing value when all active fees are settled.</summary>
    public const string Settled = "settled";

    /// <summary>Standing value when no fees are assigned or an instalment is partially paid.</summary>
    public const string Attention = "attention";

    /// <summary>Standing value when any unsettled instalment is past due.</summary>
    public const string Overdue = "overdue";

    /// <summary>
    /// Computes the fee standing of several members at once.
    /// </summary>
    /// <param name="memberIds">The members.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The standing of each member.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> GetStandingsAsync(IReadOnlyList<Guid> memberIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(memberIds);
        return GetStandingsCoreAsync(memberIds, cancellationToken);
    }

    /// <summary>
    /// Computes the fee standing of a member.
    /// </summary>
    /// <param name="memberId">The member identifier.</param>
    /// <param name="courseId">Optional course filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>"settled", "attention", or "overdue".</returns>
    public async Task<string> GetStandingAsync(
        Guid memberId,
        Guid? courseId = null,
        CancellationToken cancellationToken = default)
    {
        var activeAssignments = await assignments.ListAsync(
            a => a.MemberId == memberId && a.Status == AssociationFeeAssignment.ActiveStatus && (courseId == null || a.CourseId == courseId),
            cancellationToken).ConfigureAwait(false);

        if (activeAssignments.Count == 0)
        {
            return Attention;
        }

        var assignmentIds = activeAssignments.Select(a => a.Id).ToHashSet();
        var memberInstalments = await instalments.ListAsync(
            i => assignmentIds.Contains(i.FeeAssignmentId) && i.Status != AssociationFeeInstalment.CancelledStatus,
            cancellationToken).ConfigureAwait(false);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var unsettled = memberInstalments
            .Where(i => string.Equals(i.Status, AssociationFeeInstalment.OpenStatus, StringComparison.Ordinal)
                || string.Equals(i.Status, AssociationFeeInstalment.PartialStatus, StringComparison.Ordinal))
            .ToList();

        if (unsettled.Exists(i => i.DueOn < today))
        {
            return Overdue;
        }

        var hasPartial = unsettled.Exists(i => string.Equals(i.Status, AssociationFeeInstalment.PartialStatus, StringComparison.Ordinal));
        return hasPartial ? Attention : Settled;
    }

    private static string Standing(IReadOnlyList<AssociationFeeInstalment> schedule, DateOnly today)
    {
        var unsettled = schedule
            .Where(i => string.Equals(i.Status, AssociationFeeInstalment.OpenStatus, StringComparison.Ordinal)
                || string.Equals(i.Status, AssociationFeeInstalment.PartialStatus, StringComparison.Ordinal))
            .ToList();

        var partial = unsettled.Exists(i => string.Equals(i.Status, AssociationFeeInstalment.PartialStatus, StringComparison.Ordinal));
        var open = partial ? Attention : Settled;
        return unsettled.Exists(i => i.DueOn < today) ? Overdue : open;
    }

    private async Task<IReadOnlyDictionary<Guid, string>> GetStandingsCoreAsync(IReadOnlyList<Guid> memberIds, CancellationToken cancellationToken)
    {
        var active = await assignments.ListAsync(
            a => memberIds.Contains(a.MemberId) && a.Status == AssociationFeeAssignment.ActiveStatus,
            cancellationToken).ConfigureAwait(false);
        var assignmentIds = active.Select(a => a.Id).ToList();
        var schedule = (await instalments.ListAsync(
                i => assignmentIds.Contains(i.FeeAssignmentId) && i.Status != AssociationFeeInstalment.CancelledStatus,
                cancellationToken).ConfigureAwait(false))
            .ToLookup(i => i.FeeAssignmentId);
        var held = active.ToLookup(a => a.MemberId, a => a.Id);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        return memberIds.Distinct().ToDictionary(
            id => id,
            id => held.Contains(id) ? Standing([.. held[id].SelectMany(a => schedule[a])], today) : Attention);
    }
}
