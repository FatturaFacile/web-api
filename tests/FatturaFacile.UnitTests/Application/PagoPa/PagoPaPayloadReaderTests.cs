// <copyright file="PagoPaPayloadReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.PagoPa;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>Reading the receipts and the flows of the settlement of PagoPA, sent as XML or as JSON.</summary>
public sealed class PagoPaPayloadReaderTests
{
    private const string ReceiptXml =
        "<paaSILInviaRT><identificativoUnivocoVersamento>000000000000141</identificativoUnivocoVersamento><codiceContestoPagamento>CCP-1</codiceContestoPagamento>"
        + "<numeroAvviso>301000000000000141</numeroAvviso><identificativoPSP>PSP1</identificativoPSP><denominazioneAttestante>Bank</denominazioneAttestante>"
        + "<canalePagamento>APP</canalePagamento><importoTotalePagato>122,00</importoTotalePagato><commissioniApplicatePSP>1.50</commissioniApplicatePSP>"
        + "<dataOraMessaggioRicevuta>2026-05-04T10:00:00Z</dataOraMessaggioRicevuta></paaSILInviaRT>";

    private const string FlowXml =
        "<FlussoRiversamento><identificativoFlusso>2026-05-04PSP1-0001</identificativoFlusso><identificativoUnivocoRegolamento>IUR-1</identificativoUnivocoRegolamento>"
        + "<dataOraFlusso>2026-05-04T08:00:00</dataOraFlusso><codiceIdentificativoUnivoco>PSP1</codiceIdentificativoUnivoco><denominazioneMittente>Bank</denominazioneMittente>"
        + "<dataRegolamento>2026-05-05</dataRegolamento><numeroTotalePagamenti>2</numeroTotalePagamenti><importoTotalePagamenti>150.00</importoTotalePagamenti>"
        + "<datiSingoliPagamenti><identificativoUnivocoVersamento>000000000000141</identificativoUnivocoVersamento><identificativoUnivocoRiscossione>IUR-A</identificativoUnivocoRiscossione>"
        + "<singoloImportoPagato>122.00</singoloImportoPagato><codiceEsitoSingoloPagamento>0</codiceEsitoSingoloPagamento><dataEsitoSingoloPagamento>2026-05-04</dataEsitoSingoloPagamento></datiSingoliPagamenti>"
        + "<datiSingoliPagamenti><identificativoUnivocoVersamento>000000000000242</identificativoUnivocoVersamento><singoloImportoPagato>28.00</singoloImportoPagato></datiSingoliPagamenti>"
        + "</FlussoRiversamento>";

    /// <summary>A receipt in the format of the nodes is read: the amounts in euro become cents and the time is read as UTC.</summary>
    [Fact]
    public void Receipt_ReadsXml()
    {
        var data = PagoPaPayloadReader.Receipt(ReceiptXml, format: null);

        Assert.Equal("000000000000141", data.Iuv);
        Assert.Equal("CCP-1", data.Ccp);
        Assert.Equal("301000000000000141", data.NoticeNumber);
        Assert.Equal("PSP1", data.PspId);
        Assert.Equal("Bank", data.PspName);
        Assert.Equal("APP", data.PaymentChannel);
        Assert.Equal(12200, data.PaidAmountCents);
        Assert.Equal(150, data.FeeCents);
        Assert.Equal(new DateTime(2026, 5, 4, 10, 0, 0, DateTimeKind.Utc), data.PaymentTimestamp);
    }

    /// <summary>A receipt in JSON is read through the same names, with the amounts in cents, and the optional parts may be missing.</summary>
    [Fact]
    public void Receipt_ReadsJson()
    {
        var full = PagoPaPayloadReader.Receipt(/*lang=json,strict*/ """{"iuv":"000000000000141","ccp":"CCP-1","notice_number":"301000000000000141","paid_amount_cents":12200,"fee_cents":50,"payment_timestamp":"2026-05-04 10:00:00","psp":null}""", "json");
        var bare = PagoPaPayloadReader.Receipt(/*lang=json,strict*/ """{"iuv":"I1","ccp":"C1","paid_amount":"10"}""", format: null);

        Assert.Equal(12200, full.PaidAmountCents);
        Assert.Equal(50, full.FeeCents);
        Assert.Equal(new DateTime(2026, 5, 4, 10, 0, 0, DateTimeKind.Utc), full.PaymentTimestamp);
        Assert.Equal(1000, bare.PaidAmountCents);
        Assert.Equal(0, bare.FeeCents);
        Assert.Null(bare.NoticeNumber);
        Assert.Null(bare.PaymentTimestamp);
    }

    /// <summary>A receipt without what the profile requires, in any format, is refused with the reasons under "payload".</summary>
    [Fact]
    public void Receipt_RefusesWhatIsNotAReceipt()
    {
        var missing = Assert.Throws<RequestValidationException>(() => PagoPaPayloadReader.Receipt(/*lang=json,strict*/ """{"iuv":"I1"}""", format: null));
        var broken = Assert.Throws<RequestValidationException>(() => PagoPaPayloadReader.Receipt("{not json", "json"));
        var array = Assert.Throws<RequestValidationException>(() => PagoPaPayloadReader.Receipt("[1]", "json"));
        var malformed = Assert.Throws<RequestValidationException>(() => PagoPaPayloadReader.Receipt("<RT>", "xml"));
        var empty = Assert.Throws<RequestValidationException>(() => PagoPaPayloadReader.Receipt("<RT/>", format: null));

        Assert.NotEmpty(missing.Errors["payload"]);
        Assert.Equal(["The document is not valid JSON."], broken.Errors["payload"]);
        Assert.Equal(["The document is not a JSON object."], array.Errors["payload"]);
        Assert.NotEmpty(malformed.Errors["payload"]);
        Assert.NotEmpty(empty.Errors["payload"]);
        Assert.Throws<ArgumentNullException>(() => PagoPaPayloadReader.Receipt(null!, format: null));
    }

