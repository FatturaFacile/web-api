// <copyright file="Pain008Builder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Builds the CBI SEPA Direct Debit file (pain.008.001.02).</summary>
public static class Pain008Builder
{
    private const int IdMaxLength = 35;
    private const int NameMaxLength = 70;
    private const int RemittanceMaxLength = 140;
    private const string Currency = "EUR";

    private static readonly XNamespace Ns = "urn:iso:std:iso:20022:tech:xsd:pain.008.001.02";

    /// <summary>Folds a text to the SEPA character set and cuts it.</summary>
    /// <param name="value">The text.</param>
    /// <param name="maxLength">The length.</param>
    /// <returns>The clean text.</returns>
    public static string Clean(string value, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(value);
        var builder = new StringBuilder(value.Length);
        foreach (var c in value.Replace("ß", "ss", StringComparison.Ordinal).Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(c) || "/-?:().,'+".Contains(c, StringComparison.Ordinal))
            {
                _ = builder.Append(c);
            }
            else if (char.IsWhiteSpace(c) && builder.Length > 0 && builder[^1] != ' ')
            {
                _ = builder.Append(' ');
            }
        }

        var text = builder.ToString().Trim();
        return text.Length <= maxLength ? text : text[..maxLength].TrimEnd();
    }

    /// <summary>Builds the file.</summary>
    /// <param name="message">The content.</param>
    /// <returns>The XML.</returns>
    public static string Build(Pain008Message message)
    {
        ArgumentNullException.ThrowIfNull(message);
        var header = El(
            "GrpHdr",
            El("MsgId", Clean(message.MessageId, IdMaxLength)),
            El("CreDtTm", message.CreatedAt.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)),
            El("NbOfTxs", message.Transactions.Count.ToString(CultureInfo.InvariantCulture)),
            El("CtrlSum", Amount(message.Transactions.Sum(t => t.Amount))),
            El(
                "InitgPty",
                El("Nm", Clean(message.CreditorName, NameMaxLength)),
                string.IsNullOrEmpty(message.Cuc) ? null : El("Id", El("OrgId", El("Othr", El("Id", Clean(message.Cuc, IdMaxLength)), El("Issr", "CBI"))))));
        var groups = message.Transactions
            .GroupBy(t => t.SequenceType, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => PaymentInformation(message, g.Key, [.. g]));
        var document = new XDocument(new XDeclaration("1.0", "UTF-8", standalone: null), El("Document", El("CstmrDrctDbtInitn", header, groups)));

        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true }))
        {
            document.Save(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static XElement El(string name, params object?[] content) => new(Ns + name, content);

    private static string Amount(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);

    private static string Compact(string iban) => iban.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();

    private static XElement Agent(string name, string? bic) => El(
        name,
        El("FinInstnId", string.IsNullOrEmpty(bic) ? El("Othr", El("Id", "NOTPROVIDED")) : El("BIC", bic.ToUpperInvariant())));

    private static XElement Account(string name, string iban) => El(name, El("Id", El("IBAN", Compact(iban))));

    private static XElement PaymentInformation(Pain008Message message, string sequence, List<Pain008Transaction> transactions) => El(
        "PmtInf",
        El("PmtInfId", Clean(message.MessageId + "-" + sequence, IdMaxLength)),
        El("PmtMtd", "DD"),
        El("BtchBookg", "true"),
        El("NbOfTxs", transactions.Count.ToString(CultureInfo.InvariantCulture)),
        El("CtrlSum", Amount(transactions.Sum(t => t.Amount))),
        El("PmtTpInf", El("SvcLvl", El("Cd", "SEPA")), El("LclInstrm", El("Cd", message.Scheme)), El("SeqTp", sequence)),
        El("ReqdColltnDt", message.CollectionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        El("Cdtr", El("Nm", Clean(message.CreditorName, NameMaxLength))),
        Account("CdtrAcct", message.CreditorIban),
        Agent("CdtrAgt", message.CreditorBic),
        El("ChrgBr", "SLEV"),
        El("CdtrSchmeId", El("Id", El("PrvtId", El("Othr", El("Id", Clean(message.CreditorIdentifier, IdMaxLength)), El("SchmeNm", El("Prtry", "SEPA")))))),
        transactions.Select(Debit));

    private static XElement Debit(Pain008Transaction transaction) => El(
        "DrctDbtTxInf",
        El("PmtId", El("EndToEndId", Clean(transaction.EndToEndId, IdMaxLength))),
        new XElement(Ns + "InstdAmt", new XAttribute("Ccy", Currency), Amount(transaction.Amount)),
        El("DrctDbtTx", MandateInformation(transaction)),
        Agent("DbtrAgt", transaction.DebtorBic),
        El("Dbtr", El("Nm", Clean(transaction.DebtorName, NameMaxLength))),
        Account("DbtrAcct", transaction.DebtorIban),
        string.IsNullOrEmpty(transaction.RemittanceInfo) ? null : El("RmtInf", El("Ustrd", Clean(transaction.RemittanceInfo, RemittanceMaxLength))));

    private static XElement MandateInformation(Pain008Transaction transaction)
    {
        var information = El(
            "MndtRltdInf",
            El("MndtId", Clean(transaction.MandateId, IdMaxLength)),
            El("DtOfSgntr", transaction.SignatureDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        if (transaction.OriginalMandateId is null && transaction.OriginalDebtorIban is null)
        {
            return information;
        }

        information.Add(
            El("AmdmntInd", "true"),
            El(
                "AmdmntInfDtls",
                transaction.OriginalMandateId is null ? null : El("OrgnlMndtId", Clean(transaction.OriginalMandateId, IdMaxLength)),
                transaction.OriginalDebtorIban is null ? null : Account("OrgnlDbtrAcct", transaction.OriginalDebtorIban)));
        return information;
    }
}
