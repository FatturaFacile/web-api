// <copyright file="TreasurySddCollectionRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.FiscalEngine.Xml;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Application.Treasury.Seda;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>The pure rules of the SEPA collections: TARGET days, notices, pain.008 and SEDA files.</summary>
public sealed class TreasurySddCollectionRulesTests
{
    private static readonly DateOnly BaseDate = new(2027, 3, 1);

    [Theory]
    [InlineData(2027, 1, 1, false)]
    [InlineData(2027, 3, 26, false)]
    [InlineData(2027, 3, 29, false)]
    [InlineData(2027, 5, 1, false)]
    [InlineData(2027, 12, 25, false)]
    [InlineData(2027, 3, 6, false)]
    [InlineData(2027, 3, 1, true)]
    public void IsBusinessDay_SkipsWeekendsAndTargetHolidays(int year, int month, int day, bool expected) =>
        Assert.Equal(expected, TargetCalendar.IsBusinessDay(new DateOnly(year, month, day)));

    [Fact]
    public void AddBusinessDays_JumpsOverEaster()
    {
        Assert.Equal(new DateOnly(2027, 3, 28), TargetCalendar.Easter(2027));
        Assert.Equal(new DateOnly(2027, 3, 30), TargetCalendar.AddBusinessDays(new DateOnly(2027, 3, 25), 1));
    }

    [Fact]
    public void Require_RefusesHolidaysAndTooCloseDates()
    {
        var today = new DateOnly(2027, 2, 26);

        SddCollectionDates.Require(BaseDate, today);

        Assert.Equal(SddCollectionErrors.NotBusinessDayCode, Assert.Throws<FieldRuleViolationException>(() => SddCollectionDates.Require(new DateOnly(2027, 2, 27), today)).Code);
        Assert.Equal(SddCollectionErrors.DateTooSoonCode, Assert.Throws<FieldRuleViolationException>(() => SddCollectionDates.Require(today, today)).Code);
    }

    [Fact]
    public void Covers_NeedsTheSameDebitAndTheNoticeDays()
    {
        var mandate = Mandate();
        var item = Item(100m);
        var notice = new SddPreNotification
        {
            MandateId = mandate.Id,
            ReceivableItemId = item.Id,
            Amount = 100m,
            CollectionDate = BaseDate,
            NotifiedAt = BaseDate.AddDays(-14).ToDateTime(TimeOnly.MaxValue),
        };

        Assert.True(SddCandidateReader.Covers(notice, mandate, item, BaseDate));
        Assert.False(SddCandidateReader.Covers(notice, mandate, item, BaseDate.AddDays(1)));
        Assert.False(SddCandidateReader.Covers(notice, mandate, Item(100m), BaseDate));
        notice.NotifiedAt = notice.NotifiedAt.AddDays(1);
        Assert.False(SddCandidateReader.Covers(notice, mandate, item, BaseDate));
        notice.NotifiedAt = notice.NotifiedAt.AddDays(-1);
        notice.Status = SddNoticeStatuses.Failed;
        Assert.False(SddCandidateReader.Covers(notice, mandate, item, BaseDate));
    }

    [Fact]
    public void IsCollectable_RefusesStaleAndUsedOneOffMandates()
    {
        var mandate = Mandate();

        Assert.True(SddCandidateReader.IsCollectable(mandate, BaseDate));
        mandate.ValidUntil = BaseDate.AddDays(-1);
        Assert.False(SddCandidateReader.IsCollectable(mandate, BaseDate));
        mandate.ValidUntil = null;
        mandate.SequenceMode = SddSequenceModes.OneOff;
        Assert.True(SddCandidateReader.IsCollectable(mandate, BaseDate));
        mandate.CollectionsCount = 1;
        Assert.False(SddCandidateReader.IsCollectable(mandate, BaseDate));
    }

    [Fact]
    public void Build_WritesASchemaValidFile_GroupedBySequence()
    {
        var xml = Pain008Builder.Build(new Pain008Message(
            "MSG1",
            new DateTime(2027, 2, 1, 10, 0, 0, DateTimeKind.Utc),
            "CORE",
            BaseDate,
            "Müller & Co",
            "IT60X0542811101000000123456",
            "BPPIITRRXXX",
            "IT66ZZZA1B2C3D4E5F6G7H8",
            "ABCD1234",
            [
                new Pain008Transaction("E1", 10.5m, "RCUR", "RUM-1", BaseDate.AddYears(-1), "Déb itor", "CH93 0076 2011 6238 5295 7", null, "Fattura 1", "OLD-1", "IT60X0542811101000000123456"),
                new Pain008Transaction("E2", 4m, "FRST", "RUM-2", BaseDate.AddYears(-1), "Other", "CH9300762011623852957", "BPPIITRRXXX", null, null, null),
            ]));

        Assert.Empty(new Pain008SchemaCheck().Errors(xml));
        var document = XDocument.Parse(xml);
        var values = document.Descendants().Where(e => !e.HasElements).GroupBy(e => e.Name.LocalName).ToDictionary(g => g.Key, g => g.Select(e => e.Value).ToList());
        Assert.Equal("14.50", values["CtrlSum"][0]);
        Assert.Equal(["FRST", "RCUR"], values["SeqTp"]);
        Assert.Contains("Muller Co", values["Nm"]);
        Assert.Contains("Deb itor", values["Nm"]);
        Assert.Equal("true", Assert.Single(values["AmdmntInd"]));
    }

    [Theory]
    [InlineData("activation", "pain.009.001.01")]
    [InlineData("modification", "pain.010.001.01")]
    [InlineData("cancellation", "pain.011.001.01")]
    public void Seda_BuildsTheRequestOfTheType(string type, string version)
    {
        var mandate = Mandate();
        mandate.PreviousMandateReference = "OLD";
        mandate.PreviousDebtorIban = "CH9300762011623852957";
        mandate.CreditorIdentifier = "IT66ZZZ";

        var xml = SedaXmlBuilder.Build(mandate, type, "SEDA1", "Creditor", new string('r', 200), DateTime.UtcNow);

        var document = XDocument.Parse(xml);
        Assert.EndsWith(version, document.Root!.Name.NamespaceName, StringComparison.Ordinal);
        Assert.Contains(document.Descendants(), e => string.Equals(e.Value, "SEDA1", StringComparison.Ordinal));
    }

    private static SddMandate Mandate() => new()
    {
        CustomerId = Guid.CreateVersion7(),
        MandateReference = "RUM-1",
        SignatureDate = BaseDate.AddYears(-1),
        DebtorName = "Debtor",
        DebtorIban = "IT60X0542811101000000123456",
        NoticeDays = 14,
    };

    private static ReceivableOpenItem Item(decimal amount)
    {
        var item = new ReceivableOpenItem(Guid.CreateVersion7(), invoiceId: null, 1);
        item.Describe(item.CustomerId, ReceivableOpenItem.DocumentInvoice, "1", "EUR", amount, BaseDate.AddDays(-30), BaseDate);
        return item;
    }
}
