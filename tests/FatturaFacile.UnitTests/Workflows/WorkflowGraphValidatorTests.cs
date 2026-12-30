// <copyright file="WorkflowGraphValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.UnitTests.Workflows;

/// <summary>The checks of a graph before it is published.</summary>
public sealed class WorkflowGraphValidatorTests
{
    [Fact]
    public void ALinearGraph_IsValid()
    {
        var (start, approval, end) = Linear();

        Assert.Empty(WorkflowGraphValidator.Problems([start, approval, end], [Edge(start, approval, "start"), Edge(approval, end, "approved")]));
    }

    [Fact]
    public void AnEmptyGraph_NeedsStartAndEnd()
    {
        var problems = WorkflowGraphValidator.Problems([], []);

        Assert.Contains("The definition needs exactly one start node.", problems);
        Assert.Contains("The definition needs at least one end node.", problems);
    }

    [Fact]
    public void MissingExitsAssigneeAndReach_AreReported()
    {
        var (start, approval, end) = Linear();
        approval.AssigneeId = null;

        var text = string.Join('|', WorkflowGraphValidator.Problems([start, approval, end], []));

        Assert.Contains("\"start\" transition", text, StringComparison.Ordinal);
        Assert.Contains("needs an assignee", text, StringComparison.Ordinal);
        Assert.Contains("\"approved\" transition", text, StringComparison.Ordinal);
        Assert.Contains("[end] cannot be reached", text, StringComparison.Ordinal);
        Assert.Contains("No end node can be reached", text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("reporting_manager", null, false)]
    [InlineData("matrix_lookup", null, false)]
    [InlineData("matrix_sequential", null, false)]
    [InlineData("role", null, true)]
    [InlineData(null, "x", true)]
    [InlineData("user_list", "not-an-id", true)]
    public void Assignees_AreRequiredUnlessTheEngineResolvesThem(string? type, string? id, bool fails)
    {
        var (start, approval, end) = Linear();
        (approval.AssigneeType, approval.AssigneeId) = (type, id);

        var problems = WorkflowGraphValidator.Problems([start, approval, end], [Edge(start, approval, "*"), Edge(approval, end, "*")]);

        Assert.Equal(fails, problems.Count > 0);
    }

    [Fact]
    public void Cycles_AreRefused_ButRejectionMayLoopBack()
    {
        var (start, first, end) = Linear();
        var second = Node("second", "approval");
        List<WorkflowTransition> edges = [Edge(start, first, "start"), Edge(first, second, "approved"), Edge(second, end, "approved"), Edge(second, first, "rejected")];

        Assert.Empty(WorkflowGraphValidator.Problems([start, first, second, end], edges));

        edges.Add(Edge(second, first, "timeout"));
        edges.Add(Edge(second, first, "*"));
        Assert.Contains("The graph contains a cycle.", WorkflowGraphValidator.Problems([start, first, second, end], edges));
    }

    [Fact]
    public void EndExits_ForeignNodesAndTextConditions_AreRefused()
    {
        var (start, approval, end) = Linear();
        var stray = Edge(approval, Node("elsewhere", "end"), "approved");
        var text = Edge(start, approval, "start");
        text.ConditionExpression = "amount > 1";

        var problems = string.Join('|', WorkflowGraphValidator.Problems([start, approval, end], [text, stray, Edge(end, approval, "rejected")]));

        Assert.Contains("another definition", problems, StringComparison.Ordinal);
        Assert.Contains("cannot have outgoing transitions", problems, StringComparison.Ordinal);
        Assert.Contains("never evaluated", problems, StringComparison.Ordinal);
    }

    [Fact]
    public void ParallelBranches_MustMeetInOneJoin()
    {
        var (start, left, end) = Linear();
        var right = Node("right", "approval");
        var split = Node("split", "parallel_split");
        var join = Node("join", "parallel_join");
        WorkflowNode[] nodes = [start, split, left, right, join, end];
        List<WorkflowTransition> edges =
        [
            Edge(start, split, "start"), Edge(split, left, "*"), Edge(split, right, "*"),
            Edge(left, join, "approved"), Edge(right, join, "approved"), Edge(join, end, "*"),
        ];

        Assert.Empty(WorkflowGraphValidator.Problems(nodes, edges));

        edges[4] = Edge(right, end, "approved");
        var problems = string.Join('|', WorkflowGraphValidator.Problems(nodes, edges));
        Assert.Contains("must meet in one parallel join", problems, StringComparison.Ordinal);
        Assert.Contains("at least two incoming branches", problems, StringComparison.Ordinal);

        var single = string.Join('|', WorkflowGraphValidator.Problems([start, split, end], [Edge(start, split, "start"), Edge(split, end, "*")]));
        Assert.Contains("at least two branches", single, StringComparison.Ordinal);
        Assert.Contains("must lead to an approval node", single, StringComparison.Ordinal);
    }

    [Fact]
    public void UserList_KeepsOnlyValidIds()
    {
        var id = Guid.NewGuid();

        Assert.Equal([id], WorkflowUserList.Parse($" {id}, nobody ,"));
        Assert.Empty(WorkflowUserList.Parse(null));
    }

    private static (WorkflowNode Start, WorkflowNode Approval, WorkflowNode End) Linear()
    {
        var approval = Node("approval", "approval");
        return (Node("start", "start"), approval, Node("end", "end"));
    }

    private static WorkflowNode Node(string key, string type) => new()
    {
        NodeKey = key,
        NodeType = type,
        AssigneeType = string.Equals(type, "approval", StringComparison.Ordinal) ? "role" : null,
        AssigneeId = string.Equals(type, "approval", StringComparison.Ordinal) ? "admin" : null,
    };

    private static WorkflowTransition Edge(WorkflowNode from, WorkflowNode to, string trigger) =>
        new() { FromNodeId = from.Id, ToNodeId = to.Id, ActionTrigger = trigger };
}
