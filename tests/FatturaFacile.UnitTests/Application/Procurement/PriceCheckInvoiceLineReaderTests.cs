// <copyright file="PriceCheckInvoiceLineReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PriceChecks;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PriceCheckInvoiceLineReaderTests
{
    private const string Article = "<CodiceArticolo><CodiceTipo>SKU</CodiceTipo><CodiceValore>PN-1</CodiceValore></CodiceArticolo>";

    [Fact]
    public void Read_ReturnsTheCodeDescriptionQuantityAndPriceOfEveryLine()
    {
        var xml = FatturaPaXml.Document(lines: FatturaPaXml.Line(1, "Bolt", 10m, 2.5m, 25m, 22m, Article) + FatturaPaXml.Line(2, "Nut", 4m, 1m, 4m, 22m));

        var lines = PriceCheckInvoiceLineReader.Read(xml);

        Assert.Equal(2, lines.Count);
        Assert.Equal(new PriceCheckLineInput { Code = "PN-1", Description = "Bolt", Quantity = 10m, UnitPrice = 2.5m }, lines[0]);
        Assert.Equal(new PriceCheckLineInput { Code = null, Description = "Nut", Quantity = 4m, UnitPrice = 1m }, lines[1]);
    }

    [Fact]
    public void Read_AMissingQuantityIsNullAndAMissingPriceIsZero()
    {
        const string xml = "<Body xmlns=\"http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2\"><DettaglioLinee><Descrizione>Service</Descrizione><PrezzoUnitario></PrezzoUnitario></DettaglioLinee></Body>";

        var line = Assert.Single(PriceCheckInvoiceLineReader.Read(xml));

        Assert.Equal(new PriceCheckLineInput { Description = "Service", Quantity = null, UnitPrice = 0m }, line);
    }

    [Fact]
    public void Read_APriceThatIsNotANumberCountsAsZero()
    {
        const string xml = "<Body><DettaglioLinee><PrezzoUnitario>abc</PrezzoUnitario></DettaglioLinee></Body>";

        Assert.Equal(0m, Assert.Single(PriceCheckInvoiceLineReader.Read(xml)).UnitPrice);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Read_AnInvoiceWithoutXmlCannotBeRead(string? xml)
    {
        var exception = Assert.Throws<RequestValidationException>(() => PriceCheckInvoiceLineReader.Read(xml));

        Assert.Equal("Give the invoice lines: this supplier invoice has no XML to read them from.", Assert.Single(exception.Errors["procurement"]));
    }

    [Fact]
    public void Read_BrokenXmlCannotBeRead()
    {
        var exception = Assert.Throws<RequestValidationException>(() => PriceCheckInvoiceLineReader.Read("<Body><DettaglioLinee>"));

        Assert.Equal("The XML of this supplier invoice cannot be read.", Assert.Single(exception.Errors["procurement"]));
    }

    [Fact]
    public void Read_AnExternalEntityIsRefused()
    {
        const string xml = "<!DOCTYPE d [<!ENTITY x SYSTEM \"file:///etc/passwd\">]><Body><DettaglioLinee><Descrizione>&x;</Descrizione></DettaglioLinee></Body>";

        _ = Assert.Throws<RequestValidationException>(() => PriceCheckInvoiceLineReader.Read(xml));
    }

    [Fact]
    public void Read_XmlWithoutLinesIsRefused()
    {
        var exception = Assert.Throws<RequestValidationException>(() => PriceCheckInvoiceLineReader.Read("<Body><Other/></Body>"));

        Assert.Equal("This supplier invoice has no lines in its XML.", Assert.Single(exception.Errors["procurement"]));
    }
}
