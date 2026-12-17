// <copyright file="PortfolioPlanRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.PortfolioPlans;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>Roll-up, critical path, templates and variance of the project portfolio.</summary>
public sealed class PortfolioPlanRulesTests
{
    /// <summary>Codes are numbered and values roll up weighted by hours.</summary>
    [Fact]
    public void Rollup_NumbersAndSumsTheTree()
    {
        var project = new PflProject();
        var phase = new PflWbsNode { SortOrder = 1 };
        var first = new PflWbsNode { ParentNodeId = phase.Id, SortOrder = 1, PlannedHours = 30m, PercentComplete = 100m, StartDate = new(2026, 1, 5), EndDate = new(2026, 1, 9) };
        var second = new PflWbsNode { ParentNodeId = phase.Id, SortOrder = 2, PlannedHours = 10m, PlannedCost = 5m, StartDate = new(2026, 1, 2), EndDate = new(2026, 1, 20) };

        PflRollup.Recalculate(project, [second, phase, first]);

        Assert.Equal<string>(["1", "1.1", "1.2"], [phase.WbsCode, first.WbsCode, second.WbsCode]);
        Assert.Equal(40m, phase.PlannedHours);
        Assert.Equal(75m, phase.PercentComplete);
        Assert.Equal(new DateOnly(2026, 1, 2), phase.StartDate);
        Assert.Equal(new DateOnly(2026, 1, 20), phase.EndDate);
        Assert.Equal(75m, project.PercentComplete);
        Assert.Equal(5m, project.PlannedCost);
    }

    /// <summary>Without hours the progress is the plain average, and without nodes it is zero.</summary>
    [Fact]
    public void Rollup_AveragesWithoutHours()
    {
        var project = new PflProject { PlannedHours = 9m, PercentComplete = 9m };

        PflRollup.Recalculate(project, []);
        Assert.Equal(0m, project.PlannedHours);
        Assert.Equal(0m, project.PercentComplete);

        PflRollup.Recalculate(project, [new PflWbsNode { PercentComplete = 100m }, new PflWbsNode()]);
        Assert.Equal(50m, project.PercentComplete);
    }

    /// <summary>Each link type moves the successor as expected.</summary>
    /// <param name="type">The link type.</param>
    /// <param name="start">The earliest start of the successor.</param>
    [Theory]
    [InlineData("FS", 6)]
    [InlineData("SS", 1)]
    [InlineData("FF", 3)]
    [InlineData("SF", 0)]
    public void CriticalPath_AppliesTheLinkType(string type, int start)
    {
        var first = new PflWbsNode { DurationDays = 5 };
        var second = new PflWbsNode { DurationDays = 3 };
        var link = new PflDependency { PredecessorNodeId = first.Id, SuccessorNodeId = second.Id, DependencyType = type, LagDays = 1 };

        PflCriticalPath.Recalculate([first, second], [link, new PflDependency { PredecessorNodeId = Guid.NewGuid(), SuccessorNodeId = first.Id }]);

        Assert.Equal(start, second.EarlyStart);
        Assert.True(first.IsCritical || second.IsCritical);
    }

    /// <summary>A shorter branch has float, a milestone has no duration.</summary>
    [Fact]
    public void CriticalPath_ComputesFloat()
    {
        var longer = new PflWbsNode { DurationDays = 5 };
        var shorter = new PflWbsNode { DurationDays = 2 };
        var gate = new PflWbsNode { DurationDays = 9, NodeType = PflVocabulary.Milestone };
        PflDependency[] links =
        [
            new() { PredecessorNodeId = longer.Id, SuccessorNodeId = gate.Id },
            new() { PredecessorNodeId = shorter.Id, SuccessorNodeId = gate.Id },
        ];

        PflCriticalPath.Recalculate([longer, shorter, gate], links);

        Assert.Equal(5, gate.EarlyFinish);
        Assert.Equal(3, shorter.TotalFloatDays);
        Assert.Equal(3, shorter.FreeFloatDays);
        Assert.False(shorter.IsCritical);
        Assert.True(longer.IsCritical);
        Assert.True(gate.IsCritical);
    }

