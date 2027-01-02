// <copyright file="ListShiftsNeedingAttentionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>Finds the shifts that still need somebody, the earliest first.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="availabilities">The availabilities.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ListShiftsNeedingAttentionQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationShift> shifts,
    IRepository<AssociationShiftAssignment> assignments,
    IRepository<AssociationShiftAvailability> availabilities,
    TimeProvider timeProvider)
    : IRequestHandler<ListShiftsNeedingAttentionQuery, IReadOnlyList<ShiftAttentionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ShiftAttentionDto>> Handle(ListShiftsNeedingAttentionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ShiftAttentionDto>> HandleCoreAsync(ListShiftsNeedingAttentionQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var from = timeProvider.GetUtcNow().UtcDateTime;
        var to = from.AddDays(Math.Clamp(request.Days ?? 7, 1, 90));
        var planned = await shifts
            .ListAsync(s => s.Status == ShiftRules.Planned && s.StartsAt >= from && s.StartsAt <= to, cancellationToken)
            .ConfigureAwait(false);
        var ids = planned.Select(s => s.Id).ToList();
        var held = (await assignments.ListAsync(a => ids.Contains(a.ShiftId), cancellationToken).ConfigureAwait(false)).ToLookup(a => a.ShiftId);
        var offered = (await availabilities.ListAsync(a => ids.Contains(a.ShiftId), cancellationToken).ConfigureAwait(false)).ToLookup(a => a.ShiftId);
        var result = new List<ShiftAttentionDto>();
        foreach (var shift in planned.OrderBy(s => s.StartsAt))
        {
            var own = held[shift.Id].ToList();
            var coverage = ShiftMapping.Coverage(shift, own, offered[shift.Id]);
            if (coverage.Missing == 0 && coverage.SubstitutionsRequested == 0)
            {
                continue;
            }

            var on = own.OrderBy(a => string.Equals(a.Status, ShiftRules.SubstitutionRequested, StringComparison.Ordinal) ? 0 : 1)
                .ThenBy(a => a.CreatedAt)
                .Select(ShiftMapping.ToDto)
                .ToList();
            result.Add(new ShiftAttentionDto(ShiftMapping.ToDto(shift), coverage, on));
        }

        return result;
    }
}
