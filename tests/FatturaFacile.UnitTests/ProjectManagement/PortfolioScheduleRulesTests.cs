// <copyright file="PortfolioScheduleRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.PortfolioPlans;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>Rules of WBS nodes and links.</summary>
public sealed class PortfolioScheduleRulesTests
{
    /// <summary>A subtree holds the start node and every descendant only.</summary>
    [Fact]
    public void Subtree_CollectsDescendants()
    {
        var root = new PflWbsNode();
        var child = new PflWbsNode { ParentNodeId = root.Id };
        var grandchild = new PflWbsNode { ParentNodeId = child.Id };
        var sibling = new PflWbsNode();

        var found = PflWbsTree.Subtree([root, child, grandchild, sibling], root.Id);

        Assert.Equal(3, found.Count);
        Assert.DoesNotContain(sibling.Id, found);
    }

    /// <summary>Sent values are applied and rounded, absent ones are kept, and the dates stay in order.</summary>
    [Fact]
    public void Apply_KeepsAbsentValues()
    {
        var node = new PflWbsNode { Title = "Kept", AssignedRole = "Lead", StartDate = new DateOnly(2026, 2, 1) };

        PflWbsNodeBook.Apply(node, new CreatePflWbsNodeCommand { PlannedHours = new Optional<decimal?>(1.005m), AssignedRole = new Optional<string?>(null) });

        Assert.Equal("Kept", node.Title);
        Assert.Equal(1.01m, node.PlannedHours);
        Assert.Null(node.AssignedRole);
        var late = new CreatePflWbsNodeCommand { EndDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)) };
        _ = Assert.Throws<FieldRuleViolationException>(() => PflWbsNodeBook.Apply(node, late));
    }

    /// <summary>Title and type are required on a new node; numbers have bounds.</summary>
    [Fact]
    public void CheckNode_ReportsFields()
    {
        List<ValidationFailure> failures = [];
        var command = new CreatePflWbsNodeCommand { SortOrder = new Optional<int?>(-1), DurationDays = new Optional<int?>(null) };

        PflScheduleRules.CheckNode(failures, command, Presence.Required);

        Assert.Equal(["duration_days", "node_type", "sort_order", "title"], failures.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>The link type and lag are limited.</summary>
    /// <param name="type">The link type.</param>
    /// <param name="lag">The lag.</param>
    /// <param name="expected">The number of failures.</param>
    [Theory]
    [InlineData("FS", -365, 0)]
    [InlineData("SF", 365, 0)]
    [InlineData("XX", 366, 2)]
    public void CheckLink_LimitsValues(string type, int lag, int expected)
    {
        List<ValidationFailure> failures = [];

        PflScheduleRules.CheckLink(failures, new Optional<string?>(type), new Optional<int?>(lag));

        Assert.Equal(expected, failures.Count);
    }
}
