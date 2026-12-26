// <copyright file="WorkflowConditionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Conditions;
using FatturaFacile.Application.Workflows.Engine;

namespace FatturaFacile.UnitTests.Workflows;

/// <summary>The condition rules and the quorum.</summary>
public sealed class WorkflowConditionsTests
{
    private const string Context = """{"amount":1500,"text_amount":"20","currency":"CHF","urgent":true,"order":{"category":"it"}}""";

    [Theory]
    [InlineData("[]", true)]
    [InlineData("""[{"field":"amount","operator":"gt","value":1000}]""", true)]
    [InlineData("""[{"field":"amount","operator":"gte","value":1500}]""", true)]
    [InlineData("""[{"field":"amount","operator":"lt","value":1500}]""", false)]
    [InlineData("""[{"field":"amount","operator":"lte","value":"1500"}]""", true)]
    [InlineData("""[{"field":"text_amount","operator":"eq","value":20}]""", true)]
    [InlineData("""[{"field":"currency","operator":"eq","value":"chf"}]""", true)]
    [InlineData("""[{"field":"currency","operator":"neq","value":"CHF"}]""", false)]
    [InlineData("""[{"field":"currency","operator":"in","value":["EUR","CHF"]}]""", true)]
    [InlineData("""[{"field":"currency","operator":"not_in","value":["EUR","CHF"]}]""", false)]
    [InlineData("""[{"field":"amount","operator":"between","value":[1000,2000]}]""", true)]
    [InlineData("""{"field":"urgent","operator":"eq","value":true}""", true)]
    [InlineData("""{"field":"order.category","operator":"eq","value":"it"}""", true)]
    [InlineData("""{"any":[{"field":"amount","operator":"lt","value":1},{"field":"urgent","operator":"eq","value":true}]}""", true)]
    [InlineData("""{"all":[{"field":"amount","operator":"lt","value":1},{"field":"urgent","operator":"eq","value":true}]}""", false)]
    [InlineData("""[{"field":"missing","operator":"neq","value":"x"}]""", false)]
    [InlineData("""[{"field":"amount","operator":"exec","value":"1"}]""", false)]
    [InlineData("""[{"field":"amount"}]""", false)]
    [InlineData("""[{"field":"amount","operator":"gt","value":"abc"}]""", false)]
    [InlineData("""{"any":[]}""", false)]
    [InlineData("\"amount > 1\"", false)]
    public void Holds_EvaluatesDataRulesOnly(string rules, bool expected) =>
        Assert.Equal(expected, WorkflowConditions.Holds(WorkflowJson.Element(rules), WorkflowJson.Element(Context)));

    [Theory]
    [InlineData(null, 3, 1)]
    [InlineData("single", 3, 1)]
    [InlineData("or_parallel", 3, 1)]
    [InlineData("and_parallel", 3, 3)]
    [InlineData("unanimous", 4, 4)]
    [InlineData("majority", 4, 3)]
    [InlineData("majority", 3, 2)]
    [InlineData("supermajority", 3, 2)]
    [InlineData("supermajority", 4, 3)]
    public void Required_FollowsTheApprovalType(string? type, int approvers, int expected) =>
        Assert.Equal(expected, WorkflowQuorum.Required(type, approvers));
}
