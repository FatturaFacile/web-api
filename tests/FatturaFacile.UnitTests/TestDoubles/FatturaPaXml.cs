// <copyright file="FatturaPaXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds FatturaPA documents for the received document tests.
/// </summary>
public static class FatturaPaXml
{
    public const string SupplierVat = "12345678901";

#pragma warning disable S107
    public static string Document(
        string number = "F-1",
        string date = "2026-06-10",
        string type = "TD01",
        decimal net = 100m,
        decimal tax = 22m,
        decimal? total = 122m,
        string? dueDate = null,
        string extraGeneral = "",
        string lines = "",
        string summaries = "",
        string currency = "EUR")
    {
        var totalNode = total is null ? string.Empty : $"<ImportoTotaleDocumento>{Number(total.Value)}</ImportoTotaleDocumento>";
        var currencyNode = $"<Divisa>{currency}</Divisa>";
        var payment = dueDate is null ? string.Empty : $"<DatiPagamento><DettaglioPagamento><DataScadenzaPagamento>{dueDate}</DataScadenzaPagamento></DettaglioPagamento></DatiPagamento>";
        var defaultLines = lines.Length > 0 ? lines : Line(1, "Consulting", 1m, net, net, 22m);
        var defaultSummaries = summaries.Length > 0 ? summaries : $"<DatiRiepilogo><AliquotaIVA>22.00</AliquotaIVA><ImponibileImporto>{Number(net)}</ImponibileImporto><Imposta>{Number(tax)}</Imposta></DatiRiepilogo>";
        return "<FatturaElettronicaBody><DatiGenerali><DatiGeneraliDocumento>"
            + $"<TipoDocumento>{type}</TipoDocumento>{currencyNode}<Data>{date}</Data><Numero>{number}</Numero>{totalNode}{extraGeneral}"
            + "</DatiGeneraliDocumento></DatiGenerali>"
            + $"<DatiBeniServizi>{defaultLines}{defaultSummaries}</DatiBeniServizi>{payment}</FatturaElettronicaBody>";
    }

#pragma warning restore S107

    public static string Line(int number, string description, decimal quantity, decimal unitPrice, decimal total, decimal rate, string extra = "") =>
        $"<DettaglioLinee><NumeroLinea>{number.ToString(CultureInfo.InvariantCulture)}</NumeroLinea><Descrizione>{description}</Descrizione>"
        + $"<Quantita>{Number(quantity)}</Quantita><UnitaMisura>pz</UnitaMisura><PrezzoUnitario>{Number(unitPrice)}</PrezzoUnitario>"
        + $"<PrezzoTotale>{Number(total)}</PrezzoTotale><AliquotaIVA>{Number(rate)}</AliquotaIVA>{extra}</DettaglioLinee>";

#pragma warning disable S107
    public static string File(
        string bodies,
        string? supplierVat = SupplierVat,
        string supplierCountry = "IT",
        string? supplierFiscalCode = null,
        string supplierName = "<Denominazione>Fornitore SRL</Denominazione>",
        string? recipientVat = PassiveInvoicesHarness.TenantVat,
        string? recipientFiscalCode = null,
        string rootOpen = "<p:FatturaElettronica xmlns:p=\"http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2\" versione=\"FPR12\">",
        string rootClose = "</p:FatturaElettronica>")
    {
        var vatNode = supplierVat is null ? string.Empty : $"<IdFiscaleIVA><IdPaese>{supplierCountry}</IdPaese><IdCodice>{supplierVat}</IdCodice></IdFiscaleIVA>";
        var fiscalNode = supplierFiscalCode is null ? string.Empty : $"<CodiceFiscale>{supplierFiscalCode}</CodiceFiscale>";
        var recipientVatNode = recipientVat is null ? string.Empty : $"<IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>{recipientVat}</IdCodice></IdFiscaleIVA>";
        var recipientFiscalNode = recipientFiscalCode is null ? string.Empty : $"<CodiceFiscale>{recipientFiscalCode}</CodiceFiscale>";
        return rootOpen
            + "<FatturaElettronicaHeader><CedentePrestatore><DatiAnagrafici>"
            + $"{vatNode}{fiscalNode}<Anagrafica>{supplierName}</Anagrafica>"
            + "</DatiAnagrafici></CedentePrestatore><CessionarioCommittente><DatiAnagrafici>"
            + $"{recipientVatNode}{recipientFiscalNode}<Anagrafica><Denominazione>Acme SA</Denominazione></Anagrafica>"
            + "</DatiAnagrafici></CessionarioCommittente></FatturaElettronicaHeader>"
            + bodies
            + rootClose;
    }

#pragma warning restore S107

    public static string Withholding(string type = "RT01", string amount = "20.00", string rate = "20.00", string reason = "A") =>
        $"<DatiRitenuta><TipoRitenuta>{type}</TipoRitenuta><ImportoRitenuta>{amount}</ImportoRitenuta><AliquotaRitenuta>{rate}</AliquotaRitenuta><CausalePagamento>{reason}</CausalePagamento></DatiRitenuta>";

    private static string Number(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);
}
