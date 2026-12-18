// <copyright file="TimeEntryRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>Field rules of entries, timers and rate cards, and the timer arithmetic.</summary>
public sealed class TimeEntryRulesTests
{
    private static readonly DateOnly Today = new(2026, 1, 5);

    /// <summary>A new entry needs a past day and positive hours; a change may omit both.</summary>
    [Fact]
    public void Entry_RequiresDayAndHoursOnlyWhenNew()
    {
        var missing = new List<ValidationFailure>();
        var change = new List<ValidationFailure>();
        var wrong = new List<ValidationFailure>();

        TimeEntryRules.Entry(missing, new TimeEntryFields(), Presence.Required, Today);
        TimeEntryRules.Entry(change, new TimeEntryFields(), Presence.RequiredWhenSent, Today);
        TimeEntryRules.Entry(
            wrong,
            new TimeEntryFields { WorkDate = new Optional<DateOnly?>(Today.AddDays(1)), HoursWorked = new Optional<decimal?>(0m) },
            Presence.Required,
            Today);

        Assert.Equal(["work_date", "hours_worked"], missing.Select(f => f.PropertyName));
        Assert.Empty(change);
        Assert.Equal(["work_date", "hours_worked"], wrong.Select(f => f.PropertyName));
    }

    /// <summary>A rate card names a person or a role and an ordered validity.</summary>
    [Fact]
    public void RateCard_NeedsTargetAndOrderedDays()
    {
        var failures = new List<ValidationFailure>();

        TimeEntryRules.RateCard(
            failures,
            new CreateRateCardCommand
            {
                CostRate = new Optional<decimal?>(1m),
                BillRate = new Optional<decimal?>(1m),
                ValidFrom = new Optional<DateOnly?>(Today),
                ValidTo = new Optional<DateOnly?>(Today.AddDays(-1)),
            });

        Assert.Equal(["role", "valid_to"], failures.Select(f => f.PropertyName));
    }

    /// <summary>A timer start needs project, activity and billability.</summary>
    [Fact]
    public void Timer_RequiresTarget()
    {
        var failures = new List<ValidationFailure>();

        TimeEntryRules.Timer(failures, new StartTimerCommand());

        Assert.Equal(["project_id", "is_billable", "activity_type_code"], failures.Select(f => f.PropertyName));
    }

    /// <summary>A paused timer stands still; a running one adds the stretch.</summary>
    [Fact]
    public void ElapsedSeconds_AddsOnlyTheRunningStretch()
    {
        var now = new DateTime(2026, 1, 5, 10, 0, 0, DateTimeKind.Utc);
        var timer = new PrjActiveTimer { StartedAt = now.AddMinutes(-2), AccumulatedSeconds = 30 };

        Assert.Equal(150, timer.ElapsedSeconds(now));
        timer.IsPaused = true;
        Assert.Equal(30, timer.ElapsedSeconds(now));
    }
}
