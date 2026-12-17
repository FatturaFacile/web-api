// <copyright file="ProjectScheduleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Schedule;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.Application.ProjectManagement;

/// <summary>The working calendar, the WBS scheduler and the task network.</summary>
public sealed class ProjectScheduleTests
{
    private static readonly DateOnly Monday = new(2026, 1, 5);

    /// <summary>Weekends and holidays are skipped and a broken mask falls back to Monday to Friday.</summary>
    [Fact]
    public void WorkingDays_SkipWeekendsAndHolidays()
    {
        var calendar = new WorkingDays("0000000", [Monday.AddDays(1)]);

        Assert.False(calendar.IsWorking(Monday.AddDays(5)));
        Assert.Equal(Monday, calendar.SnapForward(Monday.AddDays(-2)));
        Assert.Equal(Monday.AddDays(2), calendar.AddDays(Monday, 1));
        Assert.Equal(Monday.AddDays(-3), calendar.AddDays(Monday, -1));
        Assert.Equal(4, calendar.Offset(Monday, Monday.AddDays(7)));
        Assert.Equal(-4, calendar.Offset(Monday.AddDays(7), Monday));
    }

    /// <summary>A linked node is pushed behind its predecessor and the summary rolls up.</summary>
    [Fact]
    public void Scheduler_PushesSuccessors_AndRollsUp()
    {
        var project = Project();
        var phase = Node("Phase", null, 1);
        var first = Node("First", phase.Id, 1);
        first.StartDate = Monday;
        first.EndDate = Monday.AddDays(1);
        first.PlannedHours = 10m;
        first.PercentComplete = 100m;
        var second = Node("Second", phase.Id, 2);
        second.StartDate = Monday;
        second.EndDate = Monday;
        second.PlannedHours = 30m;
        var link = new PrjWbsDependency { PredecessorNodeId = first.Id, SuccessorNodeId = second.Id };

        WbsScheduler.Refresh(project, [phase, first, second], [link]);

        Assert.Equal("1.2", second.WbsCode);
        Assert.Equal(Monday.AddDays(2), second.StartDate);
        Assert.True(first.IsCritical);
        Assert.Equal(40m, phase.PlannedHours);
        Assert.Equal(25m, phase.PercentComplete);
        Assert.Equal(Monday.AddDays(2), phase.EndDate);
        Assert.Equal(25m, project.ProgressPercentage);
    }

    /// <summary>A cycle of links is refused and an empty tree changes nothing.</summary>
    [Fact]
    public void Scheduler_RefusesCycles()
    {
        var project = Project();
        var first = Node("First", null, 1);
        var second = Node("Second", null, 2);
        PrjWbsDependency[] links =
        [
            new() { PredecessorNodeId = first.Id, SuccessorNodeId = second.Id },
            new() { PredecessorNodeId = second.Id, SuccessorNodeId = first.Id },
        ];

        WbsScheduler.Refresh(project, [], links);

        _ = Assert.Throws<FieldRuleViolationException>(() => WbsScheduler.Refresh(project, [first, second], links));
    }

    /// <summary>A task network without tasks spans the project dates; a cycle is refused.</summary>
    [Fact]
    public void TaskNetwork_HandlesEmptyAndCyclicNetworks()
    {
        var project = Project();
        var first = new PrjTask { PlannedStartDate = Monday, PlannedEndDate = Monday };
        var second = new PrjTask { PlannedStartDate = Monday, PlannedEndDate = Monday };
        PrjTaskDependency[] links =
        [
            new() { PredecessorTaskId = first.Id, SuccessorTaskId = second.Id, DependencyType = "start_to_start" },
            new() { PredecessorTaskId = second.Id, SuccessorTaskId = first.Id, DependencyType = "finish_to_finish" },
        ];

        var empty = TaskNetwork.Compute(project, [], []);

        Assert.Equal(0, empty.DurationDays);
        Assert.Equal(project.PlannedEndDate, empty.ProjectFinish);
        _ = Assert.Throws<ConflictException>(() => TaskNetwork.Compute(project, [first, second], links));
    }

    private static PrjProject Project() => new() { PlannedStartDate = Monday, PlannedEndDate = Monday.AddDays(30) };

    private static PrjWbsNode Node(string title, Guid? parent, int order) => new() { Title = title, ParentNodeId = parent, SortOrder = order };
}
