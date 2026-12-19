// <copyright file="SaveRosterAssignmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="SaveRosterAssignmentCommand"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="templates">The templates.</param>
/// <param name="employees">The employees.</param>
/// <param name="writer">The assignment writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRosterAssignmentCommandHandler(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftTemplate> templates,
    IRepository<HrEmployeeRecord> employees,
    RosterAssignmentWriter writer,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveRosterAssignmentCommand, RosterAssignmentResultDto>
{
    /// <inheritdoc/>
    public Task<RosterAssignmentResultDto> Handle(SaveRosterAssignmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RosterAssignmentResultDto> HandleCoreAsync(SaveRosterAssignmentCommand request, CancellationToken cancellationToken)
    {
        await EnsureReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        var existing = request.AssignmentId is { } assignmentId
            ? await assignments.GetByIdAsync(assignmentId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.AssignmentNotFound()
            : null;
        var periodId = existing?.RosterSchedulePeriodId ?? request.RosterSchedulePeriodId!.Value;
        var period = await periods.GetByIdAsync(periodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        if (string.Equals(period.Status, RosterStatuses.Locked, StringComparison.Ordinal))
        {
            throw RosterErrors.PeriodLocked();
        }

        var date = request.ShiftDate!.Value;
        if (date < period.StartDate || date > period.EndDate)
        {
            throw RosterErrors.DateOutsidePeriod();
        }

        var template = await templates.GetByIdAsync(request.ShiftTemplateId!.Value, cancellationToken).ConfigureAwait(false);
        if (template is not { IsActive: true })
        {
            throw RosterErrors.TemplateNotFound();
        }

        var skill = request.RequiredRoleOrSkillId ?? existing?.RequiredRoleOrSkillId;
        var written = await writer.WriteAsync(new RosterAssignmentWrite(period, template, date, request.EmployeeId, skill, existing, RejectBlocking: true), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RosterAssignmentResultDto
        {
            Assignment = RosterPresenter.ViewOf(written.Assignment, template, includeCost: true),
            Warnings = written.Report?.Issues ?? [],
            EstimatedLaborCost = written.Assignment.EstimatedLaborCost,
        };
    }

    private async Task EnsureReferencesAsync(SaveRosterAssignmentCommand request, CancellationToken cancellationToken)
    {
        if (request.RosterSchedulePeriodId is { } periodId && await periods.GetByIdAsync(periodId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RosterErrors.UnknownReference("roster_schedule_period_id");
        }

        if (await templates.GetByIdAsync(request.ShiftTemplateId!.Value, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RosterErrors.UnknownReference("shift_template_id");
        }

        if (request.EmployeeId is { } employeeId && await employees.GetByIdAsync(employeeId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RosterErrors.UnknownReference("employee_id");
        }
    }
}
