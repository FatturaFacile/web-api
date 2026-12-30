// <copyright file="IntrastatLineBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The lines that the rows of the invoices make.</summary>
public sealed class IntrastatLineBuilderTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);

    /// <summary>Rows that make the same line are added up, with the documents they come from.</summary>
    [Fact]
    public void Build_AddsUpTheRowsOfTheSameLine()
    {
        var rows = new[]
        {
            Row("B-2", 100, cn8: "84713000"),
            Row("A-1", 50, cn8: "84713000"),
            Row("A-1", 25, cn8: "84713000"),
            Row("C-3", 10, cn8: "85044090"),
        };

        var build = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Monthly, unclassifiedAs: null, new IntrastatLineDefaults());

        Assert.Equal(2, build.Lines.Count);
        Assert.Equal(175, build.Lines[0].AmountEur);
        Assert.Equal(175, build.Lines[0].AmountCurrency);
        Assert.Equal("[\"A-1\",\"B-2\"]", build.Lines[0].SourceDocuments);
        Assert.Equal([1, 2], build.Lines.Select(l => l.LineNumber));
        Assert.Equal("1", build.Lines[0].TransactionNatureA);
        Assert.Equal("1", build.Lines[0].TransactionNatureB);
        Assert.Empty(build.Skipped);
        Assert.Equal(new[] { "net_mass_missing" }, build.Warnings);
    }

    /// <summary>A row that is not goods is skipped, declared as goods or declared as a service, as the request says.</summary>
    [Fact]
    public void Build_ClassifiesTheRowsWithoutACnCode()
    {
        var rows = new[] { Row("A-1", 40), Row("A-2", 0), Row("A-3", 60, cn8: "84713000") };
        var defaults = new IntrastatLineDefaults { ServiceCode = "620100", PaymentCountryCode = "CH", DeliveryTerms = "XXX" };

        var skipping = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Monthly, unclassifiedAs: null, defaults);
        var services = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Monthly, IntrastatSupplyKinds.Services, defaults);
        var goods = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Monthly, IntrastatSupplyKinds.Goods, defaults);

        Assert.Equal(new[] { "unclassified", "zero_amount" }, skipping.Skipped.Select(s => s.Reason).ToArray());
        Assert.Single(skipping.Lines);
        Assert.Null(skipping.Lines[0].DeliveryTerms);
        Assert.Equal([1, 3], services.Lines.Select(l => l.Section));
        Assert.Equal("620100", services.Lines[1].ServiceCode);
        Assert.Equal("CH", services.Lines[1].PaymentCountryCode);
        Assert.Equal(new[] { "net_mass_missing" }, services.Warnings);
        Assert.Equal(2, goods.Lines.Count);
        Assert.Equal(new[] { "net_mass_missing", "goods_without_cn8" }, goods.Warnings);
    }

    /// <summary>A credit note is a negative correction of the month or quarter it names.</summary>
    [Fact]
    public void Build_MakesCorrectionsOfCreditNotes()
    {
        var corrected = new DateOnly(2025, 11, 20);
        var rows = new[] { Row("CN-1", 30, cn8: "84713000", credit: true, correctedDate: corrected), Row("CN-2", 20, credit: true, correctedDate: corrected) };

        var monthly = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Monthly, IntrastatSupplyKinds.Services, new IntrastatLineDefaults());
        var quarterly = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Quarterly, IntrastatSupplyKinds.Services, new IntrastatLineDefaults());

        Assert.Equal([2, 4], monthly.Lines.Select(l => l.Section));
        Assert.All(monthly.Lines, l => Assert.Equal("-", l.Sign));
        Assert.All(monthly.Lines, l => Assert.Equal(2025, l.CorrectedYear));
        Assert.All(monthly.Lines, l => Assert.Equal(11, l.CorrectedMonth));
        Assert.All(monthly.Lines, l => Assert.Null(l.CorrectedQuarter));
        Assert.All(quarterly.Lines, l => Assert.Equal(4, l.CorrectedQuarter));
        Assert.All(quarterly.Lines, l => Assert.Null(l.CorrectedMonth));
        // A correction carries fiscal data only, so no net mass is asked of it
        Assert.Equal(new[] { "services_without_service_code" }, monthly.Warnings);
    }

    /// <summary>Invoice numbers are cut to 15 characters, and delivery terms come from the request or the invoice.</summary>
    [Fact]
    public void Build_CutsTheNumberAndPicksTheDeliveryTerms()
    {
        var rows = new[]
        {
            Row("A-VERY-LONG-INVOICE-NUMBER", 10, delivery: "FCA"),
            Row("SHORT", 10, cn8: "84713000", delivery: "FCA"),
            Row("SHORT-2", 10, cn8: "85044090", delivery: "NOPE"),
        };

        var build = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Monthly, IntrastatSupplyKinds.Services, new IntrastatLineDefaults());
        var overridden = IntrastatLineBuilder.Build(rows, IntrastatPeriodicities.Monthly, IntrastatSupplyKinds.Services, new IntrastatLineDefaults { DeliveryTerms = "EXW" });

        Assert.Equal("A-VERY-LONG-INV", build.Lines.Single(l => l.Section == 3).InvoiceNumber);
        Assert.Equal("F", build.Lines.Single(l => string.Equals(l.Cn8Code, "84713000", StringComparison.Ordinal)).DeliveryTerms);
        Assert.Null(build.Lines.Single(l => string.Equals(l.Cn8Code, "85044090", StringComparison.Ordinal)).DeliveryTerms);
        Assert.All(overridden.Lines.Where(l => l.Section == 1), l => Assert.Equal("E", l.DeliveryTerms));
        Assert.Throws<ArgumentNullException>(() => IntrastatLineBuilder.Build(null!, "M", null, new IntrastatLineDefaults()));
        Assert.Throws<ArgumentNullException>(() => IntrastatLineBuilder.Build([], "M", null, null!));
    }

    private static IntrastatSourceLine Row(string document, long amount, string? cn8 = null, bool credit = false, DateOnly? correctedDate = null, string? delivery = null) =>
        new(document, Day, "DE", "123456789", "Row of " + document, amount, amount, credit, correctedDate ?? Day, cn8, OriginCountry: null, delivery);
}
