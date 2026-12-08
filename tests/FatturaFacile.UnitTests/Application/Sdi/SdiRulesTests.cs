// <copyright file="SdiRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Application.Sdi.Integration;
using FatturaFacile.Application.Sdi.Passive;
using FatturaFacile.Application.Sdi.Transmissions;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.UnitTests.Application.Sdi;

public sealed class SdiRulesTests
{
    [Theory]
    [InlineData(1, "00001")]
    [InlineData(36, "00010")]
    [InlineData(SdiFileNames.MaximumProgressive, "ZZZZZ")]
    public void Encode_WritesFiveBase36Characters(int counter, string expected) => Assert.Equal(expected, SdiFileNames.Encode(counter));

    [Theory]
    [InlineData(0)]
    [InlineData(SdiFileNames.MaximumProgressive + 1)]
    public void Encode_RefusesACounterOutOfRange(int counter) => Assert.Throws<ArgumentOutOfRangeException>(() => SdiFileNames.Encode(counter));

    [Fact]
    public void FileNames_UseTheVatDigits_ThenTheFiscalCode_ThenAPlaceholder()
    {
        var tenant = new Tenant("Acme", "Acme SA");
        Assert.Equal("IT99999999999_00001.xml", SdiFileNames.ForInvoice(tenant, 1));

        tenant.SetFiscalIdentifiers("rssmra80a01h501u", null, null);
        Assert.Equal("ITRSSMRA80A01H501U_00001.xml", SdiFileNames.ForInvoice(tenant, 1));

        tenant.SetFiscalIdentifiers(null, "IT12345678903", null);
        Assert.Equal("IT12345678903_00002.xml", SdiFileNames.ForInvoice(tenant, 2));
        Assert.Equal("IT12345678903_00002.xml.p7m", SdiFileNames.ForRevision(tenant, null, 2, "xml.p7m"));

        var configuration = new SdiConfiguration();
        configuration.SetTransmitter("CH", "ABC");
        Assert.Equal("CHABC_00003.xml", SdiFileNames.ForRevision(tenant, configuration, 3, "xml"));
    }

    [Theory]
    [InlineData("IT12345678903_0001A.xml", "0001A")]
    [InlineData("IT1_00002", "00002")]
    [InlineData("plain.xml", "plain")]
    public void ProgressiveOf_ReadsTheLastPart(string fileName, string expected) => Assert.Equal(expected, SdiFileNames.ProgressiveOf(fileName));

    [Theory]
    [InlineData("12345678903", true)]
    [InlineData("12345678901", false)]
    [InlineData("00000000000", false)]
    [InlineData("123", false)]
    public void VatNumber_IsCheckedByItsDigit(string value, bool expected) => Assert.Equal(expected, ItalianTaxCodes.IsValidVatNumber(value));

    [Theory]
    [InlineData("RSSMRA80A01H501U", true)]
    [InlineData("rssmra80a01h501u", true)]
    [InlineData("RSSMRA80A01H501A", false)]
    [InlineData("12345678903", true)]
    [InlineData("RSS-RA80A01H501U", false)]
    [InlineData("SHORT", false)]
    public void FiscalCode_IsCheckedByItsControlCharacter(string value, bool expected) => Assert.Equal(expected, ItalianTaxCodes.IsValidFiscalCode(value));

    [Theory]
    [InlineData("DE", null, "services", "TD17")]
    [InlineData("de", null, "goods", "TD18")]
    [InlineData("CH", null, "goods", "TD19")]
    [InlineData("DE", null, null, null)]
    [InlineData("IT", "N6.1", null, "TD16")]
    [InlineData(null, null, "services", null)]
    public void Detect_ChoosesTheIntegrationType(string? country, string? nature, string? kind, string? expected)
    {
        var line = new PassiveInvoiceLine(Guid.CreateVersion7(), 1, "Line", 1m, 1m, 0m);
        line.SetDetails(1m, null, nature);

        Assert.Equal(expected, SupplierIntegrationDetector.Detect(country, [line], kind));
    }

