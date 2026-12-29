// <copyright file="ChildcareSubsidyAndDocumentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Childcare;

/// <summary>Subsidy calculation, file recognition and validation of the childcare billing and documents.</summary>
public sealed class ChildcareSubsidyAndDocumentRulesTests
{
    /// <summary>Every method computes its amount, limited by the cap and the gross fees.</summary>
    /// <param name="method">The method.</param>
    /// <param name="parameters">The parameters.</param>
    /// <param name="expected">The subsidy for 10 days, an income of 50000 and fees of 800.</param>
    [Theory]
    [InlineData("fixed_per_day", """{"amount_per_day":12.5}""", "125.00")]
    [InlineData("fixed_per_day", """{"amount_per_day":"12.5","monthly_cap":100}""", "100")]
    [InlineData("fixed_per_day", """{"amount_per_day":900,"monthly_cap":null}""", "800")]
    [InlineData("income_brackets_per_day", """{"input":"income","brackets":[{"up_to":null,"amount_per_day":1},{"up_to":60000,"amount_per_day":20}]}""", "200")]
    [InlineData("income_brackets_percentage", """{"input":"income","brackets":[{"up_to":40000,"percentage":50},{"up_to":null,"percentage":12.5}]}""", "100")]
    [InlineData("income_brackets_percentage", """{"input":"income","brackets":[{"up_to":40000,"percentage":50}]}""", "0")]
    public void Calculate_AppliesTheMethod(string method, string parameters, string expected)
    {
        var subsidy = ChildcareSubsidyCalculator.Calculate(Rule(method, parameters), Inputs(), "CHI-1", 10, 800m);

        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), subsidy);
    }

    /// <summary>An unverified rule or a missing input stops the calculation.</summary>
    [Fact]
    public void Calculate_RefusesUnverifiedRulesAndMissingInputs()
    {
        var unverified = Rule("fixed_per_day", """{"amount_per_day":1}""");
        unverified.VerifiedAt = null;
        var brackets = Rule("income_brackets_per_day", """{"input":"wealth","brackets":[{"up_to":null,"amount_per_day":1}]}""");

        _ = Assert.Throws<BusinessRuleViolationException>(() => ChildcareSubsidyCalculator.Calculate(unverified, Inputs(), "CHI-1", 1, 1m));
        _ = Assert.Throws<BusinessRuleViolationException>(() => ChildcareSubsidyCalculator.Calculate(brackets, Inputs(), "CHI-1", 1, 1m));
        _ = Assert.Throws<BusinessRuleViolationException>(() => ChildcareSubsidyCalculator.Calculate(brackets, inputs: null, "CHI-1", 1, 1m));
    }

    /// <summary>Parameters of the wrong shape are refused.</summary>
    /// <param name="method">The method.</param>
    /// <param name="parameters">The parameters.</param>
    [Theory]
    [InlineData("fixed_per_day", "[]")]
    [InlineData("fixed_per_day", """{"amount_per_day":-1}""")]
    [InlineData("fixed_per_day", """{"amount_per_day":1,"monthly_cap":"x"}""")]
    [InlineData("income_brackets_per_day", """{"brackets":[]}""")]
    [InlineData("income_brackets_per_day", """{"input":"income","brackets":[{"up_to":"x","amount_per_day":1}]}""")]
    [InlineData("income_brackets_percentage", """{"input":"income","brackets":[{"up_to":null}]}""")]
    [InlineData("unknown", "{}")]
    public void AssertValidParameters_RefusesTheWrongShape(string method, string parameters)
    {
        using var document = JsonDocument.Parse(parameters);

        _ = Assert.Throws<BusinessRuleViolationException>(() => ChildcareSubsidyCalculator.AssertValidParameters(method, document.RootElement));
    }

    /// <summary>Only PDF, JPEG and PNG content is recognised.</summary>
    [Fact]
    public void Detect_ReadsTheContent()
    {
        Assert.Equal(".pdf", ChildcareDocumentFiles.Detect("%PDF-1.7"u8)!.Value.Extension);
        Assert.Equal("image/jpeg", ChildcareDocumentFiles.Detect((byte[])[0xFF, 0xD8, 0xFF, 0x00])!.Value.ContentType);
        Assert.Equal("image/png", ChildcareDocumentFiles.Detect((byte[])[0x89, 0x50, 0x4E, 0x47])!.Value.ContentType);
        Assert.Null(ChildcareDocumentFiles.Detect("<html>"u8));
        Assert.Equal(64, ChildcareDocumentFiles.Hash("x"u8).Length);
    }

    /// <summary>The validators refuse wrong requests.</summary>
    [Fact]
    public void Validators_RefuseWrongRequests()
    {
        Assert.False(new SendChildcareMessageCommandValidator().Validate(new SendChildcareMessageCommand(string.Empty)).IsValid);
        Assert.False(new CreateChildcareDocumentRequirementCommandValidator().Validate(new CreateChildcareDocumentRequirementCommand(Name: null, RequiresSignature: null, IsMandatory: null)).IsValid);
        Assert.False(new AddChildcareChildDocumentCommandValidator().Validate(new AddChildcareChildDocumentCommand(Guid.NewGuid(), "A", RequirementId: null, "text"u8.ToArray())).IsValid);
        Assert.True(new AddChildcareChildDocumentCommandValidator().Validate(new AddChildcareChildDocumentCommand(Guid.NewGuid(), "A", RequirementId: null, Content: null)).IsValid);
        Assert.False(new CreateChildcareSubsidyRuleCommandValidator().Validate(new CreateChildcareSubsidyRuleCommand("ti", "A", "x", Parameters: null, new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1), SourceReference: null)).IsValid);
        Assert.False(new VerifyChildcareSubsidyRuleCommandValidator().Validate(new VerifyChildcareSubsidyRuleCommand("abc")).IsValid);
        Assert.False(new RunChildcareBillingCommandValidator().Validate(new RunChildcareBillingCommand("2026-13", Date: null)).IsValid);
        Assert.False(new ExportChildcareSubsidiesQueryValidator().Validate(new ExportChildcareSubsidiesQuery("2026-01", "TIC")).IsValid);
    }

    private static Dictionary<string, decimal> Inputs() => new(StringComparer.Ordinal) { ["income"] = 50000m };

    private static ChildcareSubsidyRule Rule(string method, string parameters) =>
        new() { Canton = "TI", Name = "Rule", Method = method, ParametersJson = parameters, VerifiedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) };
}
