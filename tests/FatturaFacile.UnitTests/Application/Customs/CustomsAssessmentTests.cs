// <copyright file="CustomsAssessmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Customs.Assessments;
using FatturaFacile.Application.Customs.Portal;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Customs;

/// <summary>Unit tests of the assessment decisions.</summary>
public sealed class CustomsAssessmentTests
{
    private const string Namespace = "http://www.e-dec.ch/xml/schema/edecReceiptResponse/v3";

    /// <summary>A decision gives its number, amounts and VAT by rate.</summary>
    [Fact]
    public void Parse_ReadsTheDecision()
    {
        var parsed = CustomsAssessmentParser.Parse(Decision(
            "<valuationSummary><dutyAndAdditionalTaxes><totalAmount>12.50</totalAmount></dutyAndAdditionalTaxes><VAT><totalAmount>16.2</totalAmount><amountNotCharged>1</amountNotCharged></VAT></valuationSummary>"
            + "<goodsItem><valuationDetails><VAT><rate>8.1</rate><basisForAssessment>100</basisForAssessment><amount>8.1</amount></VAT></valuationDetails></goodsItem>"
            + "<goodsItem><valuationDetails><VAT><rate>8.1</rate><basisForAssessment>100</basisForAssessment><amount>8.1</amount></VAT></valuationDetails></goodsItem>"));

        Assert.Equal("26CH1", parsed.Mrn);
        Assert.Equal(2, parsed.Version);
        Assert.Equal(new DateOnly(2026, 3, 10), parsed.DocumentDate);
        Assert.Equal(12.5m, parsed.DutyAmount);
        Assert.Equal(16.2m, parsed.VatAmount);
        Assert.True(parsed.AmountNotCharged);
        Assert.Equal(new CustomsVatGroup(8.1m, 200m, 16.2m), Assert.Single(parsed.VatByRate));
        Assert.NotEmpty(parsed.SchemaErrors);
    }

    /// <summary>Files that are no decision are refused.</summary>
    /// <param name="content">The file.</param>
    [Theory]
    [InlineData("no xml")]
    [InlineData("<nothing/>")]
    [InlineData("<!DOCTYPE a [<!ENTITY e \"x\">]><a>&e;</a>")]
    [InlineData("<receiptRequestResponse xmlns=\"http://www.e-dec.ch/xml/schema/edecReceiptResponse/v3\"><taxationDecisionVAT/></receiptRequestResponse>")]
    public void Parse_RefusesOtherFiles(string content) =>
        Assert.Throws<BusinessRuleViolationException>(() => CustomsAssessmentParser.Parse(Encoding.UTF8.GetBytes(content)));

    /// <summary>An unreadable amount is refused.</summary>
    [Fact]
    public void Parse_RefusesAnUnreadableAmount() =>
        Assert.Throws<BusinessRuleViolationException>(() => CustomsAssessmentParser.Parse(Decision(
            "<valuationSummary><dutyAndAdditionalTaxes><totalAmount>abc</totalAmount></dutyAndAdditionalTaxes></valuationSummary>")));

    /// <summary>A signed message keeps its envelope beside the decision.</summary>
    [Fact]
    public void Open_UnwrapsAnEnvelope()
    {
        var envelope = Encoding.UTF8.GetBytes("<Envelope><Body><a/></Body></Envelope>");

        var opened = CustomsAssessmentParser.Open(envelope);

        Assert.Equal("<a />", Encoding.UTF8.GetString(opened.Xml.Span));
        Assert.True(opened.SignedEnvelope.HasValue);
        Assert.Throws<BusinessRuleViolationException>(() => CustomsAssessmentParser.Open(Encoding.UTF8.GetBytes("<Envelope/>")));
    }

    /// <summary>No signature is ever reported as verified.</summary>
    [Fact]
    public void Signature_IsNeverReportedAsVerified()
    {
        var verifier = new UnverifiedCustomsSignatureVerifier();

        Assert.Equal(CustomsSignatureStatuses.NotSigned, verifier.Verify(null).Status);
        Assert.Equal(CustomsSignatureStatuses.Unsupported, verifier.Verify(new byte[] { 1 }).Status);
    }

    /// <summary>The sandbox lists nothing; e-dec is not connected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SandboxSource_HasNoTransport()
    {
        var source = new SandboxCustomsAssessmentSource();
        var day = new DateOnly(2026, 3, 10);

        Assert.Empty(await source.ListAsync(CustomsChannels.Local, day, day, CancellationToken.None));
        await Assert.ThrowsAnyAsync<DomainException>(() => source.ListAsync(CustomsChannels.Edec, day, day, CancellationToken.None));
        await Assert.ThrowsAnyAsync<DomainException>(() => source.FetchAsync(CustomsChannels.Local, new CustomsAssessmentReference("26CH1", 1, CustomsAssessmentDocumentTypes.Vat), CancellationToken.None));
    }

    /// <summary>The validators of the decisions and of the portal refuse incomplete input.</summary>
    [Fact]
    public void Validators_RefuseIncompleteInput()
    {
        Assert.False(new UploadCustomsAssessmentCommandValidator().Validate(new UploadCustomsAssessmentCommand(ReadOnlyMemory<byte>.Empty, null)).IsValid);
        Assert.False(new UploadCustomsAssessmentCommandValidator().Validate(new UploadCustomsAssessmentCommand(new byte[] { 1 }, new byte[] { 1 })).IsValid);
        Assert.False(new ListCustomsAssessmentsQueryValidator().Validate(new ListCustomsAssessmentsQuery(null, null, "transit", null, null, new())).IsValid);
        Assert.False(new GetCustomsStatisticsQueryValidator().Validate(new GetCustomsStatisticsQuery(null, null)).IsValid);
        Assert.False(new GetCustomsReconciliationQueryValidator().Validate(new GetCustomsReconciliationQuery(new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1))).IsValid);
        Assert.False(new RetrieveCustomsAssessmentsCommandValidator().Validate(new RetrieveCustomsAssessmentsCommand(default, default)).IsValid);
        Assert.False(new CreateCustomsPortalShipmentRequestCommandValidator().Validate(new CreateCustomsPortalShipmentRequestCommand()).IsValid);
    }

    /// <summary>The document types know their direction, tax and sign.</summary>
    [Fact]
    public void DocumentTypes_AreClassified()
    {
        Assert.Equal(CustomsDeclarationTypes.Export, CustomsAssessmentDocumentTypes.DirectionOf(CustomsAssessmentDocumentTypes.Export));
        Assert.Equal(CustomsDeclarationTypes.Import, CustomsAssessmentDocumentTypes.DirectionOf(CustomsAssessmentDocumentTypes.Vat));
        Assert.True(CustomsAssessmentDocumentTypes.IsVat(CustomsAssessmentDocumentTypes.RefundVat));
        Assert.True(CustomsAssessmentDocumentTypes.IsRefund(CustomsAssessmentDocumentTypes.RefundCustomsDuties));
        Assert.False(CustomsAssessmentDocumentTypes.IsRefund(CustomsAssessmentDocumentTypes.CustomsDuties));
    }

    private static byte[] Decision(string content) => Encoding.UTF8.GetBytes(
        $"<receiptRequestResponse xmlns=\"{Namespace}\"><taxationDecisionVAT><documentInformation><documentNumber>26CH1</documentNumber><documentVersion>2</documentVersion><documentDate>2026-03-10</documentDate></documentInformation>{content}</taxationDecisionVAT></receiptRequestResponse>");
}
