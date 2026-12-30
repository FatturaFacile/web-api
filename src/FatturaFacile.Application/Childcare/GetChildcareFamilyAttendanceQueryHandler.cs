// <copyright file="GetChildcareFamilyAttendanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="GetChildcareFamilyAttendanceQuery"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetChildcareFamilyAttendanceQueryHandler(
    ChildcareFamilyAccess family,
    IRepository<ChildcareAttendance> attendances,
    IMapper mapper)
    : IRequestHandler<GetChildcareFamilyAttendanceQuery, IReadOnlyList<ChildcareFamilyAttendanceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareFamilyAttendanceDto>> Handle(GetChildcareFamilyAttendanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareFamilyAttendanceDto>> HandleCoreAsync(GetChildcareFamilyAttendanceQuery request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var child = await family.ChildAsync(guardian.Id, request.ChildId, cancellationToken).ConfigureAwait(false);
        _ = ChildcareClock.TryParseMonth(request.Month, out var start);
        var end = start.AddMonths(1).AddDays(-1);
        var found = await attendances
            .ListAsync(a => a.ChildId == child.Id && a.Date >= start && a.Date <= end, cancellationToken)
            .ConfigureAwait(false);
        return [.. found.OrderBy(a => a.Date).Select(mapper.Map<ChildcareFamilyAttendanceDto>)];
    }
}
