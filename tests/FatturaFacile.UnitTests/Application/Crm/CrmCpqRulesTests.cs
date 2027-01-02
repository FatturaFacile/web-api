// <copyright file="CrmCpqRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Cpq;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Crm;

public sealed class CrmCpqRulesTests
{
    [Theory]
    [InlineData("sales_manager", 1)]
    [InlineData("admin", 2)]
    [InlineData("owner", 3)]
    [InlineData("member", 0)]
    [InlineData(null, 0)]
    public void Rank_FollowsTheAuthorityOfTheRole(string? role, int expected) => Assert.Equal(expected, CrmQuoteRules.Rank(role));

    [Theory]
    [InlineData(CrmQuoteStatuses.PendingApproval)]
    [InlineData(CrmQuoteStatuses.Approved)]
    public void EnsureEditable_RefusesADecidedQuote(string status) =>
        Assert.Throws<FieldRuleViolationException>(() => CrmQuoteRules.EnsureEditable(new CrmQuoteConfiguration { Status = status }));

    [Fact]
    public void ExitConditions_RoundTripWithoutDuplicates()
    {
        var stored = CrmAutomationConditions.Join(["lead_converted", "consent_withdrawn", "lead_converted"]);

        Assert.Equal(["lead_converted", "consent_withdrawn"], CrmAutomationConditions.Split(stored));
        Assert.Empty(CrmAutomationConditions.Split(null));
    }

    [Fact]
    public void SequenceValidator_RefusesAnEmailStepWithoutABody()
    {
        var command = new SaveCrmAutomationSequenceCommand
        {
            Name = "Welcome",
            Entity = "leads",
            TriggerType = "manual",
            Steps = [new CrmAutomationStepInput("email", 0, "Hello", null)],
        };

        Assert.False(new SaveCrmAutomationSequenceCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void QuoteValidator_RequiresAPriceWithoutAProductConfiguration()
    {
        var validator = new SaveCrmQuoteConfigurationCommandValidator();

        Assert.False(validator.Validate(new SaveCrmQuoteConfigurationCommand { Name = "Q", Quantity = 1 }).IsValid);
        Assert.True(validator.Validate(new SaveCrmQuoteConfigurationCommand { Name = "Q", ProductConfigurationId = Guid.NewGuid() }).IsValid);
    }
}
