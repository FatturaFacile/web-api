// <copyright file="CampaignRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Communication;

/// <summary>The segment conditions, the consent codes and the campaign validation.</summary>
public sealed class CampaignRulesTests
{
    /// <summary>Field conditions are applied as written.</summary>
    /// <param name="json">The condition.</param>
    /// <param name="expected">Whether the contact matches.</param>
    [Theory]
    [InlineData(/*lang=json,strict*/ """{"field":"first_name","operator":"eq","value":"Anna"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"first_name","operator":"eq","value":"anna"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"first_name","operator":"neq","value":"Anna"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"company_name","operator":"neq","value":"X"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"email","operator":"contains","value":"EXAMPLE"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"email","operator":"starts_with","value":"anna@"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"country","operator":"in","value":["IT","CH"]}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"country","operator":"in","value":"IT, DE"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"first_name","operator":"gte","value":"A"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"first_name","operator":"lte","value":"A"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"company_name","operator":"is_null"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"field":"company_name","operator":"not_null"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"field":"company_name","operator":"eq","value":"X"}""", false)]
    public void Matches_AppliesTheCondition(string json, bool expected)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(null, null, "Anna", "Rossi");
        contact.SetChannels("anna@example.com", null);

        var filter = Assert.Single(SegmentFilters.Parse("[" + json + "]"));

        Assert.Equal(expected, SegmentFilters.Matches(contact, filter));
    }

    /// <summary>Unsupported or unreadable conditions are refused.</summary>
    /// <param name="json">The stored value.</param>
    [Theory]
    [InlineData(/*lang=json,strict*/ """[{"field":"password","operator":"eq","value":"x"}]""")]
    [InlineData(/*lang=json,strict*/ """[{"field":"email","operator":"like","value":"x"}]""")]
    [InlineData(/*lang=json,strict*/ """[{"field":"consent","channel":"fax"}]""")]
    [InlineData(/*lang=json,strict*/ """[{"field":"consent","purpose":"sales"}]""")]
    [InlineData("[null]")]
    [InlineData("{}")]
    public void Parse_RefusesUnsupportedConditions(string json) => Assert.Throws<FieldRuleViolationException>(() => SegmentFilters.Parse(json));

    /// <summary>An empty segment has no condition, and messengers follow the SMS consent.</summary>
    [Fact]
    public void Parse_AndPurposeCode_UseTheDefaults()
    {
        Assert.Empty(SegmentFilters.Parse(null));
        Assert.Equal("MARKETING_EMAIL", ContactPreferences.PurposeCode("marketing", "email"));
        Assert.Equal("NEWSLETTER_SMS", ContactPreferences.PurposeCode("newsletter", "whatsapp"));
    }

    /// <summary>A new campaign needs name, channel and text; a change only checks what is sent.</summary>
    [Fact]
    public void Validators_CheckWhatIsSent()
    {
        var created = new CreateCampaignCommandValidator().Validate(new CreateCampaignCommand(new CampaignInput()));
        var untouched = new UpdateCampaignCommandValidator().Validate(new UpdateCampaignCommand(Guid.NewGuid(), new CampaignInput()));
        var cleared = new UpdateCampaignCommandValidator().Validate(new UpdateCampaignCommand(Guid.NewGuid(), new CampaignInput { Name = null, Purpose = "x" }));

        Assert.Equal(["name", "channel", "body"], created.Errors.Select(e => e.PropertyName));
        Assert.True(untouched.IsValid);
        Assert.Equal(["name", "purpose"], cleared.Errors.Select(e => e.PropertyName));
    }
}
