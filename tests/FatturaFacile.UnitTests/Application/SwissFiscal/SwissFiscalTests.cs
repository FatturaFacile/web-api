// <copyright file="SwissFiscalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.SwissFiscal;

public sealed class SwissFiscalTests
{
    private const string Iban = "CH9300762011623852957";
    private const string QrIban = "CH4431999123000889012";
    private const string QrReference = "210000000003139471430009017";
    private const string CreditorReference = "RF18539007547034";

    private static readonly QrBillParty Party = new("Muster AG", "Bahnhofstrasse", "1", "8000", "Zürich", "ch");

    [Fact]
    public async Task VatRates_AreTheOnesInForce()
    {
        var rates = await new ListSwissVatRatesQueryHandler().Handle(new ListSwissVatRatesQuery(), CancellationToken.None);

        Assert.Equal([new("standard", "8.1"), new("reduced", "2.6"), new("accommodation", "3.8"), new SwissVatRateDto("exempt", "0")], rates);
    }

    [Fact]
    public async Task QrBill_BuildsThePayloadOneFieldPerLine()
    {
        var document = await GenerateAsync(Command() with { Amount = "1949.7", Message = "Invoice 1", BillInformation = "//S1/10/1", Format = "json" });

        Assert.Equal(
            "SPC\n0200\n1\n" + Iban + "\nS\nMuster AG\nBahnhofstrasse\n1\n8000\nZürich\nCH\n\n\n\n\n\n\n\n1949.70\nCHF\n\n\n\n\n\n\n\nNON\n\nInvoice 1\nEPD\n//S1/10/1",
            document.Payload);
        Assert.Equal("NON", document.ReferenceType);
        Assert.StartsWith("<svg", document.QrSvg, StringComparison.Ordinal);
        Assert.True(document.Pdf.IsEmpty);
        Assert.Equal("qr-bill-open.pdf", document.FileName);
    }

    [Theory]
    [InlineData(QrIban, "QRR", "21 00000 00003 13947 14300 09017", QrReference)]
    [InlineData(Iban, "SCOR", "rf18 5390 0754 7034", CreditorReference)]
    public async Task QrBill_AcceptsAReferenceMatchingTheAccount(string iban, string type, string reference, string expected)
    {
        var document = await GenerateAsync(Command() with { Iban = iban, ReferenceType = type, Reference = reference, Debtor = Party, Language = "fr" });

        Assert.Contains($"\n{type}\n{expected}\n", document.Payload, StringComparison.Ordinal);
        Assert.Equal($"qr-bill-{expected}.pdf", document.FileName);
        var pdf = Encoding.Latin1.GetString(document.Pdf.Span);
        Assert.StartsWith("%PDF-1.4", pdf, StringComparison.Ordinal);
        Assert.Contains("(Section paiement)", pdf, StringComparison.Ordinal);
        Assert.Contains("(Payable par)", pdf, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, "(Payment part)")]
    [InlineData("it", "(Sezione pagamento)")]
    [InlineData("de", "(Zahlteil)")]
    [InlineData("en", "(Payment part)")]
    public async Task QrBill_PrintsTheSlipInTheRequestedLanguage_WithWrappedAndEscapedText(string? language, string title)
    {
        var long_ = new QrBillParty("Company (Test) \\ Ω " + new string('x', 45), null, null, "8000", "Zürich", "CH");

        var document = await GenerateAsync(Command() with { Creditor = long_, Language = language, Amount = "10" });

        var pdf = Encoding.Latin1.GetString(document.Pdf.Span);
        Assert.Contains(title, pdf, StringComparison.Ordinal);
        Assert.Contains("Company \\(Test\\) \\\\ ?", pdf, StringComparison.Ordinal);
        Assert.Contains("(10.00)", pdf, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", pdf, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("CH0000000000000000000", "NON", null, null, "valid CH or LI IBAN")]
    [InlineData(Iban, "NON", null, "0.00", "between 0.01")]
    [InlineData(Iban, "QRR", QrReference, null, "requires a QR-IBAN")]
    [InlineData(QrIban, "QRR", "123", null, "27 digits")]
    [InlineData(QrIban, "SCOR", CreditorReference, null, "requires a regular IBAN")]
    [InlineData(Iban, "SCOR", "RF00123", null, "ISO 11649")]
    [InlineData(QrIban, "NON", null, null, "requires a QR reference")]
    [InlineData(Iban, "NON", "123", null, "must not carry a reference")]
    public async Task QrBill_RefusesWhatABankWouldReject(string iban, string type, string? reference, string? amount, string expected)
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => GenerateAsync(Command() with { Iban = iban, ReferenceType = type, Reference = reference, Amount = amount }));

        Assert.Equal(SwissFiscalErrors.Code, exception.Code);
        Assert.Contains(expected, exception.Message, StringComparison.Ordinal);
        Assert.Equal(exception.Message, exception.Parameters["reason"]);
    }