    /// <summary>A loop is refused.</summary>
    [Fact]
    public void CriticalPath_RefusesALoop()
    {
        var first = new PflWbsNode();
        var second = new PflWbsNode();
        PflDependency[] links =
        [
            new() { PredecessorNodeId = first.Id, SuccessorNodeId = second.Id },
            new() { PredecessorNodeId = second.Id, SuccessorNodeId = first.Id },
        ];

        Assert.Throws<FieldRuleViolationException>(() => PflCriticalPath.Recalculate([first, second], links));
    }

    /// <summary>A template is copied with shifted dates, remapped parents and links.</summary>
    [Fact]
    public void TemplateCopy_ShiftsDatesAndRemaps()
    {
        var template = new PflProject { Name = "Template", CupCode = "CUP", StartDate = new(2026, 1, 1), TargetEndDate = new(2026, 2, 1), IsTemplate = true };
        var parent = new PflWbsNode { ProjectId = template.Id, AssigneeId = Guid.NewGuid() };
        var child = new PflWbsNode { ProjectId = template.Id, ParentNodeId = parent.Id, StartDate = new(2026, 1, 3), PercentComplete = 50m };
        var fields = new InstantiatePflTemplateCommand { ProjectCode = new("P-1"), StartDate = new(new DateOnly(2026, 3, 1)) };

        var (project, offset) = PflTemplateCopy.Project(template, fields, new DateOnly(2030, 1, 1));
        var copies = PflTemplateCopy.Nodes(project, [parent, child], offset);
        var links = PflTemplateCopy.Dependencies(
            project,
            [new PflDependency { PredecessorNodeId = parent.Id, SuccessorNodeId = child.Id, LagDays = 2 }, new PflDependency { PredecessorNodeId = Guid.NewGuid(), SuccessorNodeId = child.Id }],
            copies);

        Assert.Equal("Template", project.Name);
        Assert.Equal("CUP", project.CupCode);
        Assert.False(project.IsTemplate);
        Assert.Equal(new DateOnly(2026, 4, 1), project.TargetEndDate);
        Assert.Null(copies[parent.Id].AssigneeId);
        Assert.Equal(copies[parent.Id].Id, copies[child.Id].ParentNodeId);
        Assert.Equal(new DateOnly(2026, 3, 3), copies[child.Id].StartDate);
        Assert.Equal(0m, copies[child.Id].PercentComplete);
        Assert.Equal(2, Assert.Single(links).LagDays);
    }

    /// <summary>A baseline survives the round trip and nodes added later count against zero.</summary>
    [Fact]
    public void Variance_ComparesWithTheSnapshot()
    {
        var node = new PflWbsNode { PlannedHours = 12m, PlannedCost = 100m, EndDate = new(2026, 1, 12) };
        var added = new PflWbsNode { PlannedHours = 3m, SortOrder = 1 };
        var snapshot = new PflSnapshot(
            new PflSnapshotProject(null, null, 10m, 90m, 0m),
            [new PflSnapshotNode(node.Id, "1", "A", PflVocabulary.WorkPackage, null, new DateOnly(2026, 1, 10), 5, 10m, 90m, 0m)]);

        var rows = PflVariance.Rows(PflSnapshot.Parse(snapshot.ToJson()), [added, node]);

        Assert.Equal(2, rows[0].ScheduleVarianceDays);
        Assert.Equal(2m, rows[0].HoursVariance);
        Assert.Equal(10m, rows[0].CostVariance);
        Assert.Equal(3m, rows[1].HoursVariance);
        Assert.Contains("planned_hours", snapshot.ToJson(), StringComparison.Ordinal);
    }

    /// <summary>Only sent fields change, and the end may not precede the start.</summary>
    [Fact]
    public void Book_AppliesSentFields()
    {
        var project = new PflProject { Name = "Old", Description = "Text", CupCode = "C" };

        PflProjectBook.Apply(project, new CreatePflProjectCommand { Name = new("New"), Description = new(null), ProjectManagerId = new(Guid.Empty) });

        Assert.Equal("New", project.Name);
        Assert.Null(project.Description);
        Assert.Equal("C", project.CupCode);
        Assert.Equal(Guid.Empty, project.ProjectManagerUserId);
        project.StartDate = new(2026, 2, 1);
        project.TargetEndDate = new(2026, 1, 1);
        Assert.Throws<FieldRuleViolationException>(() => PflProjectBook.EnsureDates(project));
    }
}
