// <copyright file="AccountingTemplateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class AccountingTemplateTests
{
    [Fact]
    public void NewTemplate_HasTheLaravelDefaults()
    {
        var template = new AccountingTemplate("CODE");

        Assert.Equal(("CODE", "general", "standard", "statutory"), (template.Code, template.Category, template.JournalType, template.LedgerType));
        Assert.True(template.IsActive);
        Assert.False(template.IsSystem);
        Assert.Null(template.TenantId);
        Assert.Empty(template.Names);
        Assert.Null(template.Descriptions);
        Assert.Empty(template.Parameters);
        Assert.Empty(template.Lines);
        Assert.False(template.HasRate);
    }

    [Theory]
    [InlineData("lowercase")]
    [InlineData("WITH SPACE")]
    public void Constructor_RejectsAMalformedCode(string code) =>
        Assert.Throws<ArgumentException>(() => new AccountingTemplate(code));

    [Fact]
    public void Constructor_RejectsABlankCode() =>
        Assert.Throws<ArgumentException>(() => new AccountingTemplate(" "));

    [Fact]
    public void Apply_StoresEveryAttributeAndReadsThemBack()
    {
        var template = new AccountingTemplate("OLD");

        template.Apply(LedgerHarness.TemplateValues("NEW"));

        Assert.Equal(("NEW", "expense"), (template.Code, template.Category));
        Assert.Equal("Name NEW", template.Names["en"]);
        Assert.Equal("Description NEW", template.Descriptions!["en"]);
        Assert.Equal(["amount", "tax_rate", "expense", "payable"], template.Parameters.Select(p => p.Key));
        Assert.Equal(3, template.Lines.Count);
        Assert.Equal("Net", template.Lines[0].Description);
        Assert.True(template.HasRate);
        Assert.Contains("\"account\":\"$expense\"", template.LinesJson, StringComparison.Ordinal);
        Assert.DoesNotContain("\"description\":null", template.LinesJson, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_WithoutDescriptionsClearsThem()
    {
        var template = new AccountingTemplate("A");
        template.Apply(LedgerHarness.TemplateValues("A"));

        template.Apply(LedgerHarness.TemplateValues("A") with { Descriptions = null });

        Assert.Null(template.DescriptionsJson);
        Assert.Null(template.Descriptions);
    }

    [Fact]
    public void Apply_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new AccountingTemplate("A").Apply(null!));

    [Fact]
    public void Apply_RejectsAMalformedCode() =>
        Assert.Throws<ArgumentException>(() => new AccountingTemplate("A").Apply(LedgerHarness.TemplateValues("A") with { Code = "bad code" }));

    [Fact]
    public void Apply_RejectsAValueOutsideTheVocabulary()
    {
        var template = new AccountingTemplate("A");
        var good = LedgerHarness.TemplateValues("A");

        Assert.Throws<ArgumentException>(() => template.Apply(good with { Category = "other" }));
        Assert.Throws<ArgumentException>(() => template.Apply(good with { JournalType = "other" }));
        Assert.Throws<ArgumentException>(() => template.Apply(good with { LedgerType = "other" }));
    }

    [Fact]
    public void Apply_RequiresTheFourNames()
    {
        var template = new AccountingTemplate("A");
        var good = LedgerHarness.TemplateValues("A");
        var missing = good.Names.Where(pair => !string.Equals(pair.Key, "fr", StringComparison.Ordinal)).ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        var tooLong = good.Names.ToDictionary(pair => pair.Key, pair => string.Equals(pair.Key, "de", StringComparison.Ordinal) ? new string('x', 256) : pair.Value, StringComparer.Ordinal);

        Assert.Throws<ArgumentException>(() => template.Apply(good with { Names = missing }));
        Assert.Throws<ArgumentOutOfRangeException>(() => template.Apply(good with { Names = tooLong }));
    }

    [Fact]
    public void Apply_ChecksTheParameters()
    {
        var template = new AccountingTemplate("A");
        var good = LedgerHarness.TemplateValues("A");

        Assert.Throws<ArgumentException>(() => template.Apply(good with { Parameters = [new AccountingTemplateParameter("Bad", "account")] }));
        Assert.Throws<ArgumentException>(() => template.Apply(good with { Parameters = [new AccountingTemplateParameter(new string('a', 51), "account")] }));
        Assert.Throws<ArgumentException>(() => template.Apply(good with { Parameters = [new AccountingTemplateParameter("ok", "other")] }));
    }

    [Fact]
    public void Apply_ChecksTheLines()
    {
        var template = new AccountingTemplate("A");
        var good = LedgerHarness.TemplateValues("A");

        Assert.Throws<ArgumentException>(() => template.Apply(good with { Lines = [new AccountingTemplateLine("$a", "debit", "amount")] }));
        Assert.Throws<ArgumentException>(() => template.Apply(good with { Lines = [new(string.Empty, "debit", "amount"), new("$b", "credit", "amount")] }));
        Assert.Throws<ArgumentException>(() => template.Apply(good with { Lines = [new("$a", "left", "amount"), new("$b", "credit", "amount")] }));
        Assert.Throws<ArgumentException>(() => template.Apply(good with { Lines = [new("$a", "debit", "other"), new("$b", "credit", "amount")] }));
        Assert.Throws<ArgumentOutOfRangeException>(() => template.Apply(good with { Lines = [new("$a", "debit", "amount", new string('x', 256)), new("$b", "credit", "amount")] }));
    }

    [Fact]
    public void MarkSystemAndAssignTenant_ChangeTheFlags()
    {
        var template = new AccountingTemplate("A");
        var tenant = Guid.NewGuid();

        template.MarkSystem();
        template.AssignTenant(tenant);

        Assert.True(template.IsSystem);
        Assert.Equal(tenant, template.TenantId);
    }

    [Theory]
    [InlineData("it-CH", "Nome A")]
    [InlineData("it_IT", "Nome A")]
    [InlineData("de-CH", "Name A")]
    [InlineData("fr-CH", "Nom A")]
    [InlineData("en", "Name A")]
    [InlineData("es-ES", "Name A")]
    public void LocalizedName_PicksTheLanguageAndFallsBackToEnglish(string locale, string expected)
    {
        var template = new AccountingTemplate("A");
        template.Apply(LedgerHarness.TemplateValues("A"));

        Assert.Equal(expected, template.LocalizedName(locale));
    }

    [Fact]
    public void LocalizedName_FallsBackToTheFirstNameAndToTheCode()
    {
        var empty = new AccountingTemplate("EMPTY");

        Assert.Equal("EMPTY", empty.LocalizedName("en"));
        Assert.Throws<ArgumentNullException>(() => empty.LocalizedName(null!));
    }

    [Fact]
    public void LocalizedDescription_PicksTheLanguageAndFallsBackToEnglish()
    {
        var template = new AccountingTemplate("A");
        template.Apply(LedgerHarness.TemplateValues("A"));

        Assert.Equal("Descrizione A", template.LocalizedDescription("it-CH"));
        Assert.Equal("Description A", template.LocalizedDescription("de-CH"));
        Assert.Null(new AccountingTemplate("B").LocalizedDescription("en"));
        Assert.Throws<ArgumentNullException>(() => template.LocalizedDescription(null!));
    }

    [Fact]
    public void LocalizedDescription_IsNullWhenTheLocaleAndEnglishAreMissing()
    {
        var template = new AccountingTemplate("A");
        var values = LedgerHarness.TemplateValues("A") with { Descriptions = new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "solo" } };
        template.Apply(values);

        Assert.Null(template.LocalizedDescription("de"));
    }
}
