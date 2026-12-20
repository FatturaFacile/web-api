// <copyright file="PagoPaNoticesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>The numbers of the payment notices of PagoPA.</summary>
public sealed class PagoPaNoticesTests
{
    /// <summary>The aux digits 0 and 3 carry a two digit code, a 13 digit progressive number and a check number modulo 93.</summary>
    [Fact]
    public void Build_AddsTheCheckNumberForTheCodedAuxDigits()
    {
        var (segregatedIuv, segregatedNotice) = PagoPaNotices.Build(PagoPaAuxDigits.Aux3, "02", "01", 1);
        var (applicationIuv, applicationNotice) = PagoPaNotices.Build(PagoPaAuxDigits.Aux0, "02", segregationCode: null, 7);

        Assert.Equal("000000000000141", segregatedIuv);
        Assert.Equal("301000000000000141", segregatedNotice);
        Assert.Equal("000000000000787", applicationIuv);
        Assert.Equal("002000000000000787", applicationNotice);
    }

    /// <summary>The aux digits 1 and 2 carry a 17 digit IUV.</summary>
    [Fact]
    public void Build_UsesAPlainIuvForTheOtherAuxDigits()
    {
        var (firstIuv, firstNotice) = PagoPaNotices.Build(PagoPaAuxDigits.Aux1, "02", segregationCode: null, 5);
        var (_, secondNotice) = PagoPaNotices.Build(PagoPaAuxDigits.Aux2, "02", segregationCode: null, 5);

        Assert.Equal("00000000000000005", firstIuv);
        Assert.Equal("100000000000000005", firstNotice);
        Assert.Equal("200000000000000005", secondNotice);
    }

    /// <summary>The last number that fits is given out, the next one is refused, and a malformed call is rejected.</summary>
    [Fact]
    public void Build_RefusesANumberThatDoesNotFit()
    {
        var (_, lastNotice) = PagoPaNotices.Build(PagoPaAuxDigits.Aux3, "02", "01", 9_999_999_999_999);
        var exhausted = Assert.Throws<BusinessRuleViolationException>(() => PagoPaNotices.Build(PagoPaAuxDigits.Aux3, "02", "01", 10_000_000_000_000));
        var exhaustedPlain = Assert.Throws<BusinessRuleViolationException>(() => PagoPaNotices.Build(PagoPaAuxDigits.Aux1, "02", segregationCode: null, 100_000_000_000_000_000));

        Assert.Equal("301999999999999979", lastNotice);
        Assert.Equal(PagoPaNotices.SequenceExhausted, exhausted.Code);
        Assert.Equal(PagoPaNotices.SequenceExhausted, exhaustedPlain.Code);
        Assert.Throws<ArgumentOutOfRangeException>(() => PagoPaNotices.Build(PagoPaAuxDigits.Aux3, "02", "01", 0));
        Assert.Throws<ArgumentException>(() => PagoPaNotices.Build(" ", "02", "01", 1));
        Assert.Throws<ArgumentNullException>(() => PagoPaNotices.Build(PagoPaAuxDigits.Aux3, null!, "01", 1));
    }

    /// <summary>An aux digit 3 without a segregation code still builds a number, which the validation of the configuration prevents.</summary>
    [Fact]
    public void Build_ToleratesAMissingSegregationCode()
    {
        var (_, numbersNotice) = PagoPaNotices.Build(PagoPaAuxDigits.Aux3, "02", segregationCode: null, 1);

        Assert.Equal(16, numbersNotice.Length);
    }

    /// <summary>The QR code carries the notice number, the creditor and the amount in cents.</summary>
    [Fact]
    public void QrPayload_JoinsTheFieldsOfTheNotice()
        => Assert.Equal("PAGOPA|002|301000000000000141|12345678901|12200", PagoPaNotices.QrPayload("301000000000000141", "12345678901", 12200));

    /// <summary>Only a draft and a position waiting to be accepted can be published, and every list keeps its values.</summary>
    [Fact]
    public void Statuses_ListTheirValuesAndSayWhatCanBePublished()
    {
        Assert.True(GpdSyncStatuses.CanPublish(GpdSyncStatuses.Draft));
        Assert.True(GpdSyncStatuses.CanPublish(GpdSyncStatuses.PendingPublish));
        Assert.False(GpdSyncStatuses.CanPublish(GpdSyncStatuses.Published));
        Assert.Equal(6, GpdSyncStatuses.All.Count);
        Assert.Equal(5, PagoPaPaymentStatuses.All.Count);
        Assert.Equal(4, PagoPaInstallmentStatuses.All.Count);
        Assert.Equal(4, PagoPaAuxDigits.All.Count);
        Assert.Equal(2, PagoPaTransports.All.Count);
        Assert.Equal(2, PagoPaProviders.All.Count);
        Assert.Equal(3, PagoPaSplitKinds.All.Count);
    }
}
