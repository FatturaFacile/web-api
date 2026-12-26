// <copyright file="WorkflowEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Workflows;

/// <summary>The engine over in-memory graphs.</summary>
public sealed class WorkflowEngineTests
{
    private readonly Guid _initiator = Guid.NewGuid();
    private readonly Guid _first = Guid.NewGuid();
    private readonly Guid _second = Guid.NewGuid();
    private readonly List<WorkflowAuditEntry> _chain = [];
    private readonly Mock<IWorkflowPeopleDirectory> _people = new();
    private readonly WorkflowEngine _engine;
    private readonly WorkflowAuditTrail _trail;

    /// <summary>Initializes a new instance of the <see cref="WorkflowEngineTests"/> class with two members besides the initiator.</summary>
    public WorkflowEngineTests()
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc));
        _ = _people.Setup(p => p.RoleOfAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync("member");
        var entries = new Mock<IRepository<WorkflowAuditEntry>>();
        _ = entries.Setup(r => r.AddAsync(It.IsAny<WorkflowAuditEntry>(), It.IsAny<CancellationToken>()))
            .Callback<WorkflowAuditEntry, CancellationToken>((entry, _) => _chain.Add(entry))
            .Returns(Task.CompletedTask);
        var keyring = new AuditKeyring(Options.Create(new AuditLedgerOptions { AllowDevelopmentFallbackKey = true }));
        _trail = new WorkflowAuditTrail(entries.Object, keyring, clock.Object);
        _engine = new WorkflowEngine(
            new WorkflowApproverResolver(_people.Object), _trail, new Mock<IRepository<WorkflowInstanceStep>>().Object, clock.Object);
    }

    [Fact]
    public async Task SequentialList_AsksOneApproverAfterTheOther_ThenApproves()
    {
        var run = Linear(Approval(WorkflowAssigneeTypes.UserListSequential, $"{_first},{_initiator},{_second}"));

        await _engine.StartAsync(run, default);
        var one = Assert.Single(run.Steps);
        Assert.Equal(_first, one.AssignedUserId);

        await VoteAsync(run, one, WorkflowStepStatuses.Approved);
        var two = run.Steps[^1];
        Assert.Equal(_second, two.AssignedUserId);
        Assert.Equal(2, two.TierLevel);

        await VoteAsync(run, two, WorkflowStepStatuses.Approved);
        Assert.Equal(WorkflowInstanceStatuses.Approved, run.Instance.Status);
    }

    [Theory]
    [InlineData("or_parallel", WorkflowStepStatuses.Approved, "approved")]
    [InlineData("and_parallel", WorkflowStepStatuses.Rejected, "rejected")]
    [InlineData("and_parallel", WorkflowStepStatuses.Approved, "pending")]
    [InlineData("or_parallel", WorkflowStepStatuses.Rejected, "pending")]
    public async Task ParallelList_SettlesWithTheQuorum(string approvalType, string vote, string expected)
    {
        var node = Approval(WorkflowAssigneeTypes.UserList, $"{_first},{_second}");
        node.ApprovalType = approvalType;
        var run = Linear(node);
        await _engine.StartAsync(run, default);

        await VoteAsync(run, run.Steps[0], vote);

        Assert.Equal(expected, run.Instance.Status);
    }

    [Fact]
    public async Task OnlyTheInitiator_CannotBeAssigned_AndBlocksTheRun()
    {
        var run = Linear(Approval(WorkflowAssigneeTypes.DirectUser, _initiator.ToString()));

        await _engine.StartAsync(run, default);

        Assert.NotNull(run.Instance.BlockedReason);
        Assert.Empty(run.Steps);
    }

    [Fact]
    public async Task MatrixAssignee_IsNotServedYet()
    {
        var run = Linear(Approval(WorkflowAssigneeTypes.MatrixLookup, null));

        await _engine.StartAsync(run, default);

        Assert.NotNull(run.Instance.BlockedReason);
    }

    [Fact]
    public async Task AuditChain_DetectsAChangedOrMissingEntry()
    {
        var run = Linear(Approval(WorkflowAssigneeTypes.DirectUser, _first.ToString()));
        await _engine.StartAsync(run, default);
        await VoteAsync(run, run.Steps[0], WorkflowStepStatuses.Approved);

        Assert.True(_trail.Verify(run.Instance, _chain).IsValid);
        Assert.False(_trail.Verify(run.Instance, [.. _chain.Take(_chain.Count - 1)]).IsValid);
        _chain[0].EventPayloadJson = "{}";
        Assert.False(_trail.Verify(run.Instance, _chain).IsValid);
    }

    private static WorkflowNode Node(string key, string type) => new() { NodeKey = key, Name = key, NodeType = type };

    private static WorkflowNode Approval(string assigneeType, string? assignee)
    {
        var node = Node("approval", WorkflowNodeTypes.Approval);
        node.AssigneeType = assigneeType;
        node.AssigneeId = assignee;
        return node;
    }

    private WorkflowRun Linear(WorkflowNode approval)
    {
        var start = Node("start", WorkflowNodeTypes.Start);
        var end = Node("end", WorkflowNodeTypes.End);
        var instance = new WorkflowInstance { InitiatorUserId = _initiator };
        instance.AssignTenant(Guid.NewGuid());
        return new WorkflowRun(
            instance,
            [start, approval, end],
            [
                new WorkflowTransition { FromNodeId = start.Id, ToNodeId = approval.Id, ActionTrigger = WorkflowActionTriggers.Start },
                new WorkflowTransition { FromNodeId = approval.Id, ToNodeId = end.Id, ActionTrigger = WorkflowActionTriggers.Approved },
            ],
            []);
    }

    private Task VoteAsync(WorkflowRun run, WorkflowInstanceStep step, string status)
    {
        step.Status = status;
        return _engine.SettleAsync(run, step, default);
    }
}
