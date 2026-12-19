// <copyright file="HumanResourcesGoalRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Goals;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the goals and OKR: progress arithmetic, levels, field rules and views.</summary>
public sealed class HumanResourcesGoalRulesTests
{
    /// <summary>A key result moves from its start to its target, clamped to 0..100, and a key result without distance is met or not.</summary>
    [Fact]
    public void KeyResultProgress_FollowsTheDistance()
    {
        Assert.Equal(50m, GoalRules.KeyResultProgress(0m, 10m, 5m));
        Assert.Equal(75m, GoalRules.KeyResultProgress(100m, 0m, 25m));
        Assert.Equal(100m, GoalRules.KeyResultProgress(0m, 10m, 20m));
        Assert.Equal(0m, GoalRules.KeyResultProgress(0m, 10m, -5m));
        Assert.Equal(33.33m, GoalRules.KeyResultProgress(0m, 3m, 1m));
        Assert.Equal(100m, GoalRules.KeyResultProgress(5m, 5m, 5m));
        Assert.Equal(0m, GoalRules.KeyResultProgress(5m, 5m, 4m));
        Assert.Equal(0m, GoalRules.Clamp(-1m));
        Assert.Equal(100m, GoalRules.Clamp(101m));
        Assert.Equal(42m, GoalRules.Clamp(42m));
    }

    /// <summary>Averages are plain or weighted and empty without figures or weight.</summary>
    [Fact]
    public void Averages_ArePlainOrWeighted()
    {
        Assert.Null(GoalRules.Average([]));
        Assert.Equal(25m, GoalRules.Average([50m, 0m]));
        Assert.Null(GoalRules.WeightedAverage([]));
        Assert.Null(GoalRules.WeightedAverage([(0m, 50m)]));
        Assert.Equal(25m, GoalRules.WeightedAverage([(1m, 100m), (3m, 0m)]));
        Assert.Equal(66.67m, GoalRules.WeightedAverage([(1m, 100m), (2m, 50m)]));
    }

    /// <summary>The levels rank from the company down to the employee.</summary>
    [Fact]
    public void Levels_AreRanked()
    {
        Assert.Equal(0, GoalLevels.Rank(GoalLevels.Company));
        Assert.Equal(1, GoalLevels.Rank(GoalLevels.Team));
        Assert.Equal(2, GoalLevels.Rank(GoalLevels.Employee));
        Assert.Equal(3, GoalLevels.All.Count);
        Assert.Equal(["draft", "active"], GoalCycleStatuses.Writable);
    }

    /// <summary>Cycle, key result and prohibited field rules report the Laravel wording.</summary>
    [Fact]
    public void FieldRules_ReportFailures()
    {
        var failures = new List<ValidationFailure>();
        GoalValidation.CheckCycle(failures, new TestCycle(), Presence.Required);
        Assert.Equal(["name", "starts_on", "ends_on"], failures.Select(x => x.PropertyName));

        failures.Clear();
        GoalValidation.CheckCycle(failures, new TestCycle { StartsOn = new Optional<DateOnly?>(new DateOnly(2027, 5, 1)), EndsOn = new Optional<DateOnly?>(new DateOnly(2027, 4, 1)) }, Presence.RequiredWhenSent);
        Assert.Equal("The ends on field must be a date after or equal to starts on.", Assert.Single(failures).ErrorMessage);

        failures.Clear();
        GoalValidation.CheckKeyResult(failures, "key_results.2.", new GoalKeyResultInput(), Presence.Required);
        Assert.Equal(["key_results.2.metric", "key_results.2.target_value"], failures.Select(x => x.PropertyName));

        failures.Clear();
        GoalValidation.CheckProhibited(failures, ["level", "team_id"]);
        Assert.Equal(["The level field is prohibited.", "The team id field is prohibited."], failures.Select(x => x.ErrorMessage));
    }

    /// <summary>The views carry the key results in order, the check-ins newest first and the related goals.</summary>
    [Fact]
    public void Views_ShowTheGoalWithItsRelations()
    {
        var goal = new Goal { Title = "Goal", Level = GoalLevels.Team, Weight = 2m, Progress = 10m, Status = GoalStatuses.Active };
        var late = new GoalKeyResult { Metric = "B", SortOrder = 1 };
        var early = new GoalKeyResult { Metric = "A", SortOrder = 0, Unit = "kg" };
        var old = new GoalCheckIn { Comment = "old", CheckedInAt = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc) };
        var recent = new GoalCheckIn { Comment = "new", CheckedInAt = new DateTime(2027, 2, 1, 0, 0, 0, DateTimeKind.Utc), Value = 3m };
        var child = GoalViews.GoalOf(new Goal { Title = "Child" }, []);

        var detail = GoalViews.DetailOf(goal, [late, early], [old, recent], null, [child]);

        Assert.Equal(["A", "B"], detail.KeyResults.Select(x => x.Metric));
        Assert.Equal("kg", detail.KeyResults[0].Unit);
        Assert.Equal(["new", "old"], detail.CheckIns.Select(x => x.Comment));
        Assert.Equal(3m, detail.CheckIns[0].Value);
        Assert.Null(detail.Parent);
        Assert.Equal("Child", Assert.Single(detail.Children).Title);
        Assert.Equal(2m, detail.Weight);
        var cycle = GoalViews.CycleOf(new GoalCycle { Name = "FY", StartsOn = new DateOnly(2027, 1, 1) });
        Assert.Equal("FY", cycle.Name);
        Assert.Equal("EntityNotFoundException", GoalErrors.GoalNotFound().GetType().Name);
        Assert.Equal("hr_goal_cycle_closed", GoalErrors.CycleClosed().Code);
    }

    private sealed record TestCycle : GoalCycleFields;
}
