// <copyright file="WorkflowConfigurationPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class WorkflowConfigurationPayloadTests
{
    [Fact]
    public async Task Matrix_ReadsTheConditionsTheTiersAndTheFallback()
    {
        var command = await Matrix(Json(/*lang=json,strict*/ """
            {
              "code": "m",
              "fallback_approver": { "approver_type": "role", "approver_value": "admin" },
              "conditions": [ { "field": "amount", "value": 5 }, { "value": null }, {}, 7 ],
              "tiers": [ { "tier_level": 1 } ]
            }
            """));

        var matrix = command.Fields;
        Assert.True(matrix.HasFallback);
        Assert.Equal(("role", "admin"), (matrix.FallbackType.Value, matrix.FallbackValue.Value));
        Assert.Equal(4, matrix.Conditions.Count);
        Assert.True(matrix.Conditions[0].Value.HasValue);
        Assert.True(matrix.Conditions[1].Value.HasValue);
        Assert.Null(matrix.Conditions[1].Value.Value);
        Assert.False(matrix.Conditions[2].Value.HasValue);
        Assert.False(matrix.Conditions[3].Value.HasValue);
        Assert.Equal(1, Assert.Single(matrix.Tiers).TierLevel.Value);
    }

    [Theory]
    [InlineData("""{}""")]
    [InlineData("""{ "fallback_approver": {} }""")]
    [InlineData("""{ "fallback_approver": [], "conditions": null, "tiers": null }""")]
    public async Task Matrix_AnEmptyFallbackMeansNone(string body)
    {
        var command = await Matrix(Json(body));

        Assert.False(command.Fields.HasFallback);
        Assert.False(command.Fields.FallbackType.HasValue);
        Assert.Empty(command.Fields.Conditions);
        Assert.Empty(command.Fields.Tiers);
    }

    [Theory]
    [InlineData("2031-02-03", 23)]
    [InlineData("2031-02-03T10:00:00Z", 10)]
    public async Task Delegation_ADayWithoutTimeEndsAtItsLastSecond(string endsAt, int hour)
    {
        var command = await Delegation(Json($$"""{ "ends_at": "{{endsAt}}" }"""));

        Assert.Equal(hour, command.EndsAt.Value!.Value.Hour);
        Assert.Equal(3, command.EndsAt.Value.Value.Day);
    }

    [Fact]
    public async Task Delegation_WithoutAnEndReadsNone()
    {
        Assert.False((await Delegation(Json("{}"))).EndsAt.HasValue);
        Assert.Null((await Delegation(Json(/*lang=json,strict*/ """{ "ends_at": null }"""))).EndsAt.Value);
    }

    private static Task<CreateWorkflowMatrixCommand> Matrix(JsonElement body) =>
        WorkflowConfigurationPayload.ReadMatrixAsync(body, new AcceptAllValidator<CreateWorkflowMatrixCommand>(), CancellationToken.None);

    private static Task<CreateWorkflowDelegationCommand> Delegation(JsonElement body) =>
        WorkflowConfigurationPayload.ReadDelegationAsync(body, new AcceptAllValidator<CreateWorkflowDelegationCommand>(), CancellationToken.None);
}
