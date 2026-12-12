// <copyright file="PaymentFlowXmlDecorator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.FiscalEngine.Xml;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>
/// Adds to a pain.001 file what the flows carry beyond the plain transfer: the CUC of the CBI initiator (Laravel "CbiInitiatorDecorator"),
/// the category purpose, the charge bearer, the BIC of the creditor banks and the structured creditor references.
/// </summary>
public static class PaymentFlowXmlDecorator
{
    /// <summary>The issuer of a CUC.</summary>
    public const string CbiIssuer = "CBI";

    /// <summary>Checks a file against the XML schema of its pain.001 version.</summary>
    /// <param name="xml">The file.</param>
    /// <exception cref="Exceptions.RequestValidationException">The file does not follow the schema.</exception>
    public static void EnsureSchema(string xml)
    {
        if (new Pain001SchemaCheck().Errors(xml) is { Count: > 0 } errors)
        {
            throw RequestValidationException.ForField("lines", errors[0]);
        }
    }

    /// <summary>Decorates a file.</summary>
    /// <param name="xml">The file.</param>
    /// <param name="cuc">The CUC, if any.</param>
    /// <param name="categoryPurpose">The category purpose, if any.</param>
    /// <param name="chargeBearer">The charge bearer, if any.</param>
    /// <param name="lines">The payments of the file.</param>
    /// <returns>The decorated file.</returns>
    public static string Apply(string xml, string? cuc, string? categoryPurpose, string? chargeBearer, IReadOnlyList<PaymentLine> lines)
    {
        ArgumentNullException.ThrowIfNull(xml);
        ArgumentNullException.ThrowIfNull(lines);
        var document = XDocument.Parse(xml);
        var ns = document.Root!.Name.Namespace;
        var batch = document.Descendants(ns + "PmtInf").Single();
        if (cuc is not null)
        {
            var party = document.Descendants(ns + "InitgPty").Single();
            party.Add(new XElement(ns + "Id", new XElement(ns + "OrgId", new XElement(ns + "Othr", new XElement(ns + "Id", cuc), new XElement(ns + "Issr", CbiIssuer)))));
        }

        if (categoryPurpose is not null)
        {
            var type = batch.Element(ns + "PmtTpInf");
            if (type is null)
            {
                type = new XElement(ns + "PmtTpInf");
                batch.Element(ns + "CtrlSum")!.AddAfterSelf(type);
            }

            type.Add(new XElement(ns + "CtgyPurp", new XElement(ns + "Cd", categoryPurpose)));
        }

        if (chargeBearer is not null)
        {
            batch.Element(ns + "ChrgBr")?.Remove();
            batch.Element(ns + "DbtrAgt")!.AddAfterSelf(new XElement(ns + "ChrgBr", chargeBearer));
        }

        var legacy = document.Root.Name.NamespaceName.EndsWith(".03", StringComparison.Ordinal);
        foreach (var transfer in batch.Elements(ns + "CdtTrfTxInf"))
        {
            var id = transfer.Element(ns + "PmtId")!.Element(ns + "EndToEndId")!.Value;
            if (lines.FirstOrDefault(l => string.Equals(l.EndToEndId, id, StringComparison.Ordinal)) is { } line)
            {
                Decorate(transfer, ns, line, legacy);
            }
        }

        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + document.Root;
    }

    private static void Decorate(XElement transfer, XNamespace ns, PaymentLine line, bool legacy)
    {
        if (!string.IsNullOrWhiteSpace(line.RecipientBic))
        {
            var bic = new XElement(ns + (legacy ? "BIC" : "BICFI"), line.RecipientBic.ToUpperInvariant());
            transfer.Element(ns + "Cdtr")!.AddBeforeSelf(new XElement(ns + "CdtrAgt", new XElement(ns + "FinInstnId", bic)));
        }

        var reference = line.StructuredCreditorRef?.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        if (string.IsNullOrEmpty(reference))
        {
            return;
        }

        var type = reference.All(char.IsAsciiDigit) ? new XElement(ns + "Prtry", "QRR") : new XElement(ns + "Cd", "SCOR");
        transfer.Element(ns + "RmtInf")!.ReplaceNodes(new XElement(
            ns + "Strd",
            new XElement(ns + "CdtrRefInf", new XElement(ns + "Tp", new XElement(ns + "CdOrPrtry", type)), new XElement(ns + "Ref", reference))));
    }
}
