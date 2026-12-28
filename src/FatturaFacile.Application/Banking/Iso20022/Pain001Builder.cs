// <copyright file="Pain001Builder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Renders a pain.001.001.03 or pain.001.001.09 customer credit transfer initiation (one payment information block that books the
/// transfers as a batch). The "it" scheme adds the SEPA service level and the shared charge bearer; texts are cut to the lengths
/// of the standard.
/// </summary>
public static class Pain001Builder
{
    /// <summary>
    /// The version of the 2009 schema.
    /// </summary>
    public const string Version03 = "03";

    /// <summary>
    /// The version of the 2019 schema.
    /// </summary>
    public const string Version09 = "09";

    /// <summary>
    /// The SEPA payment scheme of Italy.
    /// </summary>
    public const string SchemeIt = "it";

    /// <summary>
    /// The Swiss payment scheme.
    /// </summary>
    public const string SchemeCh = "ch";

    private const int NameMaxLength = 70;
    private const int RemittanceMaxLength = 140;
    private const int IdMaxLength = 35;

    /// <summary>
    /// Gets the namespace of a version of the schema.
    /// </summary>
    /// <param name="version">The version ("03" or "09").</param>
    /// <returns>The namespace.</returns>
    public static string NamespaceOf(string version) =>
        "urn:iso:std:iso:20022:tech:xsd:pain.001.001." + version;

    /// <summary>
    /// Builds the document.
    /// </summary>
    /// <param name="document">The content of the file.</param>
    /// <returns>The XML text.</returns>
    public static string Build(Pain001Document document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var ns = XNamespace.Get(NamespaceOf(document.Version));
        var count = document.Payments.Count.ToString(CultureInfo.InvariantCulture);
        var control = Format(document.Payments.Sum(static p => p.Amount));
        var legacy = string.Equals(document.Version, Version03, StringComparison.Ordinal);
        var italian = string.Equals(document.Scheme, SchemeIt, StringComparison.Ordinal);
        var date = document.ExecutionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var batch = new XElement(
            ns + "PmtInf",
            new XElement(ns + "PmtInfId", Cut(document.MessageId + "-1", IdMaxLength)),
            new XElement(ns + "PmtMtd", "TRF"),
            new XElement(ns + "BtchBookg", "true"),
            new XElement(ns + "NbOfTxs", count),
            new XElement(ns + "CtrlSum", control));
        if (italian)
        {
            batch.Add(new XElement(ns + "PmtTpInf", new XElement(ns + "SvcLvl", new XElement(ns + "Cd", "SEPA"))));
        }

        batch.Add(
            legacy ? new XElement(ns + "ReqdExctnDt", date) : new XElement(ns + "ReqdExctnDt", new XElement(ns + "Dt", date)),
            new XElement(ns + "Dbtr", new XElement(ns + "Nm", Cut(document.DebtorName, NameMaxLength))),
            new XElement(ns + "DbtrAcct", new XElement(ns + "Id", new XElement(ns + "IBAN", document.DebtorIban))),
            new XElement(ns + "DbtrAgt", new XElement(ns + "FinInstnId", new XElement(ns + "Othr", new XElement(ns + "Id", "NOTPROVIDED")))));
        if (italian)
        {
            batch.Add(new XElement(ns + "ChrgBr", "SLEV"));
        }

        foreach (var payment in document.Payments)
        {
            batch.Add(Transfer(ns, payment, document.Currency));
        }

        var header = new XElement(
            ns + "GrpHdr",
            new XElement(ns + "MsgId", Cut(document.MessageId, IdMaxLength)),
            new XElement(ns + "CreDtTm", document.CreatedAt.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)),
            new XElement(ns + "NbOfTxs", count),
            new XElement(ns + "CtrlSum", control),
            new XElement(ns + "InitgPty", new XElement(ns + "Nm", Cut(document.DebtorName, NameMaxLength))));
        var root = new XElement(ns + "Document", new XElement(ns + "CstmrCdtTrfInitn", header, batch));
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root;
    }

    /// <summary>
    /// Checks that the number of transfers and the control sum of a rendered document agree with its body.
    /// </summary>
    /// <param name="xml">The rendered document.</param>
    /// <returns><see langword="true"/> when the count and the sum agree.</returns>
    public static bool IsConsistent(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var elements = XDocument.Parse(xml).Descendants().ToList();
        var count = Named(elements, "CdtTrfTxInf").Count();
        var sum = Named(elements, "InstdAmt").Sum(static e => decimal.Parse(e.Value, CultureInfo.InvariantCulture));
        var header = Named(elements, "GrpHdr").First().Elements().ToList();
        var declaredCount = int.Parse(Named(header, "NbOfTxs").First().Value, CultureInfo.InvariantCulture);
        var declaredSum = decimal.Parse(Named(header, "CtrlSum").First().Value, CultureInfo.InvariantCulture);
        return declaredCount == count && declaredSum == sum;
    }

    /// <summary>
    /// Formats an amount with a point and two decimals.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Format(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);

    private static IEnumerable<XElement> Named(IEnumerable<XElement> elements, string localName) =>
        elements.Where(e => string.Equals(e.Name.LocalName, localName, StringComparison.Ordinal));

    private static XElement Transfer(XNamespace ns, Pain001Payment payment, string currency) =>
        new(
            ns + "CdtTrfTxInf",
            new XElement(ns + "PmtId", new XElement(ns + "EndToEndId", Cut(payment.EndToEndId, IdMaxLength))),
            new XElement(ns + "Amt", new XElement(ns + "InstdAmt", new XAttribute("Ccy", currency), Format(payment.Amount))),
            new XElement(ns + "Cdtr", new XElement(ns + "Nm", Cut(payment.CreditorName, NameMaxLength))),
            new XElement(ns + "CdtrAcct", new XElement(ns + "Id", new XElement(ns + "IBAN", payment.CreditorIban))),
            Remittance(ns, payment));

    private static XElement Remittance(XNamespace ns, Pain001Payment payment)
    {
        var text = Cut(payment.Remittance, RemittanceMaxLength);
        if (string.IsNullOrEmpty(payment.Reference) || payment.ReferenceType is not ("QRR" or "SCOR"))
        {
            return new XElement(ns + "RmtInf", new XElement(ns + "Ustrd", text));
        }

        var kind = string.Equals(payment.ReferenceType, "SCOR", StringComparison.Ordinal)
            ? new XElement(ns + "Cd", "SCOR")
            : new XElement(ns + "Prtry", "QRR");
        return new XElement(
            ns + "RmtInf",
            new XElement(
                ns + "Strd",
                new XElement(
                    ns + "CdtrRefInf",
                    new XElement(ns + "Tp", new XElement(ns + "CdOrPrtry", kind)),
                    new XElement(ns + "Ref", payment.Reference)),
                new XElement(ns + "AddtlRmtInf", text)));
    }

    private static string Cut(string value, int length) =>
        value.Length <= length ? value : value[..length];
}
