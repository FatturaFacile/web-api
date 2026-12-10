// <copyright file="ClmDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Contracts;
using FatturaFacile.Domain.Clm;

namespace FatturaFacile.UnitTests.Domain.Clm;

public sealed class ClmDomainTests
{
    private static readonly DateOnly End = new(2027, 12, 31);

    [Theory]
    [InlineData("FixedTerm", 30, "2027-12-01")]
    [InlineData("AutoRenewEvergreen", 0, "2027-12-31")]
    [InlineData("FixedTerm", -5, "2027-12-31")]
    [InlineData("Perpetual", 30, null)]
    public void Deadline_IsTheEndMinusTheNotice_ExceptForPerpetualContracts(string renewal, int notice, string? expected)
    {
        var deadline = ClmCancellationDeadline.Calculate(End, notice, renewal);

        Assert.Equal(expected is null ? null : DateOnly.Parse(expected, CultureInfo.InvariantCulture), deadline);
    }

    [Fact]
    public void Deadline_WithoutAnEndDate_IsUnknown()
    {
        Assert.Null(ClmCancellationDeadline.Calculate(null, 30, ClmRenewalTypes.FixedTerm));
        Assert.Null(ClmCancellationDeadline.DaysRemaining(null, new DateOnly(2026, 1, 1)));
        Assert.Null(ClmCancellationDeadline.ClassifyBucket(null, new DateOnly(2026, 1, 1)));
    }

    [Theory]
    [InlineData(-1, "overdue_or_auto_renewed")]
    [InlineData(0, "critical_30")]
    [InlineData(30, "critical_30")]
    [InlineData(31, "warning_60")]
    [InlineData(60, "warning_60")]
    [InlineData(61, "watch_90")]
    [InlineData(90, "watch_90")]
    [InlineData(91, "safe")]
    public void Bucket_FollowsTheDaysLeft(int days, string expected)
    {
        var today = new DateOnly(2027, 1, 1);

        Assert.Equal(expected, ClmCancellationDeadline.ClassifyBucket(today.AddDays(days), today));
        Assert.Equal(days, ClmCancellationDeadline.DaysRemaining(today.AddDays(days), today));
    }

    [Theory]
    [InlineData("Draft", true, true, false, false)]
    [InlineData("InNegotiation", true, true, true, false)]
    [InlineData("PendingSignature", true, false, true, true)]
    [InlineData("Active", true, false, true, true)]
    [InlineData("NoticeGiven", true, false, false, false)]
    [InlineData("Expired", false, false, true, false)]
    [InlineData("Terminated", false, false, false, false)]
    public void Statuses_DecideWhatCanBeDone(string status, bool edit, bool send, bool renew, bool notice)
    {
        Assert.Equal(edit, ClmContractStatuses.CanBeEdited(status));
        Assert.Equal(send, ClmContractStatuses.CanBeSentForSignature(status));
        Assert.Equal(renew, ClmContractStatuses.CanBeRenewed(status));
        Assert.Equal(notice, ClmContractStatuses.CanReceiveNotice(status));
        Assert.Contains(status, ClmContractStatuses.All);
    }

    [Theory]
    [InlineData("CH_OR", "ZertES")]
    [InlineData("IT_CC", "eIDAS")]
    [InlineData("OTHER", "eIDAS")]
    public void Law_ChoosesTheSignatureJurisdiction(string law, string expected) =>
        Assert.Equal(expected, ClmGoverningLaws.SignatureJurisdiction(law));

    [Fact]
    public void Hashes_AreStableSha256Digests_ThatDependOnTheirInputs()
    {
        var contract = Guid.NewGuid();
        var at = new DateTime(2026, 2, 1, 10, 0, 0, DateTimeKind.Utc);
        var clauses = new[] { Guid.NewGuid(), Guid.NewGuid() };

        var primary = ClmSignatureHashes.Primary(contract, "Mario", at);
        var second = ClmSignatureHashes.SecondSignature(contract, "Mario", clauses, at);

        Assert.Equal(64, primary.Length);
        Assert.Equal(primary, ClmSignatureHashes.Primary(contract, "Mario", at));
        Assert.NotEqual(primary, ClmSignatureHashes.Primary(contract, "Luigi", at));
        Assert.NotEqual(primary, second);
        Assert.NotEqual(second, ClmSignatureHashes.SecondSignature(contract, "Mario", clauses.Take(1), at));
        Assert.Throws<ArgumentNullException>(() => ClmSignatureHashes.SecondSignature(contract, "Mario", null!, at));
    }

    [Fact]
    public void Indexation_AppliesThePercentageOnlyWithARuleAndAPercentage()
    {
        var none = ClmIndexationService.Apply(1000m, ClmIndexationRules.None, 5m);
        var missing = ClmIndexationService.Apply(1000m, ClmIndexationRules.SwissLik, null);
        var zero = ClmIndexationService.Apply(1000m, ClmIndexationRules.SwissLik, 0m);
        var applied = ClmIndexationService.Apply(1000m, ClmIndexationRules.IstatFoi, 2.5m);
        var negative = ClmIndexationService.Apply(1000m, ClmIndexationRules.IstatFoi, -10m);

        Assert.Equal(1000m, none.NewValue);
        Assert.Equal(1000m, missing.NewValue);
        Assert.Equal(1000m, zero.NewValue);
        Assert.Equal(1025m, applied.NewValue);
        Assert.Equal(2.5m, applied.AppliedPercentage);
        Assert.Equal(900m, negative.NewValue);
    }
}
