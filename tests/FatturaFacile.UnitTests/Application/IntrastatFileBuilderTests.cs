// <copyright file="IntrastatFileBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The fixed-position telematic file.</summary>
public sealed class IntrastatFileBuilderTests
{
    private static readonly DateOnly Today = new(2026, 5, 1);

    /// <summary>The record di testa, the frontespizio and the detail rows have their fixed positions.</summary>
    [Fact]
    public void Build_WritesFixedPositionRecords()
    {
        var correction = new IntrastatDeclarationLine
        {
            Section = IntrastatSections.GoodsCorrections,
            LineNumber = 1,
            PartnerCountryCode = "FR",
            AmountEur = 150,
            Sign = "-",
            CorrectedYear = 2025,
            CorrectedMonth = 2,
        };

        var file = IntrastatFileBuilder.Build([Item(IntrastatFlows.Sales, Goods(), correction)], Request("entratel"), Today);

        var records = Encoding.ASCII.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("ZENT0501.I01", file.FileName);
        Assert.Equal(75, records[0].Length);
        Assert.Equal("ZENT            ZENT0501.I01            000001    AB1             001 00004", records[0]);
        Assert.Equal("EUROX12345678901000007000000", records[1][..28]);
        Assert.Equal("C26M0312345678901", records[1][28..45]);

        // Section 2 total is negative: the last digit 0 becomes "p".
        Assert.Equal("000000000015p", records[1][81..94]);
        Assert.Equal(106, records[2].Length);
        Assert.StartsWith("EUROX12345678901000007100001DE123456789   0000000000100184713000", records[2], StringComparison.Ordinal);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(file.Content.Span)), file.Sha256);
    }

    /// <summary>A customs office names the file after the user code; purchases have no fifth section.</summary>
    [Fact]
    public void Build_WritesPurchasesForACustomsOffice()
    {
        var request = Request("customs") with
        {
            UserCode = new Optional<string?>("ab12"),
            SiteProgressive = new Optional<int?>(5),
            Sequence = new Optional<string?>("zz"),
            TransmissionDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 7)),
        };
        var sales = IntrastatFileBuilder.Build([Item(IntrastatFlows.Sales, Goods())], request, Today);
        var purchases = IntrastatFileBuilder.Build([Item(IntrastatFlows.Purchases, Goods())], request, Today);

        Assert.Equal("AB120607.IZZ", purchases.FileName);
        var salesHead = Encoding.ASCII.GetString(sales.Content.Span).Split("\r\n")[1];
        var purchaseRecords = Encoding.ASCII.GetString(purchases.Content.Span).Split("\r\n");
        Assert.Equal(salesHead.Length - 5, purchaseRecords[1].Length);
        Assert.Equal('A', purchaseRecords[1][28]);
    }

    /// <summary>A value that does not fit its field is refused, and the arguments are required.</summary>
    [Fact]
    public void Build_RefusesWhatDoesNotFit()
    {
        var line = Goods();
        line.PartnerVatNumber = new string('1', 13);

        Assert.Throws<InvalidOperationException>(() => IntrastatFileBuilder.Build([Item(IntrastatFlows.Sales, line)], Request("entratel"), Today));
        Assert.Throws<ArgumentNullException>(() => IntrastatFileBuilder.Build(null!, Request("entratel"), Today));
        Assert.Throws<ArgumentNullException>(() => IntrastatFileBuilder.Build([], null!, Today));
    }

    private static IntrastatFileRequest Request(string channel) => new()
    {
        Channel = new Optional<string?>(channel),
        CustomsSectionCode = new Optional<string?>("1"),
        SenderCode = new Optional<string?>("ab1"),
    };

    private static IntrastatDeclarationLine Goods() => new()
    {
        Section = IntrastatSections.Goods,
        LineNumber = 1,
        PartnerCountryCode = "DE",
        PartnerVatNumber = "123456789",
        AmountEur = 100,
        TransactionNatureA = "1",
        Cn8Code = "84713000",
    };

    private static IntrastatFileDeclaration Item(string flow, params IntrastatDeclarationLine[] lines)
    {
        var declaration = new IntrastatDeclaration { Flow = flow, Year = 2026, Period = 3, ReferenceNumber = 7, ObligatedVatNumber = "12345678901" };
        return new IntrastatFileDeclaration(declaration, lines);
    }
}
