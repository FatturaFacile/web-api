// <copyright file="FatturaPaReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class FatturaPaReaderTests
{
    [Fact]
    public void Parse_ReadsTheSupplierTheRecipientAndTheDocument()
    {
        var lines = FatturaPaXml.Line(1, "Consulting", 2m, 50m, 100m, 22m, "<DataInizioPeriodo>2026-01-01</DataInizioPeriodo><DataFinePeriodo>2026-03-31</DataFinePeriodo><Natura>N4</Natura>");
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1", "2026-06-10", dueDate: "2026-07-10", lines: lines), supplierFiscalCode: "RSSMRA80A01H501U");

        var file = FatturaPaReader.Parse(xml);

        Assert.Equal(new FatturaPaParty("IT", FatturaPaXml.SupplierVat, "RSSMRA80A01H501U", "Fornitore SRL"), file.Supplier);
        Assert.Equal(PassiveInvoicesHarness.TenantVat, file.RecipientVat);
        Assert.Null(file.RecipientFiscalCode);
        var document = Assert.Single(file.Documents);
        Assert.Equal("TD01", document.DocumentType);
        Assert.Equal("EUR", document.Currency);
        Assert.Equal(new DateOnly(2026, 6, 10), document.Date);
        Assert.Equal("F-1", document.Number);
        Assert.Equal((122m, 100m, 22m, 0m), (document.Total, document.Net, document.Tax, document.SplitPaymentTax));
        Assert.Equal(new DateOnly(2026, 7, 10), document.DueDate);
        Assert.Equal(0m, document.StampDuty);
        Assert.Empty(document.Withholdings);
        var line = Assert.Single(document.Lines);
        Assert.Equal(new FatturaPaLine(1, "Consulting", 2m, "pz", 50m, 100m, 22m, "N4", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)), line);
    }

    [Fact]
    public void Parse_ReadsEveryBodyOfAFileWithADefaultNamespace()
    {
        var bodies = FatturaPaXml.Document("F-1") + FatturaPaXml.Document("F-2", type: "TD04");
        var xml = FatturaPaXml.File(bodies, rootOpen: "<FatturaElettronica xmlns=\"http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2\">", rootClose: "</FatturaElettronica>");

        var file = FatturaPaReader.Parse(xml);

        Assert.Equal(["F-1", "F-2"], file.Documents.Select(d => d.Number));
        Assert.Equal("TD04", file.Documents[1].DocumentType);
    }

    [Fact]
    public void Parse_SeparatesTheSplitPaymentVat()
    {
        const string summaries = "<DatiRiepilogo><ImponibileImporto>100.00</ImponibileImporto><Imposta>22.00</Imposta><EsigibilitaIVA>S</EsigibilitaIVA></DatiRiepilogo>"
            + "<DatiRiepilogo><ImponibileImporto>50.00</ImponibileImporto><Imposta>11.00</Imposta><EsigibilitaIVA>I</EsigibilitaIVA></DatiRiepilogo>";

        var document = FatturaPaReader.Parse(FatturaPaXml.File(FatturaPaXml.Document(total: null, summaries: summaries))).Documents[0];

        Assert.Equal((150m, 33m, 22m), (document.Net, document.Tax, document.SplitPaymentTax));
        Assert.Equal(183m, document.Total);
    }

    [Fact]
    public void Parse_ComputesTheTaxableAmountOfAWithholdingFromItsRate()
    {
        var general = FatturaPaXml.Withholding("rt02", "20.00", "20.00", "A") + FatturaPaXml.Withholding(type: "RT01", amount: "5.00", rate: "0", reason: "B");
        var lines = FatturaPaXml.Line(1, "Fee", 1m, 100m, 100m, 22m, "<Ritenuta>SI</Ritenuta>") + FatturaPaXml.Line(2, "Costs", 1m, 40m, 40m, 22m);
        const string fund = "<DatiCassaPrevidenziale><ImportoContributoCassa>4.005</ImportoContributoCassa><Ritenuta>si</Ritenuta></DatiCassaPrevidenziale><DatiCassaPrevidenziale><ImportoContributoCassa>9.00</ImportoContributoCassa></DatiCassaPrevidenziale>";

        var document = FatturaPaReader.Parse(FatturaPaXml.File(FatturaPaXml.Document(extraGeneral: general + fund, lines: lines))).Documents[0];

        Assert.Equal(2, document.Withholdings.Count);
        Assert.Equal(new FatturaPaWithholding("RT02", 20m, 20m, "A", 100m), document.Withholdings[0]);
        Assert.Equal(new FatturaPaWithholding("RT01", 5m, 0m, "B", 104.01m), document.Withholdings[1]);
    }

    [Fact]
    public void Parse_AppliesTheDefaultsOfAMinimalDocument()
    {
        var minimal = FatturaPaXml.Document(total: null, lines: "<DettaglioLinee><NumeroLinea>x</NumeroLinea><PrezzoUnitario>10</PrezzoUnitario></DettaglioLinee>")
            .Replace("<TipoDocumento>TD01</TipoDocumento>", string.Empty, StringComparison.Ordinal)
            .Replace("<Divisa>EUR</Divisa>", string.Empty, StringComparison.Ordinal)
            .Replace("<Data>2026-06-10</Data>", "<Data>2026-06-10T10:00:00</Data>", StringComparison.Ordinal);
        const string stamp = "<DatiBollo><ImportoBollo>2.00</ImportoBollo></DatiBollo>";
        var xml = FatturaPaXml.File(minimal.Replace("</DatiGeneraliDocumento>", stamp + "</DatiGeneraliDocumento>", StringComparison.Ordinal), supplierVat: null, supplierFiscalCode: "RSSMRA80A01H501U", supplierName: "<Nome>Mario</Nome><Cognome>Rossi</Cognome>", recipientVat: null, recipientFiscalCode: "RSSMRA80A01H501U");

        var file = FatturaPaReader.Parse(xml);

        Assert.Equal(new FatturaPaParty("IT", null, "RSSMRA80A01H501U", "Mario Rossi"), file.Supplier);
        Assert.Null(file.RecipientVat);
        Assert.Equal("RSSMRA80A01H501U", file.RecipientFiscalCode);
        var document = file.Documents[0];
        Assert.Equal("TD01", document.DocumentType);
        Assert.Equal("EUR", document.Currency);
        Assert.Equal(new DateOnly(2026, 6, 10), document.Date);
        Assert.Equal(122m, document.Total);
        Assert.Equal(2m, document.StampDuty);
        Assert.Null(document.DueDate);
        var line = Assert.Single(document.Lines);
        Assert.Equal(1, line.LineNumber);
        Assert.Equal(string.Empty, line.Description);
        Assert.Null(line.Quantity);
        Assert.Equal(10m, line.UnitPrice);
        Assert.Equal(0m, line.LineTotal);
    }

    [Fact]
    public void Parse_UppercasesTheCountryAndTruncatesTheLongLineAttributes()
    {
        var extra = $"<UnitaMisura>{new string('u', 60)}</UnitaMisura>";
        var line = $"<DettaglioLinee><NumeroLinea>3</NumeroLinea><Descrizione>X</Descrizione>{extra}<Natura>{new string('n', 12)}</Natura><DataInizioPeriodo>2026-05-01</DataInizioPeriodo><DataFinePeriodo>2026-04-01</DataFinePeriodo></DettaglioLinee>";
        var xml = FatturaPaXml.File(FatturaPaXml.Document(lines: line), supplierCountry: "de");

        var file = FatturaPaReader.Parse(xml);

        Assert.Equal("DE", file.Supplier.Country);
        var parsed = file.Documents[0].Lines[0];
        Assert.Equal(3, parsed.LineNumber);
        Assert.Equal(50, parsed.UnitOfMeasure!.Length);
        Assert.Equal(10, parsed.VatNature!.Length);
        Assert.Null(parsed.CompetenceStart);
        Assert.Null(parsed.CompetenceEnd);
    }

    [Fact]
    public void Parse_NullXml_Throws() =>
        Assert.Throws<ArgumentNullException>(() => FatturaPaReader.Parse(null!));

    [Theory]
    [InlineData("<not xml")]
    [InlineData("<!DOCTYPE FatturaElettronica [<!ENTITY x \"y\">]><FatturaElettronica/>")]
    [InlineData("<Other/>")]
    [InlineData("")]
    public void Parse_RefusesDocumentsThatAreNotFatturaPa(string xml)
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() => FatturaPaReader.Parse(xml));

        Assert.Equal(FatturaPaReader.InvalidFileCode, exception.Code);
    }

    [Fact]
    public void Parse_ReportsTheXmlErrorAsAParameter()
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() => FatturaPaReader.Parse("<a><b></a>"));

        Assert.True(exception.Parameters.ContainsKey("reason"));
    }

    [Fact]
    public void Parse_RefusesAFileWithoutSupplierOrBody()
    {
        var noSupplier = "<FatturaElettronica><FatturaElettronicaHeader/>" + FatturaPaXml.Document() + "</FatturaElettronica>";
        var noBody = FatturaPaXml.File(string.Empty);

        Assert.Equal(FatturaPaReader.InvalidFileCode, Assert.Throws<BusinessRuleViolationException>(() => FatturaPaReader.Parse(noSupplier)).Code);
        Assert.Equal(FatturaPaReader.InvalidFileCode, Assert.Throws<BusinessRuleViolationException>(() => FatturaPaReader.Parse(noBody)).Code);
    }

    [Theory]
    [InlineData("ITA", "12345678901", null)]
    [InlineData("1T", "12345678901", null)]
    [InlineData("IT", "1234567890123456789012345678901", null)]
    [InlineData("IT", "12345678901", "1234567890123456789012345678901")]
    public void Parse_RefusesAnInvalidSupplierIdentity(string country, string vat, string? fiscalCode)
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), supplierVat: vat, supplierCountry: country, supplierFiscalCode: fiscalCode);

        Assert.Equal(FatturaPaReader.InvalidFileCode, Assert.Throws<BusinessRuleViolationException>(() => FatturaPaReader.Parse(xml)).Code);
    }

    [Theory]
    [InlineData("", "2026-06-10", "TD01", "EUR")]
    [InlineData("F-1", "10/06/2026", "TD01", "EUR")]
    [InlineData("F-1", "", "TD01", "EUR")]
    [InlineData("F-1", "2026-06-10", "TD01", "EU")]
    [InlineData("F-1", "2026-06-10", "TD0123456789", "EUR")]
    public void Parse_RefusesADocumentWithoutAValidHeader(string number, string date, string type, string currency)
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(number, date, type, currency: currency));

        Assert.Equal(FatturaPaReader.InvalidFileCode, Assert.Throws<BusinessRuleViolationException>(() => FatturaPaReader.Parse(xml)).Code);
    }

    [Fact]
    public void Parse_RefusesANumberLongerThanTheColumn()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(new string('9', 256)));

        Assert.Equal(FatturaPaReader.InvalidFileCode, Assert.Throws<BusinessRuleViolationException>(() => FatturaPaReader.Parse(xml)).Code);
    }
}
