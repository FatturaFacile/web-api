// <copyright file="ClaimOpenShiftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ClaimOpenShiftCommand"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="templates">The templates.</param>
/// <param name="actors">The actors.</param>
/// <param name="validator">The compliance validator.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ClaimOpenShiftCommandHandler(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftTemplate> templates,
    RosterActors actors,
    RosterComplianceValidator validator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ClaimOpenShiftCommand, RosterAssignmentResultDto>
{
    /// <inheritdoc/>
    public Task<RosterAssignmentResultDto> Handle(ClaimOpenShiftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RosterAssignmentResultDto> HandleCoreAsync(ClaimOpenShiftCommand request, CancellationToken cancellationToken)
    {
        var employeeId = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        var assignment = await assignments.GetByIdAsync(request.AssignmentId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.AssignmentNotFound();
        var period = await periods.GetByIdAsync(assignment.RosterSchedulePeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        if (!string.Equals(period.Status, RosterStatuses.Published, StringComparison.Ordinal))
        {
            throw RosterErrors.ClaimNeedsPublished();
        }

        if (assignment.EmployeeId is not null)
        {
            throw RosterErrors.ShiftTaken();
        }

        if (assignment.StartAt <= clock.UtcNow)
        {
            throw RosterErrors.ShiftStarted();
        }

        var template = await templates.GetByIdAsync(assignment.ShiftTemplateId, cancellationToken).ConfigureAwait(false);
        var planned = new RosterPlannedShift(assignment.Id, employeeId, assignment.StartAt, assignment.EndAt, template?.BreakMinutes ?? 0, template?.IsOnCall ?? false, template?.NightSurchargeApplicable ?? true);
        var report = await validator.ValidateAsync(period.Jurisdiction, planned, assignment.RequiredRoleOrSkillId, excludeAssignmentIds: null, cancellationToken).ConfigureAwait(false);
        if (report.HasBlocking)
        {
            throw new RosterComplianceException(report.Issues);
        }

        assignment.EmployeeId = employeeId;
        assignment.EstimatedLaborCost = report.EstimatedLaborCost;
        assignment.SurchargeBreakdownJson = RosterJson.WriteSurcharges(report.Surcharges);
        assignment.ComplianceWarningsJson = RosterJson.WriteIssues(report.Issues);
        assignments.Update(assignment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RosterAssignmentResultDto
        {
            Assignment = RosterPresenter.ViewOf(assignment, template, includeCost: true),
            Warnings = report.Issues,
        };
    }
}
