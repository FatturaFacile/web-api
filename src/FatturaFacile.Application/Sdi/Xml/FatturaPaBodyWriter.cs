// <copyright file="FatturaPaBodyWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Writes DatiGenerali, DatiBeniServizi and DatiPagamento.
/// </summary>
public static class FatturaPaBodyWriter
{
    private const string AgentWithholdingType = "RT04";
    private const string AgentWithholdingReason = "R";
    private const string SingleMandateReason = "Q";
    private const string SingleMandate = "single_mandate";
    private const string DeclarationNature = "N3.5";
    private const string DeclarationDataType = "INTENTO";
    private const string BankTransfer = "MP05";
    private const int CausaleLength = 200;
    private const int DescriptionLength = 1000;

    private static readonly Dictionary<string, string> LegalReferences = new(StringComparer.Ordinal)
    {
        ["N2.2"] = "Art. 1, commi 54-89, L. 190/2014",
        ["N3.5"] = "Art. 8, c. 1, lett. c), D.P.R. 633/1972",
    };

    /// <summary>
    /// Writes FatturaElettronicaBody.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>The element.</returns>
    public static XElement Body(FatturaPaSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new XElement(
            "FatturaElettronicaBody",
            new XElement("DatiGenerali", GeneralDocument(source), FatturaPaReferenceWriter.Blocks(source)),
            GoodsAndServices(source),
            source.IsSelfInvoice ? null : Payment(source));
    }

    private static bool HasWithholding(FatturaPaSource source) => source.Invoice.EnasarcoEnabled && source.Invoice.EnasarcoAmount > 0m;

    private static XElement GeneralDocument(FatturaPaSource source)
    {
        var invoice = source.Invoice;
        var stamp = invoice.StampDutyApplied
            ? new XElement("DatiBollo", new XElement("BolloVirtuale", "SI"), new XElement("ImportoBollo", FatturaPaText.Money(invoice.StampDutyAmount ?? 0m)))
            : null;
        return new XElement(
            "DatiGeneraliDocumento",
            new XElement("TipoDocumento", source.DocumentType),
            new XElement("Divisa", invoice.Currency),
            new XElement("Data", FatturaPaText.Date(invoice.Date)),
            new XElement("Numero", invoice.InvoiceNumber),
            HasWithholding(source) ? Withholding(source) : null,
            stamp,
            new XElement("ImportoTotaleDocumento", FatturaPaText.Money(invoice.TotalGross)),
            Wordings(source).SelectMany(Chunks).Select(chunk => new XElement("Causale", chunk)));
    }

    private static XElement Withholding(FatturaPaSource source)
    {
        var invoice = source.Invoice;
        // The stored share; documents written without it fall back to amount over base.
        var derived = invoice.EnasarcoBase is > 0m ? invoice.EnasarcoAmount * 100m / invoice.EnasarcoBase.Value : 0m;
        var rate = invoice.EnasarcoPercent ?? derived;
        return new XElement(
            "DatiRitenuta",
            new XElement("TipoRitenuta", AgentWithholdingType),
            new XElement("ImportoRitenuta", FatturaPaText.Money(invoice.EnasarcoAmount)),
            new XElement("AliquotaRitenuta", FatturaPaText.Money(rate)),
            new XElement("CausalePagamento", string.Equals(invoice.EnasarcoAgentType, SingleMandate, StringComparison.Ordinal) ? SingleMandateReason : AgentWithholdingReason));
    }

    /// <summary>
    /// The legal wording stays in Italian whatever the language of the customer: the file goes to the tax authority.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>The texts.</returns>
    private static IEnumerable<string> Wordings(FatturaPaSource source)
    {
        if (source.Profile.IsFlatRate)
        {
            yield return "Operazione effettuata ai sensi dell'articolo 1, commi da 54 a 89, della Legge n. 190/2014.";
        }

        if (source.Declaration is { } declaration)
        {
            yield return string.Create(
                CultureInfo.InvariantCulture,
                $"Operazione non imponibile ai sensi dell'art. 8, c. 1, lett. c), D.P.R. 633/72. Vostra dichiarazione d'intento n. {declaration.ProtocolNumber} del {declaration.ReceiptDate:dd'/'MM'/'yyyy}.");
        }
    }

    private static IEnumerable<string> Chunks(string text) => text.Chunk(CausaleLength).Select(chunk => new string(chunk));

