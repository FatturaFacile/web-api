// <copyright file="ListFeeAssignmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Handles <see cref="ListFeeAssignmentsQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="grid">The grid.</param>
public sealed class ListFeeAssignmentsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeAssignment> assignments,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IGridQuery grid)
    : IRequestHandler<ListFeeAssignmentsQuery, GridResult<FeeAssignmentDto>>
{
    private static readonly GridColumnMap<AssociationFeeAssignment> Columns = new GridColumnMap<AssociationFeeAssignment>()
        .Add("created_at", x => x.CreatedAt)
        .Add("starts_on", x => x.StartsOn)
        .Add("net_amount", x => x.NetAmount)
        .Add("description", x => x.Description)
        .Add("status", x => x.Status)
        .Add("member_id", x => x.MemberId)
        .Add("course_id", x => x.CourseId);

    /// <inheritdoc/>
    public Task<GridResult<FeeAssignmentDto>> Handle(ListFeeAssignmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FeeAssignmentDto>> HandleCoreAsync(ListFeeAssignmentsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var source = assignments.Query();
        if (request.MemberId is { } memberId)
        {
            source = source.Where(a => a.MemberId == memberId);
        }

        if (request.CourseId is { } courseId)
        {
            source = source.Where(a => a.CourseId == courseId);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            source = source.Where(a => a.Status == request.Status);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);

        var rows = result.Page?.Items ?? [];
        var ids = rows.Select(a => a.Id).ToList();
        var schedule = ids.Count == 0 ? [] : await instalments.ListAsync(i => ids.Contains(i.FeeAssignmentId), cancellationToken).ConfigureAwait(false);
        var memberIds = rows.Select(a => a.MemberId).Distinct().ToList();
        var people = memberIds.Count == 0 ? [] : await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var contactIds = people.Select(m => m.ContactId).Distinct().ToList();
        var cards = contactIds.Count == 0 ? [] : await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var names = cards.ToDictionary(c => c.Id, c => c.DisplayName);
        var byMember = people.ToDictionary(m => m.Id, m => new FeeMemberDto(m.Id, m.ContactId, names.GetValueOrDefault(m.ContactId) ?? string.Empty));
        var byAssignment = schedule.ToLookup(i => i.FeeAssignmentId);
        return result.Map(a => FeeAssignmentMapping.ToDto(a, byAssignment[a.Id]) with { Member = byMember.GetValueOrDefault(a.MemberId) });
    }
}
