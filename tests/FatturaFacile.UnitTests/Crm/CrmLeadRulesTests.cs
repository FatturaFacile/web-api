// <copyright file="CrmLeadRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Crm.Forecasting;
using FatturaFacile.Application.Crm.Intake;
using FatturaFacile.Application.Crm.LeadAdmin;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Crm.Territories;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Crm;

/// <summary>The lead, intake, forecast and territory rules that need no database.</summary>
public sealed class CrmLeadRulesTests
{
    [Theory]
    [InlineData("+41 79 123 45 67", "CH", "+41791234567")]
    [InlineData("0041791234567", null, "+41791234567")]
    [InlineData("333 1234567", "IT", "+393331234567")]
    public void Phone_IsBroughtToE164(string phone, string? country, string expected) =>
        Assert.Equal(expected, CrmLeadNormalizer.Phone(phone, country));

    [Fact]
    public void Identifiers_AreNormalized()
    {
        Assert.Equal("anna@neri.test", CrmLeadNormalizer.Email("  ANNA@Neri.test "));
        Assert.Null(CrmLeadNormalizer.Email(" "));
        Assert.Null(CrmLeadNormalizer.Phone(number: null, "IT"));
        var (distance, similarity) = CrmLeadNormalizer.Compare("neri", "nero");
        Assert.Equal(1, distance);
        Assert.Equal(0.75m, similarity);
    }

    [Theory]
    [InlineData("filled", "x", null, true)]
    [InlineData("empty", "", null, true)]
    [InlineData("equals", "CEO", "\"ceo\"", true)]
    [InlineData("not_equals", "CEO", "\"cfo\"", true)]
    [InlineData("eq", "10", "10.0", true)]
    [InlineData("in", "ch", "[\"CH\",\"IT\"]", true)]
    [InlineData("gte", "50", "10", true)]
    [InlineData("lte", "50", "10", false)]
    [InlineData("between", "50", "[10,60]", true)]
    [InlineData("between", "5", "{\"min\":10}", false)]
    [InlineData("contains", "Head of sales", "\"sales\"", true)]
    [InlineData("exists", "a", "false", false)]
    [InlineData("business_email", "a@gmail.com", null, false)]
    [InlineData("unknown", "a", "\"a\"", false)]
    public void RuleValues_AreCompared(string comparison, string actual, string? expected, bool result) =>
        Assert.Equal(result, CrmRuleValue.Matches(actual, comparison, expected));

    [Fact]
    public void Routing_AcceptsOnlyLeadsMeetingEveryCondition()
    {
        var lead = new CrmLead { Country = "CH", CompanySize = 20, Rating = "hot" };

        Assert.True(CrmLeadRouter.Matches(lead, new CrmRoutingConditions()));
        Assert.True(CrmLeadRouter.Matches(lead, new CrmRoutingConditions { Countries = ["ch"], EmployeeMin = 10, EmployeeMax = 30, Ratings = ["hot"] }));
        Assert.False(CrmLeadRouter.Matches(lead, new CrmRoutingConditions { Countries = ["IT"] }));
        Assert.False(CrmLeadRouter.Matches(lead, new CrmRoutingConditions { EmployeeMin = 50 }));
        Assert.False(CrmLeadRouter.Matches(new CrmLead(), new CrmRoutingConditions { EmployeeMax = 50 }));
    }

    [Fact]
    public void Filling_AddsOnlyTheMissingValues()
    {
        var target = new CrmLead { Email = "a@b.test" };

        var filled = CrmLeadMerger.Fill(target, new CrmLead { Email = "c@d.test", Phone = "+41791234567" });

        Assert.Equal(["phone"], filled);
        Assert.Equal("a@b.test", target.Email);
        Assert.Equal("+41791234567", target.Phone);
    }

    [Fact]
    public void Intake_MapsEnglishItalianAndNestedFields()
    {
        var call = new CrmIntakeCall(
            """{"nome":"Anna","cognome":"Neri","azienda":"Neri Srl","budget":"CHF 12'500.50","dipendenti":"10-50","external_id":"x1","interest":"fleet","fields":[{"name":"email","value":"anna@neri.test"}]}""",
            "application/json",
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

        var intake = CrmIntakeMapper.Map(CrmIntakeBody.Parse(call), new Dictionary<string, string>(StringComparer.Ordinal));

        Assert.Equal("Anna", intake.Lead.FirstName);
        Assert.Equal("Neri Srl", intake.Lead.CompanyName);
        Assert.Equal("anna@neri.test", intake.Lead.Email);
        Assert.Equal(12500.50m, intake.Lead.EstimatedBudget);
        Assert.Equal(10, intake.Lead.CompanySize);
        Assert.Equal("x1", intake.ExternalId);
        Assert.Contains("fleet", intake.Lead.CustomFields, StringComparison.Ordinal);
    }

    [Fact]
    public void Intake_KeepsEntriesOfDifferentFormsApart()
    {
        var call = new CrmIntakeCall("""{"form_id":"7","entry_id":"12","email":"a@b.test"}""", "application/json", new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

        var intake = CrmIntakeMapper.Map(CrmIntakeBody.Parse(call), new Dictionary<string, string>(StringComparer.Ordinal));

        Assert.Equal("7:12", intake.ExternalId);
    }

    [Fact]
    public void Intake_ReadsFormsAndRefusesBadBodies()
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var form = CrmIntakeBody.Parse(new CrmIntakeCall("full_name=Anna+Neri&email=a%40b.test", "application/x-www-form-urlencoded", headers));

        var lead = CrmIntakeMapper.Map(form, new Dictionary<string, string>(StringComparer.Ordinal)).Lead;

        Assert.Equal("Anna", lead.FirstName);
        Assert.Equal("a@b.test", lead.Email);
        _ = Assert.Throws<FieldRuleViolationException>(() => CrmIntakeBody.Parse(new CrmIntakeCall("[1]", "application/json", headers)));
        using var bad = JsonDocument.Parse("\"nope\"");
        var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["email"] = bad.RootElement.Clone() };
        _ = Assert.Throws<FieldRuleViolationException>(() => CrmIntakeMapper.Map(fields, new Dictionary<string, string>(StringComparer.Ordinal)));
    }

