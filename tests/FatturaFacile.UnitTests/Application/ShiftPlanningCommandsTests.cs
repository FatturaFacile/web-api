// <copyright file="ShiftPlanningCommandsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Domain.ShiftPlanning;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators, the presenter, the problem mapping and the registration of shift planning.</summary>
public sealed class ShiftPlanningCommandsTests
{
    /// <summary>A shift needs a day and a template, and a new shift needs a period.</summary>
    [Fact]
    public void AssignmentValidator_RequiresTheDay_TheTemplate_AndThePeriodOfANewShift()
    {
        var validator = new SaveRosterAssignmentCommandValidator();
        var empty = validator.Validate(new SaveRosterAssignmentCommand());
        Assert.Equal(["roster_schedule_period_id", "shift_date", "shift_template_id"], [.. empty.Errors.Select(e => e.PropertyName)]);
        var move = validator.Validate(new SaveRosterAssignmentCommand { AssignmentId = Guid.NewGuid() });
        Assert.Equal(["shift_date", "shift_template_id"], [.. move.Errors.Select(e => e.PropertyName)]);
        var valid = validator.Validate(new SaveRosterAssignmentCommand { RosterSchedulePeriodId = Guid.NewGuid(), ShiftDate = new DateOnly(2098, 3, 3), ShiftTemplateId = Guid.NewGuid() });
        Assert.True(valid.IsValid);
    }

    /// <summary>A swap needs the shift to offer.</summary>
    [Fact]
    public void SwapValidator_RequiresTheOfferedShift()
    {
        var validator = new RequestShiftSwapCommandValidator();
        Assert.Equal("shift_assignment_id", Assert.Single(validator.Validate(new RequestShiftSwapCommand()).Errors).PropertyName);
        Assert.True(validator.Validate(new RequestShiftSwapCommand { ShiftAssignmentId = Guid.NewGuid() }).IsValid);
    }

    /// <summary>The answer to a swap is approve or reject.</summary>
    [Fact]
    public void RespondValidator_AcceptsOnlyApproveOrReject()
    {
        var validator = new RespondToSwapCommandValidator();
        Assert.False(validator.Validate(new RespondToSwapCommand()).IsValid);
        Assert.False(validator.Validate(new RespondToSwapCommand { Decision = "  " }).IsValid);
        Assert.False(validator.Validate(new RespondToSwapCommand { Decision = "maybe" }).IsValid);
        Assert.True(validator.Validate(new RespondToSwapCommand { Decision = "approve" }).IsValid);
        Assert.True(validator.Validate(new RespondToSwapCommand { Decision = "reject" }).IsValid);
    }

    /// <summary>A shift is shown with its template, findings and, for a planner, its cost.</summary>
    [Fact]
    public void Presenter_ShowsTheShift_WithOrWithoutTheCost()
    {
        var template = new RosterShiftTemplate { Code = "EARLY", NameJson = /*lang=json,strict*/ "{\"en\":\"Early\"}", ColorHex = "#112233", IsOnCall = true };
        var shift = new RosterShiftAssignment
        {
            EmployeeId = null,
            ShiftDate = new DateOnly(2098, 3, 3),
            StartAt = new DateTime(2098, 3, 3, 5, 0, 0, DateTimeKind.Unspecified),
            EndAt = new DateTime(2098, 3, 3, 13, 0, 0, DateTimeKind.Unspecified),
            EstimatedLaborCost = 12.5m,
            ComplianceWarningsJson = RosterJson.WriteIssues([RosterIssue.Blocking("SKILL.MISSING")]),
        };
        var planner = RosterPresenter.ViewOf(shift, template, includeCost: true);
        var employee = RosterPresenter.ViewOf(shift, null, includeCost: false);
        Assert.True(planner.IsOpen);
        Assert.Equal(12.5m, planner.EstimatedLaborCost);
        Assert.True(planner.HasBlockingIssue);
        Assert.Equal("Early", planner.Template!.Name["en"]);
        Assert.True(planner.Template.IsOnCall);
        Assert.Equal(DateTimeKind.Utc, planner.StartAt.Kind);
        Assert.Null(employee.EstimatedLaborCost);
        Assert.Null(employee.Template);
        Assert.Throws<ArgumentNullException>(() => RosterPresenter.ViewOf(null!, null, includeCost: false));
    }

    /// <summary>The services of shift planning are registered once per scope.</summary>
    [Fact]
    public void Registration_AddsTheServices()
    {
        var services = new ServiceCollection();
        Assert.Same(services, services.AddShiftPlanning());
        foreach (var type in new[] { typeof(RosterActors), typeof(RosterEmployeeDirectory), typeof(RosterAbsenceSource), typeof(RosterComplianceValidator), typeof(RosterAssignmentWriter), typeof(RosterPresenter) })
        {
            Assert.Contains(services, d => d.ServiceType == type && d.Lifetime == ServiceLifetime.Scoped);
        }

        Assert.Throws<ArgumentNullException>(() => ShiftPlanningRegistration.AddShiftPlanning(null!));
    }
}
