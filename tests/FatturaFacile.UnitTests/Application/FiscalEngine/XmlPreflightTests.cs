// <copyright file="XmlPreflightTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalEngine;
using FatturaFacile.Application.FiscalEngine.Xml;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.FiscalEngine;

public sealed class XmlPreflightTests
{
    private const string Receipt =
        "<RT><identificativoUnivocoVersamento>IUV1</identificativoUnivocoVersamento><codiceContestoPagamento>C1</codiceContestoPagamento>"
        + "<identificativoPSP>P1</identificativoPSP><importoTotalePagato>10.00</importoTotalePagato><dataEsitoSingoloPagamento>2026-01-01</dataEsitoSingoloPagamento></RT>";

    private const string Flow =
        "<FlussoRiversamento><identificativoFlusso>F1</identificativoFlusso><identificativoUnivocoRegolamento>R</identificativoUnivocoRegolamento>"
        + "<dataOraFlusso>2026-01-01T10:00:00</dataOraFlusso><numeroTotalePagamenti>1</numeroTotalePagamenti><importoTotalePagamenti>1.00</importoTotalePagamenti>"
        + "<datiSingoliPagamenti><identificativoUnivocoVersamento>I</identificativoUnivocoVersamento><singoloImportoPagato>1.00</singoloImportoPagato></datiSingoliPagamenti></FlussoRiversamento>";

    private const string XbrlOpen =
        "<xbrli:xbrl xmlns:xbrli=\"http://www.xbrl.org/2003/instance\" xmlns:link=\"http://www.xbrl.org/2003/linkbase\" "
        + "xmlns:xlink=\"http://www.w3.org/1999/xlink\" xmlns:t=\"urn:t\" xmlns:iso4217=\"http://www.xbrl.org/2003/iso4217\">";

    private const string Xbrl = XbrlOpen
        + "<link:schemaRef xlink:type=\"simple\" xlink:href=\"t.xsd\"/><xbrli:context id=\"c\"><xbrli:entity><xbrli:identifier scheme=\"urn:s\">X</xbrli:identifier></xbrli:entity>"
        + "<xbrli:period><xbrli:instant>2026-12-31</xbrli:instant></xbrli:period></xbrli:context><xbrli:unit id=\"u\"><xbrli:measure>iso4217:EUR</xbrli:measure></xbrli:unit>"
        + "<t:Cash contextRef=\"c\" unitRef=\"u\" decimals=\"2\">1.00</t:Cash></xbrli:xbrl>";

    [Fact]
    public void Schemas_AreSortedByIdentifier()
    {
        var schemas = Pipeline().Schemas();

        Assert.Equal(
            ["ebill", "fatturapa", "lipe", "pagopa-fdr", "pagopa-rt", "pain.001", "pain.008", "suissetax", "xbrl"],
            schemas.Select(s => s.Schema));
    }

    [Theory]
    [InlineData("fatturapa")]
    [InlineData("lipe")]
    [InlineData("suissetax")]
    [InlineData("ebill")]
    [InlineData("pain.001")]
    [InlineData("pain.008")]
    [InlineData("pagopa-rt")]
    [InlineData("pagopa-fdr")]
    [InlineData("xbrl")]
    public void Check_RefusesAForeignRootAndMalformedText(string schema)
    {
        var foreign = Pipeline().Check(schema, "<a/>");
        var malformed = Pipeline().Check(schema, "<a");

        Assert.False(foreign.Valid);
        Assert.NotEmpty(foreign.Errors);
        Assert.False(malformed.Valid);
        Assert.NotEmpty(malformed.Errors);
    }

    [Theory]
    [InlineData(Receipt, "pagopa-rt")]
    [InlineData(Flow, "pagopa-fdr")]
    [InlineData(Xbrl, "xbrl")]
    public void Check_AcceptsAValidDocumentOfTheDetectedSchema(string xml, string schema)
    {
        var detected = XmlPreflightPipeline.Detect(xml);

        var report = Pipeline().Check(schema, xml);

        Assert.Equal(schema, detected);
        Assert.Empty(report.Errors);
        Assert.True(report.Checked && report.Valid);
    }

