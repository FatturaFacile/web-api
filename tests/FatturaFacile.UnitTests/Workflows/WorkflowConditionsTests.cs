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
    private const string Context = /*lang=json,strict*/ """{"amount":1500,"text_amount":"20","currency":"CHF","urgent":true,"order":{"category":"it"}}""";

    [Theory]
    [InlineData("[]", true)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount","operator":"gt","value":1000}]""", true)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount","operator":"gte","value":1500}]""", true)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount","operator":"lt","value":1500}]""", false)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount","operator":"lte","value":"1500"}]""", true)]
    [InlineData(/*lang=json,strict*/ """[{"field":"text_amount","operator":"eq","value":20}]""", true)]
    [InlineData(/*lang=json,strict*/ """[{"field":"currency","operator":"eq","value":"chf"}]""", true)]
    [InlineData(/*lang=json,strict*/ """[{"field":"currency","operator":"neq","value":"CHF"}]""", false)]
    [InlineData(/*lang=json,strict*/ """[{"field":"currency","operator":"in","value":["EUR","CHF"]}]""", true)]
    [InlineData(/*lang=json,strict*/ """[{"field":"currency","operator":"not_in","value":["EUR","CHF"]}]""", false)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount","operator":"between","value":[1000,2000]}]""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"urgent","operator":"eq","value":true}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"order.category","operator":"eq","value":"it"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"any":[{"field":"amount","operator":"lt","value":1},{"field":"urgent","operator":"eq","value":true}]}""", true)]
    [InlineData(/*lang=json,strict*/ """{"all":[{"field":"amount","operator":"lt","value":1},{"field":"urgent","operator":"eq","value":true}]}""", false)]
    [InlineData(/*lang=json,strict*/ """[{"field":"missing","operator":"neq","value":"x"}]""", false)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount","operator":"exec","value":"1"}]""", false)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount"}]""", false)]
    [InlineData(/*lang=json,strict*/ """[{"field":"amount","operator":"gt","value":"abc"}]""", false)]
    [InlineData(/*lang=json,strict*/ """{"any":[]}""", false)]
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
