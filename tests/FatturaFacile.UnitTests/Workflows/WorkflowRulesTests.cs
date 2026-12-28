// <copyright file="WorkflowRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Definitions;
using FatturaFacile.Application.Workflows.Graph;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.UnitTests.Workflows;

/// <summary>The request rules and the transition writer.</summary>
public sealed class WorkflowRulesTests
{
    [Fact]
    public async Task CreateDefinition_RequiresTheIdentityFields()
    {
        var result = await new CreateWorkflowDefinitionCommandValidator().ValidateAsync(
            new CreateWorkflowDefinitionCommand { ProhibitedFields = ["is_active"] });

        Assert.Equal(["code", "name", "target_entity_type", "is_active"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task CreateDefinition_ChecksTheInlineGraph()
    {
        var node = new WorkflowNodeFields { NodeKey = Text("a"), Name = Text("A"), NodeType = Text("start") };
        var command = new CreateWorkflowDefinitionCommand
        {
            Code = Text("lower"),
            Name = Text("Name"),
            TargetEntityType = Text("project"),
            Nodes = [node, node with { NodeType = Text("robot"), TimeoutHours = new Optional<int?>(0) }],
            Transitions = [new WorkflowInlineTransition { From = "a", To = "missing", Priority = new Optional<int?>(1001) }],
        };

        var fields = (await new CreateWorkflowDefinitionCommandValidator().ValidateAsync(command)).Errors.ConvertAll(e => e.PropertyName);

        Assert.Equal(
            ["code", "nodes.1.node_type", "nodes.1.timeout_hours", "nodes.1.node_key", "transitions.0.action_trigger", "transitions.0.priority", "transitions.0.to"],
            fields);
    }

    [Fact]
    public async Task CreateDefinition_LimitsTheGraphSize()
    {
        var command = new CreateWorkflowDefinitionCommand
        {
            Code = Text("CODE"),
            Name = Text("Name"),
            TargetEntityType = Text("project"),
            Nodes = [.. Enumerable.Range(0, 101).Select(_ => new WorkflowNodeFields())],
        };

        Assert.Equal("nodes", Assert.Single((await new CreateWorkflowDefinitionCommandValidator().ValidateAsync(command)).Errors).PropertyName);
    }

    [Fact]
    public async Task UpdateDefinition_AcceptsAnEmptyChange_AndRefusesNulls()
    {
        var validator = new UpdateWorkflowDefinitionCommandValidator();

        Assert.True((await validator.ValidateAsync(new UpdateWorkflowDefinitionCommand())).IsValid);
        var result = await validator.ValidateAsync(new UpdateWorkflowDefinitionCommand
        {
            Name = Text(null),
            IsActive = new Optional<bool?>(value: null),
            ProhibitedFields = ["nodes"],
        });
        Assert.Equal(["name", "is_active", "nodes"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task NodeAndTransitionCommands_CheckPresenceAndFormat()
    {
        var node = await new CreateWorkflowNodeCommandValidator().ValidateAsync(new CreateWorkflowNodeCommand { NodeKey = Text("Bad Key") });
        Assert.Equal(["node_key", "name", "node_type"], node.Errors.Select(e => e.PropertyName));
        Assert.True((await new UpdateWorkflowNodeCommandValidator().ValidateAsync(new UpdateWorkflowNodeCommand())).IsValid);

        var transition = await new CreateWorkflowTransitionCommandValidator().ValidateAsync(new CreateWorkflowTransitionCommand());
        Assert.Equal(["from_node_id", "to_node_id"], transition.Errors.Select(e => e.PropertyName));
        Assert.True((await new UpdateWorkflowTransitionCommandValidator().ValidateAsync(new UpdateWorkflowTransitionCommand())).IsValid);
    }

    [Theory]
    [InlineData("start", "start")]
    [InlineData("approval", "approved")]
    [InlineData("condition", "*")]
    public void Transition_WithoutOutcome_TakesTheOneOfItsSource(string sourceType, string expected)
    {
        var source = new WorkflowNode { NodeType = sourceType };
        var target = new WorkflowNode { NodeType = "end" };
        var transition = new WorkflowTransition();

        WorkflowTransitionWriter.Apply(transition, Ends(source.Id, target.Id), [source, target]);

        Assert.Equal(expected, transition.ActionTrigger);
    }

    [Fact]
    public void Transition_NeedsTwoDifferentNodesOfTheDefinition()
    {
        var node = new WorkflowNode { NodeType = "start" };

        foreach (var (from, to, field) in new[] { (Guid.NewGuid(), node.Id, "from_node_id"), (node.Id, Guid.NewGuid(), "to_node_id"), (node.Id, node.Id, "to_node_id") })
        {
            var error = Assert.Throws<RequestValidationException>(() => WorkflowTransitionWriter.Apply(new WorkflowTransition(), Ends(from, to), [node]));
            Assert.Contains(field, error.Errors.Keys);
        }
    }

    [Fact]
    public void StoredJson_IsRead()
    {
        Assert.Equal(12, WorkflowJson.Number(/*lang=json,strict*/ "{\"position_x\":12}", "position_x"));
        Assert.Null(WorkflowJson.Number(/*lang=json,strict*/ "{\"position_x\":\"12\"}", "position_x"));
        Assert.Null(WorkflowJson.Number("[]", "position_x"));
    }

    private static Optional<string?> Text(string? value) => new(value);

    private static WorkflowTransitionFields Ends(Guid from, Guid to) => new() { FromNodeId = new Optional<Guid?>(from), ToNodeId = new Optional<Guid?>(to) };
}
