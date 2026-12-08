// <copyright file="FatturaPaCongruityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Xml;

namespace FatturaFacile.UnitTests.Application.Sdi;

public sealed class FatturaPaCongruityTests
{
    [Fact]
    public void Validate_ReportsAFileThatIsNotXml() =>
        Assert.Equal("XML_NOT_WELL_FORMED", Assert.Single(FatturaPaCongruityValidator.Validate("<broken").Errors).Code);

    [Fact]
    public void Validate_AcceptsAConsistentFile()
    {
        var result = FatturaPaCongruityValidator.Validate(Document(
            Transmission("FPR12", "ABC1234"),
            Line("2.00", "50.00", "100.00", "22.00") + Summary("22.00", "100.00", "22.00"),
            "<ImportoTotaleDocumento>122.00</ImportoTotaleDocumento>"));

        Assert.Empty(result.Errors);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void Validate_ReportsTransmissionAndIdentityMistakes()
    {
        const string xml = "<F><FormatoTrasmissione>FPR12</FormatoTrasmissione><DatiTrasmissione><IdTrasmittente><IdPaese>IT</IdPaese><IdCodice>123</IdCodice></IdTrasmittente>"
            + "<CodiceDestinatario>ABC</CodiceDestinatario><PECDestinatario>a@pec.test</PECDestinatario></DatiTrasmissione>"
            + "<CedentePrestatore><DatiAnagrafici><IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>12345678901</IdCodice></IdFiscaleIVA><CodiceFiscale>BAD</CodiceFiscale></DatiAnagrafici></CedentePrestatore>"
            + "<CessionarioCommittente><DatiAnagrafici/></CessionarioCommittente></F>";

        var codes = FatturaPaCongruityValidator.Validate(xml).Errors.Select(e => e.Code).ToList();

        Assert.Equal(["00311", "00426", "00305", "00301", "00306", "00312"], codes);
    }

    [Fact]
    public void Validate_ReportsArithmeticAndNatureMistakes()
    {
        var goods = Line("2.00", "50.00", "90.00", "0.00")
            + "<DettaglioLinee><NumeroLinea>2</NumeroLinea><PrezzoUnitario>100.00</PrezzoUnitario><ScontoMaggiorazione><Tipo>SC</Tipo><Percentuale>10.00</Percentuale></ScontoMaggiorazione>"
            + "<ScontoMaggiorazione><Tipo>MG</Tipo><Importo>5.00</Importo></ScontoMaggiorazione><PrezzoTotale>95.00</PrezzoTotale><AliquotaIVA>22.00</AliquotaIVA><Natura>N4</Natura></DettaglioLinee>"
            + Summary("0.00", "80.00", "0.00")
            + Summary("22.00", "95.00", "1.00");

        var result = FatturaPaCongruityValidator.Validate(Document(Transmission("FPR12", "0000000"), goods, "<ImportoTotaleDocumento>999.00</ImportoTotaleDocumento>"));
        var errors = result.Errors.Select(e => e.Code).ToList();
        var warnings = result.Warnings.Select(e => e.Code).ToList();

        Assert.Contains("00423", errors);
        Assert.Contains("00400", errors);
        Assert.Contains("00401", errors);
        Assert.Contains("00422", errors);
        Assert.Contains("00424", errors);
        Assert.Contains("00427", warnings);
        Assert.Contains("00430", warnings);
        Assert.Contains("00419", warnings);
    }

    [Fact]
    public void Validate_AppliesThePublicAdministrationAndDocumentTypeRules()
    {
        var administration = FatturaPaCongruityValidator.Validate(Document(
            Transmission("FPA12", "ABCDEF"),
            Line("1.00", "100.00", "100.00", "22.00") + Summary("22.00", "100.00", "22.00"),
            string.Empty));
        var selfInvoice = FatturaPaCongruityValidator.Validate(
            "<F><TipoDocumento>TD17</TipoDocumento><CedentePrestatore><IdCodice>1</IdCodice></CedentePrestatore><CessionarioCommittente><IdCodice>1</IdCodice></CessionarioCommittente></F>");
        var deferred = FatturaPaCongruityValidator.Validate("<F><TipoDocumento>TD24</TipoDocumento></F>");

        Assert.Contains("PA_CIG_EXPECTED", administration.Warnings.Select(w => w.Code));
        Assert.Contains("SPLIT_PAYMENT_EXPECTED", administration.Warnings.Select(w => w.Code));
        Assert.Contains("SELF_INVOICE_ISSUER_REQUIRED", selfInvoice.Errors.Select(e => e.Code));
        Assert.Contains("SELF_INVOICE_PARTIES_IDENTICAL", selfInvoice.Errors.Select(e => e.Code));
        Assert.Contains("DEFERRED_INVOICE_DDT_REQUIRED", deferred.Errors.Select(e => e.Code));
    }

    private static string Transmission(string format, string code) =>
        $"<FormatoTrasmissione>{format}</FormatoTrasmissione><DatiTrasmissione><CodiceDestinatario>{code}</CodiceDestinatario></DatiTrasmissione>"
        + "<CessionarioCommittente><DatiAnagrafici><CodiceFiscale>RSSMRA80A01H501U</CodiceFiscale></DatiAnagrafici></CessionarioCommittente>";

    private static string Line(string quantity, string price, string total, string rate) =>
        $"<DettaglioLinee><NumeroLinea>1</NumeroLinea><Quantita>{quantity}</Quantita><PrezzoUnitario>{price}</PrezzoUnitario><PrezzoTotale>{total}</PrezzoTotale><AliquotaIVA>{rate}</AliquotaIVA></DettaglioLinee>";

    private static string Summary(string rate, string taxable, string tax) =>
        $"<DatiRiepilogo><AliquotaIVA>{rate}</AliquotaIVA><ImponibileImporto>{taxable}</ImponibileImporto><Imposta>{tax}</Imposta></DatiRiepilogo>";

    private static string Document(string header, string goods, string general) =>
        $"<F>{header}<DatiGeneraliDocumento>{general}</DatiGeneraliDocumento><DatiBeniServizi>{goods}</DatiBeniServizi></F>";
}
