// <copyright file="RosterAssignmentWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Creates or changes a shift of a roster: it checks the rules, prices the shift and stores the findings with it.</summary>
/// <param name="validator">The compliance validator.</param>
/// <param name="assignments">The assignments.</param>
public sealed class RosterAssignmentWriter(RosterComplianceValidator validator, IRepository<RosterShiftAssignment> assignments)
{
    /// <summary>Writes a shift. The caller saves the unit of work.</summary>
    /// <param name="write">What to write.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored shift, its report and the previous employee.</returns>
    /// <exception cref="RosterComplianceException">A blocking finding refuses the shift.</exception>
    public Task<RosterWriteResult> WriteAsync(RosterAssignmentWrite write, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(write);
        return WriteCoreAsync(write, cancellationToken);
    }

    private async Task<RosterWriteResult> WriteCoreAsync(RosterAssignmentWrite write, CancellationToken cancellationToken)
    {
        var jurisdiction = write.Period.Jurisdiction;
        var (start, end) = RosterTemplateTimes.InstantsOn(jurisdiction, write.Template, write.Date);
        RosterComplianceReport? report = null;
        if (write.EmployeeId is { } employeeId)
        {
            var planned = RosterTemplateTimes.Plan(jurisdiction, write.Template, write.Date, employeeId, write.Existing?.Id);
            report = await validator.ValidateAsync(jurisdiction, planned, write.RequiredSkillId, excludeAssignmentIds: null, cancellationToken).ConfigureAwait(false);
            if (write.RejectBlocking && report.HasBlocking)
            {
                throw new RosterComplianceException(report.Issues);
            }
        }

        var open = new RosterPlannedShift(write.Existing?.Id, Guid.Empty, start, end, write.Template.BreakMinutes, write.Template.IsOnCall, write.Template.NightSurchargeApplicable);
        var surcharges = report?.Surcharges ?? RosterComplianceValidator.SurchargesOnly(jurisdiction, open);
        var previous = write.Existing?.EmployeeId;
        var assignment = write.Existing ?? new RosterShiftAssignment();
        assignment.RosterSchedulePeriodId = write.Period.Id;
        assignment.EmployeeId = write.EmployeeId;
        assignment.ShiftDate = write.Date;
        assignment.ShiftTemplateId = write.Template.Id;
        assignment.StartAt = start;
        assignment.EndAt = end;
        assignment.RequiredRoleOrSkillId = write.RequiredSkillId;
        assignment.EstimatedLaborCost = report?.EstimatedLaborCost ?? 0m;
        assignment.SurchargeBreakdownJson = RosterJson.WriteSurcharges(surcharges);
        assignment.ComplianceWarningsJson = RosterJson.WriteIssues(report?.Issues ?? []);
        if (write.Existing is null)
        {
            await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            assignments.Update(assignment);
        }

        return new RosterWriteResult(assignment, report, previous);
    }
}
