// <copyright file="WorkflowPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Workflows.Definitions;
using FatturaFacile.Application.Workflows.Graph;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class WorkflowPayloadTests
{
    private static readonly Guid Id = Guid.Parse("11111111-2222-3333-4444-555555555555");

    [Fact]
    public async Task Node_TakesTheApprovalSettingsFromTheConfiguration()
    {
        var node = await NewNode(Json($$"""
            { "node_key": "n1", "config": { "approval_type": "any", "assignee_type": "role", "assignee_id": "admin", "timeout_hours": 4, "escalation_rule_id": "{{Id}}", "business_calendar_id": "{{Id}}" } }
            """));

        Assert.Equal(("any", "role", "admin", 4), (node.ApprovalType.Value, node.AssigneeType.Value, node.AssigneeId.Value, node.TimeoutHours.Value));
        Assert.Equal((Id, Id), (node.EscalationRuleId.Value, node.BusinessCalendarId.Value));
        Assert.True(node.ConfigJson.HasValue);
    }

    [Fact]
    public async Task Node_TheDirectFieldsWinOverTheConfiguration()
    {
        var node = await NewNode(Json(/*lang=json,strict*/ """{ "approval_type": "all", "timeout_hours": 8, "escalation_rule_id": null, "business_calendar_id": null, "ui_metadata": { "x": 1 }, "config": { "approval_type": "any", "timeout_hours": 4 } }"""));

        Assert.Equal(("all", 8), (node.ApprovalType.Value, node.TimeoutHours.Value));
        Assert.Null(node.EscalationRuleId.Value);
        Assert.True(node.UiMetadataJson.HasValue);
    }

    [Theory]
    [InlineData("""{}""", false)]
    [InlineData("""{ "config": null, "ui_metadata": null }""", true)]
    public async Task Node_WithoutAConfigurationReadsNoSettings(string body, bool sent)
    {
        var change = await WorkflowPayload.ReadNodeChangeAsync(Id, Id, Json(body), new AcceptAllValidator<UpdateWorkflowNodeCommand>(), CancellationToken.None);

        Assert.False(change.ApprovalType.HasValue);
        Assert.False(change.TimeoutHours.HasValue);
        Assert.Equal(sent, change.ConfigJson.HasValue);
        Assert.Null(change.ConfigJson.Value);
        Assert.Null(change.UiMetadataJson.Value);
    }

    [Fact]
    public async Task Definition_ReadsTheNodesAndTheTransitions()
    {
        var create = await Create(Json(/*lang=json,strict*/ """{ "code": "c", "configuration": { "a": 1 }, "publish": true, "is_active": true, "nodes": [ { "node_key": "start" } ], "transitions": [ { "from": "start", "to": "end", "condition_rules": [] } ] }"""));
        var empty = await Create(Json(/*lang=json,strict*/ """{ "nodes": null, "configuration": null }"""));

        Assert.True(create.Publish);
        Assert.Equal(["is_active"], create.ProhibitedFields);
        Assert.Equal("start", Assert.Single(create.Nodes).NodeKey.Value);
        Assert.Equal("end", Assert.Single(create.Transitions).To);
        Assert.False(empty.Publish);
        Assert.Empty(empty.Nodes);
        Assert.Empty(empty.Transitions);
        Assert.True(empty.ConfigurationJson.HasValue);
        Assert.Null(empty.ConfigurationJson.Value);
    }

    [Theory]
    [InlineData("\"7\"", 7)]
    [InlineData("W/\"12\"", 12)]
    [InlineData("none", null)]
    [InlineData(null, null)]
    public async Task Change_ReadsTheExpectedVersionFromIfMatch(string? ifMatch, int? expected)
    {
        var command = await WorkflowPayload.ReadUpdateAsync(Id, ifMatch, Json(/*lang=json,strict*/ """{ "nodes": [], "publish": false }"""), new AcceptAllValidator<UpdateWorkflowDefinitionCommand>(), CancellationToken.None);

        Assert.Equal(expected, command.ExpectedLockVersion);
        Assert.Equal(["nodes", "publish"], command.ProhibitedFields);
    }

    [Fact]
    public async Task Transition_ReadsTheRulesAndNothingFromAnArray()
    {
        var created = await WorkflowPayload.ReadNewTransitionAsync(Id, Json($$"""{ "from_node_id": "{{Id}}", "priority": 2, "condition_rules": { "all": [] } }"""), new AcceptAllValidator<CreateWorkflowTransitionCommand>(), CancellationToken.None);
        var changed = await WorkflowPayload.ReadTransitionChangeAsync(Id, Id, Json("[]"), new AcceptAllValidator<UpdateWorkflowTransitionCommand>(), CancellationToken.None);
        var definition = await WorkflowPayload.ReadUpdateAsync(Id, ifMatch: null, Json("[]"), new AcceptAllValidator<UpdateWorkflowDefinitionCommand>(), CancellationToken.None);

        Assert.Equal((Id, 2), (created.FromNodeId.Value, created.Priority.Value));
        Assert.True(created.ConditionRulesJson.HasValue);
        Assert.False(changed.ConditionRulesJson.HasValue);
        Assert.Empty(definition.ProhibitedFields);
    }

    [Fact]
    public async Task Node_ReportsTheConfigurationFieldsOfTheWrongType()
    {
        var body = Json(/*lang=json,strict*/ """{ "config": { "approval_type": 5, "timeout_hours": "soon" } }""");

        Assert.Equal(["config.approval_type", "config.timeout_hours"], await RefusedAsync(() => NewNode(body)));
    }

    private static Task<CreateWorkflowNodeCommand> NewNode(JsonElement body) =>
        WorkflowPayload.ReadNewNodeAsync(Id, body, new AcceptAllValidator<CreateWorkflowNodeCommand>(), CancellationToken.None);

    private static Task<CreateWorkflowDefinitionCommand> Create(JsonElement body) =>
        WorkflowPayload.ReadCreateAsync(body, new AcceptAllValidator<CreateWorkflowDefinitionCommand>(), CancellationToken.None);
}
