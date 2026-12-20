// <copyright file="EsterometroRulesUnitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Esterometro;
using FatturaFacile.Domain.Esterometro;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure rules of the esterometro module: deadlines, regions and document types.</summary>
public sealed class EsterometroRulesUnitTests
{
    /// <summary>An ordinary self-invoice is due on the 15th of the month after the tax point.</summary>
    [Fact]
    public void Deadline_OfAnOrdinaryType_IsTheFifteenthOfTheNextMonth()
    {
        var fromReceipt = SelfInvoiceDeadlines.ComputeTransmissionDeadline("TD17", new DateOnly(2026, 3, 31), new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 20), regularizationTrigger: null);
        var fromOperation = SelfInvoiceDeadlines.ComputeTransmissionDeadline("TD18", new DateOnly(2026, 3, 31), new DateOnly(2026, 12, 10), receiptDate: null, regularizationTrigger: null);
        var fromIntegration = SelfInvoiceDeadlines.ComputeTransmissionDeadline("TD19", new DateOnly(2026, 12, 31), operationDate: null, receiptDate: null, regularizationTrigger: null);

        Assert.Equal(new DateOnly(2026, 4, 15), fromReceipt);
        Assert.Equal(new DateOnly(2027, 1, 15), fromOperation);
        Assert.Equal(new DateOnly(2027, 1, 15), fromIntegration);
    }

    /// <summary>A regularization is due in four months, or in thirty days when the invoice is irregular.</summary>
    [Fact]
    public void Deadline_OfARegularization_DependsOnTheTrigger()
    {
        var omitted = SelfInvoiceDeadlines.ComputeTransmissionDeadline("TD20", new DateOnly(2026, 3, 31), new DateOnly(2026, 1, 10), receiptDate: null, SelfInvoiceDeadlines.Omitted4Months);
        var irregular = SelfInvoiceDeadlines.ComputeTransmissionDeadline("TD20", new DateOnly(2026, 3, 31), operationDate: null, new DateOnly(2026, 1, 10), SelfInvoiceDeadlines.Irregular30Days);
        var fallback = SelfInvoiceDeadlines.ComputeTransmissionDeadline("TD20", new DateOnly(2026, 3, 1), operationDate: null, receiptDate: null, regularizationTrigger: null);

        Assert.Equal(new DateOnly(2026, 5, 10), omitted);
        Assert.Equal(new DateOnly(2026, 2, 9), irregular);
        Assert.Equal(new DateOnly(2026, 7, 1), fallback);
    }

    /// <summary>The urgency tells overdue, due soon, upcoming and transmitted apart.</summary>
    [Fact]
    public void Urgency_FollowsTheDistanceFromTheDeadline()
    {
        var today = new DateOnly(2026, 4, 10);

        Assert.Equal(DeadlineUrgencies.Transmitted, SelfInvoiceDeadlines.ComputeUrgency(SdiTransmissionStatuses.SentToSdi, new DateOnly(2026, 1, 1), today));
        Assert.Equal(DeadlineUrgencies.Transmitted, SelfInvoiceDeadlines.ComputeUrgency(SdiTransmissionStatuses.DeliveredRc, new DateOnly(2026, 1, 1), today));
        Assert.Equal(DeadlineUrgencies.Overdue, SelfInvoiceDeadlines.ComputeUrgency(SdiTransmissionStatuses.Draft, new DateOnly(2026, 4, 9), today));
        Assert.Equal(DeadlineUrgencies.DueSoon, SelfInvoiceDeadlines.ComputeUrgency(SdiTransmissionStatuses.Draft, new DateOnly(2026, 4, 10), today));
        Assert.Equal(DeadlineUrgencies.DueSoon, SelfInvoiceDeadlines.ComputeUrgency(SdiTransmissionStatuses.Draft, new DateOnly(2026, 4, 15), today));
        Assert.Equal(DeadlineUrgencies.Upcoming, SelfInvoiceDeadlines.ComputeUrgency(SdiTransmissionStatuses.Draft, new DateOnly(2026, 4, 16), today));
    }

    /// <summary>The next monthly deadline is the 15th of this month, or of the next one.</summary>
    [Fact]
    public void NextMonthlyDeadline_IsTheNextFifteenth()
    {
        Assert.Equal(new DateOnly(2026, 4, 15), SelfInvoiceDeadlines.NextMonthlyDeadline(new DateOnly(2026, 4, 1)));
        Assert.Equal(new DateOnly(2026, 4, 15), SelfInvoiceDeadlines.NextMonthlyDeadline(new DateOnly(2026, 4, 15)));
        Assert.Equal(new DateOnly(2027, 1, 15), SelfInvoiceDeadlines.NextMonthlyDeadline(new DateOnly(2026, 12, 16)));
        Assert.Equal(3, SelfInvoiceDeadlines.Triggers.Count);
    }

    /// <summary>The region of a country is Italy, San Marino, the European Union or the rest of the world.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="region">The expected region.</param>
    [Theory]
    [InlineData("IT", EsterometroRegions.Italy)]
    [InlineData(" it ", EsterometroRegions.Italy)]
    [InlineData("SM", EsterometroRegions.SanMarino)]
    [InlineData("DE", EsterometroRegions.EuropeanUnion)]
    [InlineData("fr", EsterometroRegions.EuropeanUnion)]
    [InlineData("US", EsterometroRegions.ExtraEu)]
    [InlineData("CH", EsterometroRegions.ExtraEu)]
    [InlineData("", EsterometroRegions.ExtraEu)]
    public void Region_IsResolvedFromTheCountry(string country, string region) =>
        Assert.Equal(region, EsterometroRegions.Resolve(country));

    /// <summary>A missing country is treated as outside the European Union.</summary>
    [Fact]
    public void Region_OfANullCountry_IsExtraEu()
    {
        Assert.Equal(EsterometroRegions.ExtraEu, EsterometroRegions.Resolve(null!));
        Assert.Contains(EsterometroRegions.Any, EsterometroRegions.RuleRegions);
    }

    /// <summary>Every document type has a description, a legal reference and a default nature.</summary>
    [Fact]
    public void DocumentTypes_AreDescribed()
    {
        foreach (var type in SelfInvoiceDocumentTypes.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(SelfInvoiceDocumentTypes.Description(type)));
            Assert.False(string.IsNullOrWhiteSpace(SelfInvoiceDocumentTypes.LegalReference(type)));
            Assert.Contains(SelfInvoiceDocumentTypes.DefaultTransactionNature(type), TransactionNatures.All);
        }

        Assert.Equal(TransactionNatures.Services, SelfInvoiceDocumentTypes.DefaultTransactionNature("unknown"));
    }

    /// <summary>The flags of a document type follow the register rules.</summary>
    [Fact]
    public void DocumentTypes_FollowTheRegisterRules()
    {
        Assert.True(SelfInvoiceDocumentTypes.IsSameParty(SelfInvoiceDocumentTypes.Td21));
        Assert.True(SelfInvoiceDocumentTypes.IsSameParty(SelfInvoiceDocumentTypes.Td27));
        Assert.False(SelfInvoiceDocumentTypes.IsSameParty(SelfInvoiceDocumentTypes.Td17));
        Assert.False(SelfInvoiceDocumentTypes.WritesSoggettoEmittente(SelfInvoiceDocumentTypes.Td27));
        Assert.True(SelfInvoiceDocumentTypes.WritesSoggettoEmittente(SelfInvoiceDocumentTypes.Td16));
        Assert.True(SelfInvoiceDocumentTypes.RequiresForeignSupplier(SelfInvoiceDocumentTypes.Td18));
        Assert.False(SelfInvoiceDocumentTypes.RequiresForeignSupplier(SelfInvoiceDocumentTypes.Td16));
        Assert.False(SelfInvoiceDocumentTypes.PostsSalesRegisterEntry(SelfInvoiceDocumentTypes.Td20));
        Assert.True(SelfInvoiceDocumentTypes.PostsSalesRegisterEntry(SelfInvoiceDocumentTypes.Td17));
        Assert.False(SelfInvoiceDocumentTypes.PostsPurchaseRegisterEntry(SelfInvoiceDocumentTypes.Td21));
        Assert.True(SelfInvoiceDocumentTypes.PostsPurchaseRegisterEntry(SelfInvoiceDocumentTypes.Td17));
    }
}
