// <copyright file="HumanResourcesPayslipRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.HumanResources.ChangeRequests;
using FatturaFacile.Application.HumanResources.Payslips;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests;

/// <summary>Recognition of payslip pages and the values an employee may propose.</summary>
public sealed class HumanResourcesPayslipRulesTests
{
    private static readonly Guid Ada = Guid.CreateVersion7();
    private static readonly Guid Leo = Guid.CreateVersion7();

    private static readonly PayslipEmployeeKey[] Keys =
    [
        new(Ada, null, "RSSMRA85T10A562S", "EMP-0001"),
        new(Leo, "756.9217.0769.85", null, "12345"),
    ];

    /// <summary>Pages go to the employee they name, and a second page follows the first.</summary>
    [Fact]
    public void Pages_AreGiven_ToTheirEmployee()
    {
        var plan = PayslipMatcher.Plan(
            ["CF rssmra85t10a562s", "Pagina 2", "AHV 756 9217 0769 85", "Matricola emp-0001.", "Seite 2"],
            Keys);

        var ada = plan.Groups.Single(x => x.EmployeeId == Ada);
        var leo = plan.Groups.Single(x => x.EmployeeId == Leo);
        Assert.Equal([1, 2, 4, 5], ada.Pages);
        Assert.Equal("italian_cf", ada.MatchedIdentifierType);
        Assert.Equal([3], leo.Pages);
        Assert.Equal("swiss_ahv", leo.MatchedIdentifierType);
        Assert.Empty(plan.Unmatched);
    }

    /// <summary>Doubtful pages are never delivered.</summary>
    [Fact]
    public void DoubtfulPages_AreLeftUnmatched()
    {
        var plan = PayslipMatcher.Plan(
            [
                "page 2 without a first page",
                "RSSMRA85T10A562S and 756.9217.0769.85",
                "EMP-00012 belongs to nobody",
                "12345 is only digits",
                "EMP-0001",
                "another person " + new string('x', 200),
                "page 2",
            ],
            Keys);

        Assert.Equal([5], Assert.Single(plan.Groups).Pages);
        Assert.Equal([1, 2, 3, 4, 6, 7], plan.Unmatched.Select(x => x.Page));
        Assert.Equal(160, plan.Unmatched[4].Snippet.Length);
    }

    /// <summary>An identifier shared by two records names neither.</summary>
    [Fact]
    public void SharedIdentifiers_NameNobody()
    {
        var plan = PayslipMatcher.Plan(["756.9217.0769.85"], [.. Keys, new(Guid.CreateVersion7(), "756.9217.0769.85", null, "X")]);

        Assert.Empty(plan.Groups);
    }

    /// <summary>Only the personal fields may be proposed, with the right types and values.</summary>
    [Fact]
    public void ProposedValues_AreRestricted()
    {
        var accepted = new List<ValidationFailure>();
        var proposed = ProfilePayload.Read(Payload(/*lang=json,strict*/ """{"iban":"CH93 0076 2011 6238 5295 7","dependent_children_count":1,"marital_status":null}"""), accepted);
        var refused = new List<ValidationFailure>();
        _ = ProfilePayload.Read(Payload(/*lang=json,strict*/ """{"base_annual_salary":1,"first_name":null,"iban":"CH00","dependent_children_count":"2","bank_name":3}"""), refused);

        Assert.Empty(accepted);
        Assert.True(proposed.MaritalStatus.HasValue);
        Assert.Equal(1, proposed.DependentChildrenCount.Value);
        Assert.False(proposed.FirstName.HasValue);
        foreach (var key in new[] { "base_annual_salary", "first_name", "iban", "dependent_children_count", "bank_name" })
        {
            Assert.Contains(refused, x => string.Equals(x.PropertyName, $"proposed_payload.{key}", StringComparison.Ordinal));
        }
    }

    private static Dictionary<string, JsonElement> Payload(string json) => JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;
}
