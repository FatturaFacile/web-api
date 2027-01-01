// <copyright file="CatalogFileParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.UnitTests.SupplierCatalogs;

/// <summary>Reading of the supplier price lists.</summary>
public sealed class CatalogFileParserTests
{
    /// <summary>A delimited list is read by its column aliases and bad lines are reported.</summary>
    [Fact]
    public void Csv_ReadsTheColumnsAndReportsBadLines()
    {
        var errors = new List<CatalogRowError>();

        var records = CatalogFileParser.Parse(
            CatalogVocabulary.FormatCsv, "sku;ean;description;price;etim_class\nA1;4006381333931;Cable;12.5;ec000001\n;;No code;3\n", new CatalogParseOptions(), errors);

        var record = Assert.Single(records);
        Assert.Equal("A1", record.Sku);
        Assert.Equal(12.5m, record.ListPrice);
        Assert.Equal("EC000001", record.EtimClass);
        _ = Assert.Single(errors);
    }

    /// <summary>A list without the required columns is rejected.</summary>
    [Fact]
    public void Csv_RequiresCodeAndPrice()
    {
        var errors = new List<CatalogRowError>();

        Assert.Empty(CatalogFileParser.Parse(CatalogVocabulary.FormatCsv, "a;b\n1;2\n", new CatalogParseOptions(), errors));
        _ = Assert.Single(errors);
    }

    /// <summary>A DATANORM article record carries its price with implied decimals.</summary>
    [Fact]
    public void Datanorm_ReadsTheArticleRecords()
    {
        var errors = new List<CatalogRowError>();

        var records = CatalogFileParser.Parse(CatalogVocabulary.FormatDatanorm4, "V;040\nA;N;ART1;0;Pipe;16 mm;1;0;1250;GRP\n", new CatalogParseOptions(), errors);

        var record = Assert.Single(records);
        Assert.Equal("ART1", record.Sku);
        Assert.Equal(12.5m, record.ListPrice);
        Assert.False(record.IsNetPrice);
        Assert.Equal("GRP", record.DiscountFamily);
    }

    /// <summary>A BMEcat document is read article by article.</summary>
    [Fact]
    public void BmeCat_ReadsTheArticles()
    {
        const string Xml = "<BMECAT><ARTICLE><SUPPLIER_AID>X1</SUPPLIER_AID><ARTICLE_DETAILS><DESCRIPTION_SHORT>Lamp</DESCRIPTION_SHORT></ARTICLE_DETAILS>"
            + "<ARTICLE_PRICE price_type=\"net_customer\"><PRICE_AMOUNT>4.20</PRICE_AMOUNT></ARTICLE_PRICE></ARTICLE></BMECAT>";
        var errors = new List<CatalogRowError>();

        var record = Assert.Single(CatalogFileParser.Parse(CatalogVocabulary.FormatBmeCat12, Xml, new CatalogParseOptions(), errors));

        Assert.Equal("X1", record.Sku);
        Assert.Equal(4.2m, record.ListPrice);
        Assert.True(record.IsNetPrice);
        Assert.Empty(errors);
    }

    /// <summary>A delimited METEL discount file gives one rule per family.</summary>
    [Fact]
    public void Discounts_ReadsTheFamilies()
    {
        var errors = new List<CatalogRowError>();

        var records = CatalogFileParser.ParseDiscounts("brand;family;description;d1;d2;d3;from\nABB;CAB;Cables;3000;500;0;20270101\n", new CatalogParseOptions(), errors);

        var record = Assert.Single(records);
        Assert.Equal("ABB:CAB", record.Code);
        Assert.Empty(errors);
    }

    /// <summary>The format is recognised from the first lines.</summary>
    /// <param name="text">The text.</param>
    /// <param name="format">The format.</param>
    [Theory]
    [InlineData("sku;price\n", CatalogVocabulary.FormatCsv)]
    [InlineData("V;040;x\n", CatalogVocabulary.FormatDatanorm4)]
    [InlineData("V;050;x\n", CatalogVocabulary.FormatDatanorm5)]
    [InlineData("<BMECAT version=\"1.2\"></BMECAT>", CatalogVocabulary.FormatBmeCat12)]
    public void Detector_RecognisesTheFormat(string text, string format) => Assert.Equal(format, CatalogFormatDetector.Detect(text));
}
