// <copyright file="SelfBillingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SupplierPortals.SelfBilling;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>The rules of the self-billing that need no database.</summary>
public sealed class SelfBillingRulesTests
{
    private static readonly DateOnly Day = new(2031, 3, 15);

    /// <summary>VAT is computed once on the taxable amount of each rate, and only lines without VAT keep a nature.</summary>
    [Fact]
    public void Totals_AreGroupedByRate()
    {
        var totals = SelfBillingMath.Totals([(22m, null, 10.01m), (22m, "N1", 10.02m), (0m, "N2.2", 5m)], "Law");

        Assert.Equal(25.03m, totals.Net);
        Assert.Equal(4.41m, totals.Tax);
        Assert.Equal(29.44m, totals.Gross);
        Assert.Equal(["0.00", "22.00"], totals.Breakdown.Select(r => r.Rate));
        Assert.Equal("Law", totals.Breakdown[0].LegalReference);
        Assert.Null(totals.Breakdown[1].Nature);
    }

    /// <summary>The series restarts in a new year, never goes back, and gives its last number back.</summary>
    [Fact]
    public void Numbering_ReservesAndReleases()
    {
        var agreement = Agreement();

        var (first, year, sequence) = SelfBillingNumbering.Reserve(agreement, Day);
        Assert.Equal("SB2031/0001", first);
        var run = new SelfBillingRun { SequenceYear = year, SequenceNumber = sequence };
        Assert.True(SelfBillingNumbering.Release(agreement, run));
        Assert.Equal(1, agreement.SeriesNextNumber);
        _ = SelfBillingNumbering.Reserve(agreement, Day);
        _ = SelfBillingNumbering.Reserve(agreement, Day);
        Assert.False(SelfBillingNumbering.Release(agreement, run));
        Assert.Equal("SB2032/0001", SelfBillingNumbering.Reserve(agreement, Day.AddYears(1)).Number);
        _ = Assert.Throws<RequestValidationException>(() => SelfBillingNumbering.Reserve(agreement, Day));
    }

    /// <summary>Without a yearly reset the number has no year, and a number longer than SDI admits is refused.</summary>
    [Fact]
    public void Numbering_WithoutReset()
    {
        var agreement = Agreement();
        agreement.SeriesYearlyReset = false;
        agreement.SeriesNextNumber = 7;

        Assert.Equal("SB/0007", SelfBillingNumbering.Reserve(agreement, Day).Number);
        agreement.SeriesPadding = 30;
        _ = Assert.Throws<RequestValidationException>(() => SelfBillingNumbering.Reserve(agreement, Day));
    }

    /// <summary>The life of an agreement and the schedule.</summary>
    [Fact]
    public void Vocabulary_LimitsTransitions()
    {
        Assert.True(SelfBillingVocabulary.CanTransition(SelfBillingVocabulary.Draft, SelfBillingVocabulary.PendingApproval));
        Assert.True(SelfBillingVocabulary.CanTransition(SelfBillingVocabulary.Suspended, SelfBillingVocabulary.Expired));
        Assert.False(SelfBillingVocabulary.CanTransition(SelfBillingVocabulary.Draft, SelfBillingVocabulary.Active));
        Assert.False(SelfBillingVocabulary.CanTransition(SelfBillingVocabulary.Terminated, SelfBillingVocabulary.Active));
        Assert.Equal(Day.AddDays(7), SelfBillingVocabulary.NextRunAfter(SelfBillingVocabulary.Weekly, Day));
        Assert.Equal(Day.AddMonths(1), SelfBillingVocabulary.NextRunAfter(SelfBillingVocabulary.Monthly, Day));
        Assert.Equal(Day.AddMonths(3), SelfBillingVocabulary.NextRunAfter(SelfBillingVocabulary.Quarterly, Day));
        Assert.Null(SelfBillingVocabulary.NextRunAfter(SelfBillingVocabulary.Manual, Day));
    }

    /// <summary>The FatturaPA file names the supplier as seller and the company as the issuer of the document.</summary>
    [Fact]
    public void FatturaPa_IsIssuedByTheBuyer()
    {
        var agreement = Agreement();
        var run = Run();

        var xml = SelfBillingFatturaPa.Build(run, agreement, [Line(22m, null)], Party("Fornitore", "IT12345678903"), Party("Azienda", "IT09876543217"), "Statement");

        Assert.Contains("<SoggettoEmittente>CC</SoggettoEmittente>", xml, StringComparison.Ordinal);
        Assert.Contains("<TipoDocumento>TD01</TipoDocumento>", xml, StringComparison.Ordinal);
        Assert.Contains("<DatiDDT>", xml, StringComparison.Ordinal);
    }