    private static XElement GoodsAndServices(FatturaPaSource source)
    {
        var invoice = source.Invoice;
        var goods = new XElement("DatiBeniServizi");
        var summaries = new List<(decimal Rate, string? Nature, decimal Taxable)>();
        var number = 0;

        foreach (var item in source.Items)
        {
            var rate = invoice.ReverseCharge ? 0m : item.TaxRate;
            var nature = source.NatureOf(rate);
            number++;
            var discount = item.DiscountPercentage > 0m
                ? new XElement("ScontoMaggiorazione", new XElement("Tipo", "SC"), new XElement("Percentuale", FatturaPaText.Money(item.DiscountPercentage)))
                : null;
            var intent = source.Declaration is { } declaration && string.Equals(nature, DeclarationNature, StringComparison.Ordinal)
                ? new XElement(
                    "AltriDatiGestionali",
                    new XElement("TipoDato", DeclarationDataType),
                    new XElement("RiferimentoTesto", declaration.ProtocolNumber),
                    new XElement("RiferimentoData", FatturaPaText.Date(declaration.ReceiptDate)))
                : null;
            goods.Add(new XElement(
                "DettaglioLinee",
                new XElement("NumeroLinea", number.ToString(CultureInfo.InvariantCulture)),
                new XElement("Descrizione", FatturaPaText.Cut(item.Description, DescriptionLength)),
                new XElement("Quantita", item.Quantity.ToString("0.00######", CultureInfo.InvariantCulture)),
                new XElement("PrezzoUnitario", item.UnitPrice.ToString("0.0000####", CultureInfo.InvariantCulture)),
                discount,
                new XElement("PrezzoTotale", FatturaPaText.Money(item.LineTotal)),
                new XElement("AliquotaIVA", FatturaPaText.Money(rate)),
                HasWithholding(source) ? new XElement("Ritenuta", "SI") : null,
                FatturaPaText.Optional("Natura", nature),
                intent));

            var index = summaries.FindIndex(s => s.Rate == rate && string.Equals(s.Nature, nature, StringComparison.Ordinal));
            if (index < 0)
            {
                summaries.Add((rate, nature, item.LineTotal));
            }
            else
            {
                summaries[index] = (rate, nature, summaries[index].Taxable + item.LineTotal);
            }
        }

        goods.Add(summaries.Select(s => Summary(source, s.Rate, s.Nature, s.Taxable)));
        return goods;
    }

    private static XElement Summary(FatturaPaSource source, decimal rate, string? nature, decimal taxable)
    {
        var exigibility = nature is null ? "I" : null;
        if (source.Invoice.SplitPayment)
        {
            exigibility = "S";
        }

        return new XElement(
            "DatiRiepilogo",
            new XElement("AliquotaIVA", FatturaPaText.Money(rate)),
            FatturaPaText.Optional("Natura", nature),
            new XElement("ImponibileImporto", FatturaPaText.Money(taxable)),
            new XElement("Imposta", FatturaPaText.Money(taxable * rate / 100m)),
            FatturaPaText.Optional("EsigibilitaIVA", exigibility),
            nature is not null && LegalReferences.TryGetValue(nature, out var reference) ? new XElement("RiferimentoNormativo", reference) : null);
    }

    /// <summary>
    /// Several installments are a payment in instalments (TP01); otherwise it is paid in full (TP02) on the due date.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>The element.</returns>
    private static XElement Payment(FatturaPaSource source)
    {
        var invoice = source.Invoice;
        List<(DateOnly? Due, decimal Amount)> rows = source.Installments.Count > 1
            ? [.. source.Installments.Select(i => ((DateOnly?)i.DueDate, i.Amount))]
            : [(invoice.DueDate, invoice.AmountDue)];
        var method = invoice.PaymentMethod is { Length: 4 } code && code.StartsWith("MP", StringComparison.Ordinal) && code[2..].All(char.IsAsciiDigit)
            ? code
            : BankTransfer;
        var iban = string.Concat((source.Tenant.Iban ?? string.Empty).Where(c => !char.IsWhiteSpace(c)));

        return new XElement(
            "DatiPagamento",
            new XElement("CondizioniPagamento", rows.Count > 1 ? "TP01" : "TP02"),
            rows.Select(row => new XElement(
                "DettaglioPagamento",
                new XElement("ModalitaPagamento", method),
                row.Due is { } due ? new XElement("DataScadenzaPagamento", FatturaPaText.Date(due)) : null,
                new XElement("ImportoPagamento", FatturaPaText.Money(row.Amount)),
                FatturaPaText.Optional("IBAN", iban))));
    }
}