    [Fact]
    public async Task QrBill_RefusesTooMuchInformationAndAnInvalidCountry()
    {
        var information = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => GenerateAsync(Command() with { Message = new string('m', 100), BillInformation = new string('b', 41) }));
        var country = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => GenerateAsync(Command() with { Creditor = Party with { Country = "C1" } }));

        Assert.Contains("140 characters", information.Message, StringComparison.Ordinal);
        Assert.Contains("two-letter", country.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void QrBillValidator_ReportsMissingAndInvalidFields()
    {
        var validator = new GenerateQrBillCommandValidator();

        var missing = validator.Validate(new GenerateQrBillCommand());
        var invalid = validator.Validate(new GenerateQrBillCommand
        {
            Iban = new string('1', 35),
            Currency = "USD",
            Amount = "1.234",
            ReferenceType = "X",
            Reference = new string('r', 41),
            Message = new string('m', 141),
            BillInformation = new string('b', 141),
            Language = "es",
            Format = "png",
            Creditor = new QrBillParty(null, new string('s', 71), new string('n', 17), null, null, "CHE"),
            Debtor = new QrBillParty(new string('n', 71), null, null, new string('p', 17), new string('t', 36), null),
        });

        Assert.True(validator.Validate(Command()).IsValid);
        Assert.Equal(["iban", "currency", "reference_type", "creditor"], missing.Errors.Select(e => e.PropertyName).Distinct());
        Assert.Equal(
            [
                "amount", "bill_information", "creditor.building_number", "creditor.country", "creditor.name", "creditor.postal_code", "creditor.street", "creditor.town",
                "currency", "debtor.country", "debtor.name", "debtor.postal_code", "debtor.town", "format", "iban", "language", "message", "reference", "reference_type",
            ],
            invalid.Errors.Select(e => e.PropertyName).Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Camt054_ReadsTheEntriesThatCarryAnAmount()
    {
        const string xml =
            """<Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.054.001.08"><BkToCstmrDbtCdtNtfctn><Ntfctn>""" +
            """<Ntry><Amt Ccy="CHF"> 10.00 </Amt><CdtDbtInd>CRDT</CdtDbtInd><BookgDt><Dt>2026-03-01</Dt></BookgDt><ValDt><Dt>2026-03-02</Dt></ValDt>""" +
            "<NtryDtls><TxDtls><RltdPties><Dbtr><Pty><Nm>Payer</Nm></Pty></Dbtr></RltdPties><RmtInf><Strd><CdtrRefInf><Ref>RF18539007547034</Ref></CdtrRefInf></Strd></RmtInf></TxDtls></NtryDtls></Ntry>" +
            "<Ntry><Amt>5</Amt><CdtDbtInd>DBIT</CdtDbtInd><NtryDtls><TxDtls><RmtInf><Strd><CdtrRefInf><Ref>nonsense</Ref></CdtrRefInf></Strd></RmtInf></TxDtls></NtryDtls></Ntry>" +
            "<Ntry><CdtDbtInd>CRDT</CdtDbtInd></Ntry>" +
            "</Ntfctn></BkToCstmrDbtCdtNtfctn></Document>";

        var entries = await new ParseCamt054CommandHandler().Handle(new ParseCamt054Command(xml), CancellationToken.None);

        Assert.Equal(
            [
                new Camt054EntryDto(CreditorReference, true, "10.00", "CHF", true, "2026-03-01", "2026-03-02", "Payer"),
                new Camt054EntryDto("nonsense", false, "5", string.Empty, false, null, null, null),
            ],
            entries);
    }

    [Theory]
    [InlineData("not xml")]
    [InlineData("<Other/>")]
    [InlineData("<!DOCTYPE Document [<!ENTITY e 'v'>]><Document/>")]
    [InlineData(null)]
    public async Task Camt054_RefusesWhatIsNotACamtDocument(string? xml)
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => new ParseCamt054CommandHandler().Handle(new ParseCamt054Command(xml), CancellationToken.None));

        Assert.Equal(ParseCamt054CommandHandler.NotCamtMessage, exception.Message);
    }

    [Fact]
    public void Validators_OfTheNotificationAndOfTheFiscalDocument()
    {
        var camt = new ParseCamt054CommandValidator();
        var fiscal = new GenerateFiscalDocumentCommandValidator();

        Assert.False(camt.Validate(new ParseCamt054Command(null)).IsValid);
        Assert.False(camt.Validate(new ParseCamt054Command(new string('a', ParseCamt054CommandValidator.MaxLength + 1))).IsValid);
        Assert.True(camt.Validate(new ParseCamt054Command("<Document/>")).IsValid);
        Assert.Equal(["country", "invoice_id"], fiscal.Validate(new GenerateFiscalDocumentCommand(null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["country"], fiscal.Validate(new GenerateFiscalDocumentCommand("CH", Guid.CreateVersion7())).Errors.Select(e => e.PropertyName));
        Assert.True(fiscal.Validate(new GenerateFiscalDocumentCommand("IT", Guid.CreateVersion7())).IsValid);
    }

    [Fact]
    public void QrSvg_DrawsTheDarkModulesAndTheSwissCross()
    {
        var modules = new QrCodeMatrix(2);
        modules.Set(1, 1, dark: true);

        var svg = QrBillSvg.Render(modules);

        Assert.Contains("d=\"M230 230h230v230h-230z\"", svg, StringComparison.Ordinal);
        Assert.Contains("<rect x=\"195\" y=\"195\" width=\"70\" height=\"70\" fill=\"#000\"/>", svg, StringComparison.Ordinal);
        Assert.Contains("d=\"\"", QrBillSvg.Render(new QrCodeMatrix(0)), StringComparison.Ordinal);
    }

    private static GenerateQrBillCommand Command() =>
        new() { Iban = "CH93 0076 2011 6238 5295 7", Currency = "CHF", ReferenceType = "NON", Creditor = Party };

    private static Task<QrBillDocument> GenerateAsync(GenerateQrBillCommand command)
    {
        var modules = new QrCodeMatrix(21);
        modules.Set(0, 0, dark: true);
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(modules);
        return new GenerateQrBillCommandHandler(encoder.Object).Handle(command, CancellationToken.None);
    }
}
