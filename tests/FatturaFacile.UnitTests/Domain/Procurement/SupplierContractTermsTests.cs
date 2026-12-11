// <copyright file="SupplierContractTermsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierContractTermsTests
{
    private static readonly DateOnly Start = new(2027, 1, 1);

    private static readonly DateOnly End = new(2027, 12, 31);

    [Fact]
    public void ANewContract_HasNoTerms_AndTheDefaultAlertWindow()
    {
        var contract = NewContract();

        Assert.Equal((false, null, null, 30, null, null), (contract.AutoRenew, contract.NoticePeriodDays, contract.RenewalTermMonths, contract.AlertDaysBefore, contract.NoticeDeadline, contract.NoticeGivenAt));
    }

    [Fact]
    public void SetRenewalTerms_StoresThemAndMovesTheNoticeDeadline()
    {
        var contract = NewContract();

        contract.SetRenewalTerms(autoRenew: true, noticePeriodDays: 30, renewalTermMonths: 12, alertDaysBefore: 45);

        Assert.Equal((true, 30, 12, 45, new DateOnly(2027, 12, 1)), (contract.AutoRenew, contract.NoticePeriodDays, contract.RenewalTermMonths, contract.AlertDaysBefore, contract.NoticeDeadline));
        contract.SetRenewalTerms(autoRenew: false, noticePeriodDays: null, renewalTermMonths: null, alertDaysBefore: 0);
        Assert.Null(contract.NoticeDeadline);
    }

    [Fact]
    public void SetRenewalTerms_RefusesValuesOutsideTheirRange()
    {
        var contract = NewContract();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetRenewalTerms(false, -1, null, 30));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetRenewalTerms(false, SupplierContract.MaxTermDays + 1, null, 30));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetRenewalTerms(false, null, 0, 30));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetRenewalTerms(false, null, SupplierContract.MaxRenewalTermMonths + 1, 30));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetRenewalTerms(false, null, null, -1));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetRenewalTerms(false, null, null, SupplierContract.MaxTermDays + 1));
    }

    [Fact]
    public void RecordNotice_KeepsTheMoment()
    {
        var contract = NewContract();
        var moment = new DateTime(2027, 6, 1, 9, 0, 0, DateTimeKind.Utc);

        contract.RecordNotice(moment);

        Assert.Equal(moment, contract.NoticeGivenAt);
    }

    [Fact]
    public void ExtendTo_MovesTheEnd_ClearsTheNotice_AndRefreshesTheDeadline()
    {
        var contract = NewContract();
        contract.SetRenewalTerms(autoRenew: false, noticePeriodDays: 10, renewalTermMonths: null, alertDaysBefore: 30);
        contract.RecordNotice(DateTime.UtcNow);

        contract.ExtendTo(End.AddMonths(6));

        Assert.Equal((End.AddMonths(6), null, End.AddMonths(6).AddDays(-10)), (contract.EndsAt, contract.NoticeGivenAt, contract.NoticeDeadline));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.ExtendTo(End));
    }

    [Theory]
    [InlineData("review")]
    [InlineData("renewal")]
    [InlineData("closed")]
    public void ChangeStatus_AcceptsTheLifecycleStatusesToo(string status)
    {
        var contract = NewContract();

        contract.ChangeStatus(status);

        Assert.Equal(status, contract.Status);
        Assert.False(SupplierContractStatuses.IsValid("review"));
        Assert.True(SupplierContractStatuses.IsStorable("review"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.ChangeStatus("frozen"));
    }

    private static SupplierContract NewContract() => new(Guid.NewGuid(), "SC-1", "Agreement", SupplierContractTypes.Framework, Start, End);
}