    [Theory]
    [InlineData("<FatturaElettronica/>", "fatturapa")]
    [InlineData("<Fornitura xmlns=\"urn:www.agenziaentrate.gov.it:specificheTecniche:sco:ivp\"/>", "lipe")]
    [InlineData("<vatDeclaration xmlns=\"http://www.ech.ch/xmlns/eCH-0217/2\"/>", "suissetax")]
    [InlineData("<invoice xmlns=\"urn:swiss-ebill:invoice:1\"/>", "ebill")]
    [InlineData("<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.001.001.03\"/>", "pain.001")]
    [InlineData("<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.008.001.02\"/>", "pain.008")]
    [InlineData("<paaSILInviaRT/>", "pagopa-rt")]
    [InlineData("<FDR/>", "pagopa-fdr")]
    [InlineData("<a/>", null)]
    [InlineData("<a", null)]
    public void Detect_ReadsTheRootAndItsNamespace(string xml, string? schema) => Assert.Equal(schema, XmlPreflightPipeline.Detect(xml));

    [Theory]
    [InlineData("urn:iso:std:iso:20022:tech:xsd:pain.001.001.03")]
    [InlineData("urn:iso:std:iso:20022:tech:xsd:pain.001.001.09")]
    public void Pain001_ValidatesWithTheSchemaOfTheNamespace(string space)
    {
        var errors = new Pain001SchemaCheck().Errors($"<Document xmlns=\"{space}\"/>");

        Assert.Contains(space, Assert.Single(errors), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("pagopa-rt")]
    [InlineData("xbrl")]
    public void Check_RefusesADocumentTypeDeclaration(string schema)
    {
        var report = Pipeline().Check(schema, "<!DOCTYPE a [<!ENTITY x \"y\">]><RT/>");

        Assert.False(report.Valid);
    }

    [Fact]
    public void Xbrl_ReportsUnknownReferences()
    {
        var errors = new XbrlInstanceCheck().Errors(
            XbrlOpen + "<link:schemaRef xlink:type=\"simple\" xlink:href=\"\"/><t:Cash contextRef=\"zz\" unitRef=\"u\">1</t:Cash></xbrli:xbrl>");

        Assert.Contains("The XBRL schemaRef has no xlink:href.", errors);
        Assert.Contains("The XBRL instance has no context.", errors);
        Assert.Contains("The fact t:Cash refers to the unknown context \"zz\".", errors);
        Assert.Contains("The fact t:Cash refers to the unknown unit \"u\".", errors);
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, "pagopa-rt")]
    public void Check_SkipsDisabledSchemas(bool enabled, string? disabled)
    {
        var options = new FiscalEngineOptions { PreflightEnabled = enabled };
        if (disabled is not null)
        {
            options.DisabledSchemas.Add(disabled);
        }

        var report = Pipeline(options).Check("pagopa-rt", "<a/>");

        Assert.Equal((false, true), (report.Checked, report.Valid));
    }

    [Fact]
    public void Check_RefusesAnUnknownSchema()
    {
        var error = Assert.Throws<BusinessRuleViolationException>(() => Pipeline().Check("none", "<a/>"));

        Assert.Equal(FiscalEngineErrors.UnknownXmlSchema, error.Code);
    }

    [Fact]
    public async Task Handler_DetectsTheSchema_OrRefuses()
    {
        var handler = new PreflightXmlQueryHandler(Pipeline());

        var report = await handler.Handle(new PreflightXmlQuery(Receipt, null), CancellationToken.None);
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new PreflightXmlQuery("<a/>", null), CancellationToken.None));
        var schemas = await new ListXmlSchemasQueryHandler(Pipeline()).Handle(new ListXmlSchemasQuery(), CancellationToken.None);

        Assert.Equal("pagopa-rt", report.Schema);
        Assert.Equal(FiscalEngineErrors.XmlSchemaUndetected, error.Code);
        Assert.Equal(9, schemas.Count);
    }

    [Theory]
    [InlineData(null, null, false)]
    [InlineData("<a/>", "xbrl", true)]
    [InlineData("<a/>", "0123456789012345678901234567890", false)]
    public void Validator_ChecksTheRequest(string? xml, string? schema, bool valid) =>
        Assert.Equal(valid, new PreflightXmlQueryValidator().Validate(new PreflightXmlQuery(xml, schema)).IsValid);

    private static XmlPreflightPipeline Pipeline(FiscalEngineOptions? options = null) => new(
        [
            new FatturaPaSchemaCheck(),
            new LipeSchemaCheck(),
            new SuisseTaxSchemaCheck(),
            new EbillSchemaCheck(),
            new Pain001SchemaCheck(),
            new Pain008SchemaCheck(),
            new PagoPaReceiptCheck(),
            new PagoPaReportingFlowCheck(),
            new XbrlInstanceCheck(),
        ],
        Options.Create(options ?? new FiscalEngineOptions()));
}
