// <copyright file="RosterPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Builds the shifts and swap requests the roster endpoints return.</summary>
/// <param name="templates">The templates.</param>
/// <param name="assignments">The assignments.</param>
public sealed class RosterPresenter(IRepository<RosterShiftTemplate> templates, IRepository<RosterShiftAssignment> assignments)
{
    /// <summary>Builds the view of a shift.</summary>
    /// <param name="shift">The shift.</param>
    /// <param name="template">The template of the shift.</param>
    /// <param name="includeCost">Whether the labour cost is shown; employees never see it.</param>
    /// <returns>The view.</returns>
    public static RosterAssignmentDto ViewOf(RosterShiftAssignment shift, RosterShiftTemplate? template, bool includeCost)
    {
        ArgumentNullException.ThrowIfNull(shift);
        var issues = RosterJson.ReadIssues(shift.ComplianceWarningsJson);
        return new RosterAssignmentDto
        {
            Id = shift.Id,
            RosterSchedulePeriodId = shift.RosterSchedulePeriodId,
            EmployeeId = shift.EmployeeId,
            IsOpen = shift.EmployeeId is null,
            ShiftDate = shift.ShiftDate,
            ShiftTemplateId = shift.ShiftTemplateId,
            Template = template is null
                ? null
                : new RosterTemplateRefDto { Code = template.Code, Name = RosterJson.ReadNames(template.NameJson), ColorHex = template.ColorHex, IsOnCall = template.IsOnCall },
            StartAt = DateTime.SpecifyKind(shift.StartAt, DateTimeKind.Utc),
            EndAt = DateTime.SpecifyKind(shift.EndAt, DateTimeKind.Utc),
            RequiredRoleOrSkillId = shift.RequiredRoleOrSkillId,
            EstimatedLaborCost = includeCost ? shift.EstimatedLaborCost : null,
            SurchargeBreakdown = RosterJson.ReadSurcharges(shift.SurchargeBreakdownJson),
            ComplianceWarnings = issues,
            HasBlockingIssue = issues.Any(i => i.IsBlocking),
        };
    }

    /// <summary>Loads templates by identifier.</summary>
    /// <param name="ids">The templates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, RosterShiftTemplate>> TemplatesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return TemplatesCoreAsync([.. ids.Distinct()], cancellationToken);
    }

    /// <summary>Builds the view of a swap request with the shifts it concerns.</summary>
    /// <param name="swap">The swap request.</param>
    /// <param name="includeCost">Whether the labour cost of the shifts is shown.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<RosterSwapDto> SwapAsync(RosterShiftSwapRequest swap, bool includeCost, CancellationToken cancellationToken)
    {
        var views = await SwapsAsync([swap], includeCost, cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    /// <summary>Builds the views of swap requests with the shifts they concern.</summary>
    /// <param name="swaps">The swap requests.</param>
    /// <param name="includeCost">Whether the labour cost of the shifts is shown.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the requests.</returns>
    public Task<IReadOnlyList<RosterSwapDto>> SwapsAsync(IReadOnlyList<RosterShiftSwapRequest> swaps, bool includeCost, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(swaps);
        return SwapsCoreAsync(swaps, includeCost, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, RosterShiftTemplate>> TemplatesCoreAsync(List<Guid> wanted, CancellationToken cancellationToken)
    {
        return wanted.Count == 0
            ? []
            : (await templates.ListAsync(x => wanted.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
    }

    private async Task<IReadOnlyList<RosterSwapDto>> SwapsCoreAsync(IReadOnlyList<RosterShiftSwapRequest> swaps, bool includeCost, CancellationToken cancellationToken)
    {
        var ids = swaps.SelectMany(s => new[] { (Guid?)s.ShiftAssignmentId, s.TargetShiftAssignmentId }).OfType<Guid>().Distinct().ToList();
        var shifts = new Dictionary<Guid, RosterShiftAssignment>();
        if (ids.Count > 0)
        {
            shifts = (await assignments.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        }

        var kinds = await TemplatesAsync(shifts.Values.Select(s => s.ShiftTemplateId), cancellationToken).ConfigureAwait(false);
        RosterAssignmentDto? View(Guid? id) => id is { } key && shifts.TryGetValue(key, out var shift)
            ? ViewOf(shift, kinds.GetValueOrDefault(shift.ShiftTemplateId), includeCost)
            : null;
        return
        [
            .. swaps.Select(s => new RosterSwapDto
            {
                Id = s.Id,
                RequesterEmployeeId = s.RequesterEmployeeId,
                TargetPeerEmployeeId = s.TargetPeerEmployeeId,
                IsBroadcast = s.TargetPeerEmployeeId is null,
                ShiftAssignmentId = s.ShiftAssignmentId,
                TargetShiftAssignmentId = s.TargetShiftAssignmentId,
                Status = s.Status,
                PeerRespondedAt = s.PeerRespondedAt,
                ReviewedByUserId = s.ReviewedByUserId,
                ReviewedAt = s.ReviewedAt,
                RejectionReason = s.RejectionReason,
                Assignment = View(s.ShiftAssignmentId),
                TargetAssignment = View(s.TargetShiftAssignmentId),
                CreatedAt = s.CreatedAt,
            }),
        ];
    }
}