    [Fact]
    public void Signatures_AreCheckedWithTheirPrefix()
    {
        var signature = "sha256=" + CrmIntakeSignature.Sign("secret", "body");

        Assert.True(CrmIntakeSignature.Valid("secret", "body", signature, "sha256="));
        Assert.False(CrmIntakeSignature.Valid("secret", "other", signature, "sha256="));
        Assert.False(CrmIntakeSignature.Valid("secret", "body", header: null, "sha256="));
        Assert.StartsWith("ffl_", CrmSecretFactory.ApiKey(), StringComparison.Ordinal);
        Assert.Equal(48, CrmSecretFactory.Secret().Length);
        Assert.Equal(64, CrmSecretFactory.Hash("key").Length);
    }

    [Fact]
    public void Forecast_AddsUpDealsAndProratesQuotas()
    {
        var quota = new CrmSalesQuota { PeriodStart = new DateOnly(2027, 1, 1), PeriodEnd = new DateOnly(2027, 1, 31), TargetAmount = 3100m };
        var deals = new List<CrmOpportunity>
        {
            new() { Amount = 500m, Status = CrmOpportunityStatuses.Won, ExpectedCloseDate = new DateOnly(2027, 1, 5) },
            new() { Amount = 200m, Probability = 50m, ForecastCategory = CrmForecastCategories.Commit, ExpectedCloseDate = new DateOnly(2027, 1, 8) },
            new() { Amount = 100m, Status = CrmOpportunityStatuses.Lost, ExpectedCloseDate = new DateOnly(2027, 1, 9) },
        };
        var figures = new CrmForecastTotalsDto { Start = new DateOnly(2027, 1, 1), End = new DateOnly(2027, 1, 10) };

        _ = CrmForecastMath.Fill(figures, deals, [quota]);

        Assert.Equal("1000.00", figures.Quota);
        Assert.Equal("500.00", figures.ClosedWon);
        Assert.Equal("700.00", figures.CommitForecast);
        Assert.Equal("600.00", figures.WeightedForecast);
        Assert.Equal("50.00", figures.AttainmentPercent);
        Assert.Equal("500.00", figures.GapToQuota);
        Assert.Equal("0.00", CrmForecastMath.Percent(1m, 0m));
    }

    [Fact]
    public void Territories_MatchCountryIndustryAndTier()
    {
        var account = new CrmAccount { Industry = "retail", Tier = "standard" };
        var criteria = CrmTerritoryRules.Read(CrmTerritoryRules.Write(new CrmTerritoryCriteria { Countries = ["CH"], Industries = ["Retail"] }));

        Assert.True(CrmTerritoryRules.Matches(account, "ch", criteria));
        Assert.False(CrmTerritoryRules.Matches(account, "IT", criteria));
        Assert.True(CrmTerritoryRules.Matches(account, country: null, new CrmTerritoryCriteria()));
    }

    [Fact]
    public void ScoringRules_NeedTheirFieldsAndValues()
    {
        Assert.Equal("event_type", CrmScoringRuleFields.Check(new CrmLeadScoringRule { Category = "behavioral" })?.Field);
        Assert.Equal("field", CrmScoringRuleFields.Check(new CrmLeadScoringRule { Category = "demographic", Field = "nope" })?.Field);
        Assert.Equal("value", CrmScoringRuleFields.Check(new CrmLeadScoringRule { Category = "demographic", Field = "title", Operator = "in", Value = "\"x\"" })?.Field);
        Assert.Equal("value", CrmScoringRuleFields.Check(new CrmLeadScoringRule { Category = "demographic", Field = "title", Operator = "eq" })?.Field);
        Assert.Null(CrmScoringRuleFields.Check(new CrmLeadScoringRule { Category = "demographic", Field = "title", Operator = "exists" }));
    }
}
