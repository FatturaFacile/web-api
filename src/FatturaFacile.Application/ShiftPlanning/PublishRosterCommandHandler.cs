// <copyright file="PublishRosterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Handles <see cref="PublishRosterCommand"/>. Leave, certificates and the plan of an employee may have changed since a shift was
/// saved: every assigned shift is checked again and its baseline findings, supplements and cost are stored; a blocking finding
/// stops the publication and nothing is stored.
/// </summary>
/// <param name="periods">The roster periods.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="validator">The compliance validator.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PublishRosterCommandHandler(
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftAssignment> assignments,
    RosterPresenter presenter,
    RosterComplianceValidator validator,
    RosterActors actors,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PublishRosterCommand, RosterPublishResultDto>
{
    /// <inheritdoc/>
    public Task<RosterPublishResultDto> Handle(PublishRosterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RosterIssue Located(RosterIssue issue, RosterShiftAssignment shift)
    {
        var figures = new Dictionary<string, object?>(issue.Params, StringComparer.Ordinal)
        {
            ["assignment_id"] = shift.Id,
            ["employee_id"] = shift.EmployeeId,
            ["shift_date"] = shift.ShiftDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
        };
        return issue with { Params = figures };
    }

    private async Task<RosterPublishResultDto> HandleCoreAsync(PublishRosterCommand request, CancellationToken cancellationToken)
    {
        var userId = actors.RequireUserId();
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        if (!string.Equals(period.Status, RosterStatuses.Draft, StringComparison.Ordinal))
        {
            throw RosterErrors.PeriodNotDraft();
        }

        RosterPeriodRules.AssertWellFormed(period);
        var shifts = (await assignments.ListAsync(x => x.RosterSchedulePeriodId == period.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.StartAt)
            .ThenBy(x => x.Id)
            .ToList();
        var kinds = await presenter.TemplatesAsync(shifts.Select(x => x.ShiftTemplateId), cancellationToken).ConfigureAwait(false);
        var checkedShifts = new List<(RosterShiftAssignment Shift, RosterComplianceReport Report)>();
        var blocking = new List<RosterIssue>();
        var open = 0;
        foreach (var shift in shifts)
        {
            if (shift.EmployeeId is not { } employeeId)
            {
                open++;
                continue;
            }

            var planned = RosterPlannedShifts.Of(shift, employeeId, kinds.GetValueOrDefault(shift.ShiftTemplateId));
            var report = await validator.ValidateAsync(period.Jurisdiction, planned, shift.RequiredRoleOrSkillId, excludeAssignmentIds: null, cancellationToken).ConfigureAwait(false);
            checkedShifts.Add((shift, report));
            blocking.AddRange(report.BlockingIssues().Select(issue => Located(issue, shift)));
        }

        if (blocking.Count > 0)
        {
            throw new RosterComplianceException(blocking);
        }

        foreach (var (shift, report) in checkedShifts)
        {
            shift.EstimatedLaborCost = report.EstimatedLaborCost;
            shift.SurchargeBreakdownJson = RosterJson.WriteSurcharges(report.Surcharges);
            shift.ComplianceWarningsJson = RosterJson.WriteIssues(report.Issues);
            assignments.Update(shift);
        }

        period.Status = RosterStatuses.Published;
        period.PublishedAt = clock.UtcNow;
        period.PublishedBy = userId;
        periods.Update(period);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RosterPublishResultDto
        {
            Period = RosterViews.PeriodOf(period),
            Assigned = checkedShifts.Count,
            Open = open,
            Warnings = checkedShifts.Sum(c => c.Report.WarningIssues().Count),
        };
    }
}
