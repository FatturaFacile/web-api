// <copyright file="CrmMarketingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Application.Crm.Partners;
using FatturaFacile.Application.Crm.Segments;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Crm;

/// <summary>The campaign, consent and partner rules that need no database.</summary>
public sealed class CrmMarketingRulesTests
{
    [Theory]
    [InlineData("Acme AG", "ACMEAG")]
    [InlineData("acme-ag.", "ACMEAG")]
    [InlineData("  Société 12 ", "SOCIÉTÉ12")]
    public void CustomerKeys_IgnoreSpellingDetails(string name, string key) => Assert.Equal(key, CrmDealRules.CustomerKey(name));

    [Fact]
    public void Funds_CommitOnlyApprovedAndPaidClaims()
    {
        var fund = new CrmMdfFund { AllocatedAmount = 1000m };
        var claims = new[]
        {
            new CrmMdfClaim { Amount = 100m, Status = CrmMdfClaimStatuses.Approved },
            new CrmMdfClaim { Amount = 200m, Status = CrmMdfClaimStatuses.Paid },
            new CrmMdfClaim { Amount = 50m, Status = CrmMdfClaimStatuses.Submitted },
            new CrmMdfClaim { Amount = 70m, Status = CrmMdfClaimStatuses.Rejected },
        };

        var summary = CrmMdfSummaryDto.Of(fund, claims);

        Assert.Equal(new CrmMdfSummaryDto(1000m, 300m, 50m, 700m), summary);
    }

    [Fact]
    public void ConsentCodes_NamePurposeAndChannel() => Assert.Equal("MARKETING_EMAIL", CrmConsentValues.Code("email", "marketing"));

    [Fact]
    public void TheLatestConsent_IsInForce()
    {
        var history = new[] { Consent("withdrawn"), Consent("granted") };

        var state = Assert.Single(CrmConsentService.Effective(history));

        Assert.Equal("withdrawn", state.Status);
    }

    [Theory]
    [InlineData("contacts", """[{"field":"country","operator":"eq","value":"CH"}]""")]
    [InlineData("leads", """[{"field":"score","operator":"gte","value":10}]""")]
    [InlineData("contacts", """[{"field":"consent","channel":"email","purpose":"marketing"}]""")]
    [InlineData("contacts", null)]
    public void SupportedConditions_AreRead(string entity, string? json) => Assert.NotNull(CrmSegmentEvaluator.Read(entity, json));

    [Theory]
    [InlineData("contacts", """[{"field":"score","operator":"gte","value":10}]""")]
    [InlineData("leads", """[{"field":"score","operator":"like","value":10}]""")]
    [InlineData("contacts", """[{"field":"consent","channel":"pigeon"}]""")]
    [InlineData("contacts", "not json")]
    public void UnsupportedConditions_AreRefused(string entity, string json) =>
        Assert.Throws<FieldRuleViolationException>(() => CrmSegmentEvaluator.Read(entity, json));

    private static CrmConsentDto Consent(string status) =>
        new(Guid.NewGuid(), Guid.Empty, null, "email", "marketing", status, "api", DateTime.UnixEpoch, null, null, null);
}
