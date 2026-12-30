// <copyright file="WorkflowInstanceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Workflows.Instances;

namespace FatturaFacile.UnitTests.Workflows;

/// <summary>The request rules of the instance routes.</summary>
public sealed class WorkflowInstanceRulesTests
{
    [Fact]
    public async Task Start_RequiresWorkflowAndDocument()
    {
        var result = await new StartWorkflowInstanceCommandValidator().ValidateAsync(new StartWorkflowInstanceCommand());

        Assert.Equal(["workflow_code", "approvable_type", "approvable_id"], result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData("rejected", "comment")]
    [InlineData("request_changes", "comment")]
    [InlineData("reassign", "reassign_to_user_id")]
    [InlineData("maybe", "decision")]
    public async Task Decision_RequiresWhatItNeeds(string decision, string field)
    {
        var command = new DecideWorkflowStepCommand { Decision = new Optional<string?>(decision) };

        var result = await new DecideWorkflowStepCommandValidator().ValidateAsync(command);

        Assert.Equal(field, Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public async Task Filters_AreChecked()
    {
        var tasks = await new ListMyTasksQueryValidator().ValidateAsync(new ListMyTasksQuery(new(), "late", null, null, "101"));
        var requests = await new ListMyRequestsQueryValidator().ValidateAsync(new ListMyRequestsQuery(new(), "open", "0"));
        var history = await new ListMyHistoryQueryValidator().ValidateAsync(new ListMyHistoryQuery(new(), "reassign", "2026-03-02", "2026-03-01", "x"));

        Assert.Equal(["state", "per_page"], tasks.Errors.Select(e => e.PropertyName));
        Assert.Equal(["status", "per_page"], requests.Errors.Select(e => e.PropertyName));
        Assert.Equal(["decision", "to", "per_page"], history.Errors.Select(e => e.PropertyName));
    }
}