    /// <summary>Missing master data and a line without VAT nature stop the file.</summary>
    [Fact]
    public void FatturaPa_RequiresCompleteData()
    {
        var company = Party("Azienda", "IT09876543217");

        _ = Assert.Throws<RequestValidationException>(() => SelfBillingFatturaPa.Build(Run(), Agreement(), [Line(22m, null)], Party("Fornitore", null), company, "S"));
        _ = Assert.Throws<RequestValidationException>(() => SelfBillingFatturaPa.Build(Run(), Agreement(), [Line(22m, null)], Party("Fornitore", "IT1") with { City = null }, company, "S"));
        _ = Assert.Throws<RequestValidationException>(() => SelfBillingFatturaPa.Build(Run(), Agreement(), [Line(0m, null)], Party("Fornitore", "IT12345678903"), company, "S"));
        Assert.True(SelfBillingFatturaPa.IsNature("N6.3"));
        Assert.False(SelfBillingFatturaPa.IsNature("X"));
    }

    /// <summary>The Swiss document is written as XML with one element per field.</summary>
    [Fact]
    public void SwissDocument_IsStructured()
    {
        var agreement = Agreement();
        agreement.FiscalRegime = SelfBillingVocabulary.Switzerland;
        var run = Run();
        run.FiscalRegime = SelfBillingVocabulary.Switzerland;
        var supplier = Party("Lieferant", "CHE-123.456.789") with { Iban = "CH9300762011623852957" };

        var document = SelfBillingRenderer.Structured(run, agreement, [Line(8.1m, null)], supplier, Party("Firma", null), "Statement");
        var xml = SelfBillingRenderer.Xml(document);

        Assert.Equal("GUTSCHRIFTSVERFAHREN", document["procedure"]!.ToString());
        Assert.Equal("SCOR", document["payment"]!["reference_type"]!.ToString());
        Assert.Contains("<SelfBillingDocument>", xml, StringComparison.Ordinal);
        Assert.Contains("<VatRate>", xml, StringComparison.Ordinal);
        Assert.NotEmpty(SelfBillingRenderer.Json(document));
    }

    /// <summary>The shape of an agreement follows its procedure and source type.</summary>
    [Fact]
    public void Validator_ChecksTheProcedure()
    {
        var validator = new SelfBillingAgreementInputValidator();
        var swiss = new SelfBillingAgreementInput(Guid.NewGuid(), null, "CH", null, "RECEIPTS", "MANUAL", Day, null, "SB", null, null, null, "CHF", null, null, null, null, null, null, null, null);

        Assert.True(validator.Validate(swiss).IsValid);
        Assert.False(validator.Validate(swiss with { DocumentType = "TD01" }).IsValid);
        Assert.False(validator.Validate(swiss with { FiscalRegime = "IT" }).IsValid);
        Assert.False(validator.Validate(swiss with { SourceType = "SAL" }).IsValid);
        Assert.False(validator.Validate(swiss with { SeriesPrefix = "too long prefix" }).IsValid);
        Assert.False(validator.Validate(swiss with { EffectiveTo = Day.AddDays(-1) }).IsValid);
    }

    private static SelfBillingAgreement Agreement() => new()
    {
        AgreementNumber = "SBA-1",
        FiscalRegime = SelfBillingVocabulary.Italy,
        SeriesPrefix = "SB",
        SeriesNextNumber = 1,
        SeriesYearlyReset = true,
        SeriesPadding = 4,
        EffectiveFrom = Day,
    };

    private static SelfBillingRun Run() => new()
    {
        FiscalRegime = SelfBillingVocabulary.Italy,
        DocumentType = "TD01",
        DocumentNumber = "SB2031/0001",
        DocumentDate = Day,
        SequenceYear = Day.Year,
        SequenceNumber = 1,
        SdiProgressive = "00001",
        Currency = "EUR",
        PeriodFrom = Day,
        PeriodTo = Day,
        TotalNet = 10m,
        TotalTax = 2.2m,
        TotalGross = 12.2m,
        PaymentDueDate = Day.AddDays(30),
    };

    private static SelfBillingRunLine Line(decimal rate, string? nature) => new()
    {
        LineNumber = 1,
        SourceKind = SelfBillingVocabulary.ReceiptLineKind,
        SourceReference = "GR-1",
        Description = "Goods",
        Quantity = 1m,
        Uom = "PCE",
        UnitPrice = 10m,
        NetAmount = 10m,
        VatRate = rate,
        VatNature = nature,
        PerformanceDate = Day,
    };

    private static SelfBillingParty Party(string name, string? vat) =>
        new(name, null, null, vat, null, null, "Via Roma 1", "00100", "Roma", "RM", "IT", null, null, null, null, null, null);
}
