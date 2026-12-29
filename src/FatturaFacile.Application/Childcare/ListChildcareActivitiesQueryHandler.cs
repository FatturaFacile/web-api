// <copyright file="ListChildcareActivitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the activities.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="activities">The activities.</param>
/// <param name="enrolments">The enrolments.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChildcareActivitiesQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareActivity> activities,
    IRepository<ChildcareActivityEnrolment> enrolments,
    IMapper mapper)
    : IRequestHandler<ListChildcareActivitiesQuery, IReadOnlyList<ChildcareActivityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareActivityDto>> Handle(ListChildcareActivitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareActivityDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var found = await activities.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(a => a.Id).ToList();
        var taken = (await enrolments.ListAsync(e => ids.Contains(e.ActivityId), cancellationToken).ConfigureAwait(false)).ToLookup(e => e.ActivityId);
        return
        [
            .. found.OrderBy(a => a.Weekday).ThenBy(a => a.StartsAt).ThenBy(a => a.Id).Select(a => mapper.Map<ChildcareActivityDto>(a) with
            {
                Enrolments = [.. taken[a.Id].OrderBy(e => e.ValidFrom).ThenBy(e => e.Id).Select(mapper.Map<ChildcareActivityEnrolmentDto>)],
            }),
        ];
    }
}