    /// <summary>A flow in the format of the nodes is read with its payment lines.</summary>
    [Fact]
    public void Flow_ReadsXml()
    {
        var data = PagoPaPayloadReader.Flow(FlowXml, "xml");

        Assert.Equal("2026-05-04PSP1-0001", data.FlowId);
        Assert.Equal("IUR-1", data.Iur);
        Assert.Equal(new DateOnly(2026, 5, 4), data.FlowDate);
        Assert.Equal("PSP1", data.PspId);
        Assert.Equal("Bank", data.PspName);
        Assert.Equal(new DateOnly(2026, 5, 5), data.RegulationDate);
        Assert.Equal(2, data.TotalPaymentsCount);
        Assert.Equal(15000, data.TotalAmountCents);
        Assert.Equal(2, data.Lines.Count);
        Assert.Equal(new PagoPaFlowLine("000000000000141", "IUR-A", 12200, "0", new DateOnly(2026, 5, 4)), data.Lines[0]);
        Assert.Equal(new PagoPaFlowLine("000000000000242", "IUR-1", 2800, "0", null), data.Lines[1]);
    }

    /// <summary>A flow in JSON carries its lines in "payments" or in "items", and the totals are optional.</summary>
    [Fact]
    public void Flow_ReadsJson()
    {
        var payments = PagoPaPayloadReader.Flow(/*lang=json,strict*/ """{"flow_id":"F1","iur":"IUR-1","total_amount_cents":300,"payments":[{"iuv":"I1","paid_amount_cents":100,"outcome_code":"0"},{"iuv":"I2","paid_amount_cents":200,"outcome_code":"9","settlement_date":"2026-05-06"}]}""", format: null);
        var items = PagoPaPayloadReader.Flow(/*lang=json,strict*/ """{"flow_id":"F2","iur":"IUR-2","items":[{"iuv":"I3","paid_amount":"1,50"}]}""", "json");
        var empty = PagoPaPayloadReader.Flow(/*lang=json,strict*/ """{"flow_id":"F3","iur":"IUR-3"}""", "json");

        Assert.Equal(300, payments.TotalAmountCents);
        Assert.Null(payments.TotalPaymentsCount);
        Assert.Null(payments.FlowDate);
        Assert.Equal("9", payments.Lines[1].OutcomeCode);
        Assert.Equal(new DateOnly(2026, 5, 6), payments.Lines[1].SettlementDate);
        Assert.Equal(150, Assert.Single(items.Lines).AmountCents);
        Assert.Empty(empty.Lines);
        Assert.Null(empty.TotalAmountCents);
    }

    /// <summary>A flow with an outcome code the profile does not know, or without an identifier, is refused.</summary>
    [Fact]
    public void Flow_RefusesWhatIsNotAFlow()
    {
        var code = Assert.Throws<RequestValidationException>(() => PagoPaPayloadReader.Flow(/*lang=json,strict*/ """{"flow_id":"F1","iur":"IUR-1","payments":[{"iuv":"I1","paid_amount_cents":100,"outcome_code":"5"}]}""", "json"));
        var noId = Assert.Throws<RequestValidationException>(() => PagoPaPayloadReader.Flow(/*lang=json,strict*/ """{"iur":"IUR-1"}""", "json"));

        Assert.NotEmpty(code.Errors["payload"]);
        Assert.NotEmpty(noId.Errors["payload"]);
        Assert.Throws<ArgumentNullException>(() => PagoPaPayloadReader.Flow(null!, format: null));
    }

    /// <summary>The format of a payload that does not state it is guessed from its first character.</summary>
    [Fact]
    public void Guess_TellsXmlFromJson()
    {
        Assert.Equal("xml", PagoPaPayloadReader.Guess("  <a/>"));
        Assert.Equal("json", PagoPaPayloadReader.Guess("{}"));
        Assert.Equal("json", PagoPaPayloadReader.Guess(string.Empty));
        Assert.Throws<ArgumentNullException>(() => PagoPaPayloadReader.Guess(null!));
    }

    /// <summary>What was found wrong with a flow is kept as a JSON array of texts.</summary>
    [Fact]
    public void FlowNotes_RoundTrip()
    {
        Assert.Null(PagoPaFlowNotes.Write([]));
        Assert.Equal(["a", "b"], PagoPaFlowNotes.Read(PagoPaFlowNotes.Write(["a", "b"])));
        Assert.Empty(PagoPaFlowNotes.Read(null));
        Assert.Empty(PagoPaFlowNotes.Read(" "));
        Assert.Empty(PagoPaFlowNotes.Read("not json"));
        Assert.Empty(PagoPaFlowNotes.Read("null"));
        Assert.Throws<ArgumentNullException>(() => PagoPaFlowNotes.Write(null!));
    }
}
