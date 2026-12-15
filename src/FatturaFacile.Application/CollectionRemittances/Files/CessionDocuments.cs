// <copyright file="CessionDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The documents of an assignment of claims: the Assifact flow, the FatturaPA cession notice and the Swiss schedule.</summary>
public static class CessionDocuments
{
    /// <summary>Writes the Assifact flow sent to the factor.</summary>
    /// <param name="context">The creditor side.</param>
    /// <param name="lines">The receivables.</param>
    /// <returns>The XML.</returns>
    public static string Assifact(RemittanceContext context, IReadOnlyList<RemittanceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(lines);
        var operation = context.AccountingMode.IsAnyOf(AccountingModes.ProSoluto, AccountingModes.ProSolvendo) ? context.AccountingMode : "ANTICIPO_FATTURE";
        var header = new XElement(
            "Testata",
            new XElement("NumeroDistinta", context.BatchNumber),
            new XElement("DataDistinta", Day(context.RemittanceDate)),
            new XElement("TipoOperazione", operation),
            new XElement("Valuta", context.Currency),
            new XElement("NumeroCrediti", lines.Count),
            new XElement("ImportoTotaleCrediti", Amount(lines.Sum(l => l.Amount))),
            new XElement("PercentualeAnticipo", Amount(context.AdvancePercentage)),
            new XElement("ImportoAnticipo", Amount(context.AdvanceAmount)));
        var assignor = new XElement(
            "Cedente",
            new XElement("Denominazione", context.CreditorName),
            new XElement("PartitaIvaCodiceFiscale", context.CreditorFiscalId.ToUpperInvariant()),
            new XElement("IBAN", context.CreditorIban));
        var assignee = new XElement(
            "Cessionario",
            new XElement("Denominazione", context.Assignee),
            new XElement("IBAN", string.IsNullOrEmpty(context.FactorIban) ? context.CreditorIban : context.FactorIban));
        var credits = new XElement("Crediti", lines.Select(line => new XElement(
            "Credito",
            new XElement("Identificativo", line.EndToEndId),
            new XElement(
                "Debitore",
                new XElement("Denominazione", line.DebtorName),
                new XElement("PartitaIvaCodiceFiscale", line.DebtorFiscalId.ToUpperInvariant()),
                new XElement("Paese", line.DebtorCountry)),
            new XElement("Fattura", new XElement("Numero", line.InvoiceNumber), new XElement("Data", Day(line.InvoiceDate))),
            new XElement("DataScadenza", Day(line.DueDate)),
            new XElement("Importo", Amount(line.Amount)))));
        return XmlText.Write(new XElement("FlussoCessioneCrediti", new XAttribute("versione", "1.0"), header, assignor, assignee, credits));
    }

    /// <summary>Writes the cession notice with the payment data of the factor.</summary>
    /// <param name="context">The creditor side.</param>
    /// <param name="lines">The receivables.</param>
    /// <returns>The XML.</returns>
    public static string FatturaPaNotice(RemittanceContext context, IReadOnlyList<RemittanceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(lines);
        var iban = string.IsNullOrEmpty(context.FactorIban) ? context.CreditorIban : context.FactorIban;
        var entries = lines.Select(line => new XElement(
            "DatiCessionario",
            new XElement("NumeroFattura", line.InvoiceNumber),
            new XElement("DataFattura", Day(line.InvoiceDate)),
            new XElement(
                "CessionarioCommittente",
                new XElement("Denominazione", line.DebtorName),
                new XElement("IdFiscaleIVA", line.DebtorFiscalId.ToUpperInvariant())),
            new XElement(
                "DatiPagamento",
                new XElement("CondizioniPagamento", "TP02"),
                new XElement(
                    "DettaglioPagamento",
                    new XElement("Beneficiario", context.Assignee),
                    new XElement("ModalitaPagamento", "MP05"),
                    new XElement("DataScadenzaPagamento", Day(line.DueDate)),
                    new XElement("ImportoPagamento", Amount(line.Amount)),
                    new XElement("IBAN", iban)))));
        return XmlText.Write(new XElement(
            "ComunicazioneCessioneCredito",
            new XAttribute("versione", "FPR12"),
            new XElement("TerzoIntermediarioSoggettoEmittente", new XElement("DatiAnagrafici", new XElement("Denominazione", context.Assignee))),
            new XElement(
                "CedentePrestatore",
                new XElement("DatiAnagrafici", new XElement("IdFiscaleIVA", context.CreditorFiscalId.ToUpperInvariant()), new XElement("Denominazione", context.CreditorName))),
            entries));
    }

    /// <summary>Writes the Swiss schedule of assigned claims (Art. 164 ff. CO).</summary>
    /// <param name="context">The creditor side.</param>
    /// <param name="lines">The receivables.</param>
    /// <returns>The text.</returns>
    public static string SwissSchedule(RemittanceContext context, IReadOnlyList<RemittanceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(lines);
        var text = new StringBuilder();
        void Add(FormattableString line) => _ = text.Append(line.ToString(CultureInfo.InvariantCulture)).Append('\n');
        Add($"ASSIGNMENT OF CLAIMS (CESSION) - ART. 164 FF. CO");
        Add($"Schedule no. {context.BatchNumber} of {Day(context.RemittanceDate)}");
        Add($"Assignor : {context.CreditorName} ({context.CreditorFiscalId.ToUpperInvariant()})");
        Add($"Assignee : {context.Assignee}");
        Add($"Currency : {context.Currency}");
        Add($"Declaration of assignment (Art. 165 para. 1 CO, written form):");
        Add($"The assignor assigns to the assignee the claims listed below, with all ancillary rights (Art. 170 CO).");
        Add($"{(string.Equals(context.AccountingMode, AccountingModes.ProSoluto, StringComparison.Ordinal) ? "No recourse: the assignor answers only for the existence of the claims at the time of the assignment (Art. 171 para. 1 CO)." : "Recourse: the assignor answers for the existence of the claims and for their collection (Art. 171 para. 2 CO); an uncollected claim is reassigned.")}");
        Add($"{"#",-4} {"Invoice",-16} {"Invoice dt",-10} {"Due date",-10} {"Debtor",-24} {"Amount",14}");
        var number = 0;
        foreach (var line in lines)
        {
            number++;
            Add($"{number,-4} {Cut(line.InvoiceNumber, 16),-16} {Day(line.InvoiceDate),-10} {Day(line.DueDate),-10} {Cut(line.DebtorName, 24),-24} {Amount(line.Amount),14}");
        }

        Add($"{"Total assigned claims",-67} {Amount(lines.Sum(l => l.Amount)),16}");
        Add($"{"Advance (" + Amount(context.AdvancePercentage) + "%)",-67} {Amount(context.AdvanceAmount),16}");
        Add($"Debtor notice (Art. 167 CO): payment is to be made to {context.Assignee}{(string.IsNullOrEmpty(context.FactorIban) ? string.Empty : ", IBAN " + context.FactorIban)}.");
        Add($"Payment to the assignor after this notice does not release the debtor.");
        return text.ToString();
    }

    private static string Cut(string value, int length) => value.Length > length ? value[..length] : value;

    private static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