    [Fact]
    public void IsCandidate_ForForeignSuppliersAndDomesticReverseCharge()
    {
        Assert.True(SupplierIntegrationDetector.IsCandidate("FR", []));
        Assert.False(SupplierIntegrationDetector.IsCandidate("IT", []));
    }

    [Fact]
    public void Receipt_ReadsIdentifierMessageOutcomeAndErrors()
    {
        var receipt = SdiReceipt.Parse("<NotificaScarto><IdentificativoSdI>7</IdentificativoSdI><MessageId>m1</MessageId><ListaErrori><Errore><Codice>00404</Codice><Descrizione>Dup</Descrizione></Errore></ListaErrori></NotificaScarto>");
        var unreadable = SdiReceipt.Parse("not xml");

        Assert.Equal("7", receipt.SdiIdentifier);
        Assert.Equal("m1", receipt.MessageId);
        Assert.Equal("00404", Assert.Single(receipt.Errors).Code);
        Assert.Null(unreadable.SdiIdentifier);
        Assert.Empty(unreadable.Errors);
    }

    [Fact]
    public void Renderers_RefuseWhatIsNotFatturaPa()
    {
        Assert.Throws<BusinessRuleViolationException>(() => FatturaPaHtmlRenderer.Render("<Other/>"));
        Assert.Throws<BusinessRuleViolationException>(() => FatturaPaStylesheetRenderer.Render("broken", null));
    }

    [Theory]
    [InlineData("FPR12")]
    [InlineData("FPA12")]
    [InlineData("FSM10")]
    public void Stylesheets_RenderEveryFormatAsUtf8(string version)
    {
        var xml = $"<p:FatturaElettronica xmlns:p=\"urn:test\" versione=\"{version}\"><FatturaElettronicaHeader/><FatturaElettronicaBody/></p:FatturaElettronica>";

        var html = FatturaPaStylesheetRenderer.Render(xml, FatturaPaStylesheetRenderer.Ministerial);
        var plain = FatturaPaStylesheetRenderer.Render(xml, FatturaPaStylesheetRenderer.AssoSoftware);

        Assert.DoesNotContain("utf-16", html, StringComparison.OrdinalIgnoreCase);
        Assert.StartsWith("<!DOCTYPE html>", plain, StringComparison.Ordinal);
    }

    [Fact]
    public void SchemaValidator_ReportsMalformedUndeclaredAndInvalidFiles()
    {
        Assert.Single(FatturaPaSchemaValidator.Errors("<broken"));
        Assert.Contains("not declared", Assert.Single(FatturaPaSchemaValidator.Errors("<Other/>")), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Validators_RejectValuesOutsideTheirLists()
    {
        var simulate = await new SimulateSdiNotificationCommandValidator()
            .ValidateAsync(new SimulateSdiNotificationCommand(Guid.CreateVersion7(), "XX", "EC09", new string('1', 11), null));
        var integration = await new GenerateSupplierIntegrationCommandValidator()
            .ValidateAsync(new GenerateSupplierIntegrationCommand(Guid.CreateVersion7(), "both", null, 101m, "N99", new string('d', 1001), new string('n', 2001)));
        var envelopes = await new ListFpaDocumentsQueryValidator().ValidateAsync(new ListFpaDocumentsQuery("sideways", new string('s', 31), null, 101));
        var transmissions = await new ListSdiTransmissionsQueryValidator().ValidateAsync(new ListSdiTransmissionsQuery("zzz", new string('s', 101), null, 0));
        var passive = await new ImportSdiPassiveFileCommandValidator().ValidateAsync(new ImportSdiPassiveFileCommand("a.pdf", new byte[] { 1 }, "yes"));

        Assert.Equal(["type", "outcome", "error_code"], simulate.Errors.Select(e => e.PropertyName));
        Assert.Equal(["supply_kind", "tax_rate", "vat_nature", "description", "notes"], integration.Errors.Select(e => e.PropertyName));
        Assert.Equal(["direction", "status", "per_page"], envelopes.Errors.Select(e => e.PropertyName));
        Assert.Equal(["status", "search", "per_page"], transmissions.Errors.Select(e => e.PropertyName));
        Assert.Equal(["file", "preview_only"], passive.Errors.Select(e => e.PropertyName));
    }
}
