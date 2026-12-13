// <copyright file="SedaXmlBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Builds the mandate request files (pain.009, pain.010 and pain.011).</summary>
public static class SedaXmlBuilder
{
    private const int ReasonMaxLength = 105;

    /// <summary>Builds the request that aligns the debtor bank with the mandate.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="type">The request type.</param>
    /// <param name="reference">The message reference.</param>
    /// <param name="creditorName">The creditor.</param>
    /// <param name="reason">The cancellation reason.</param>
    /// <param name="createdAt">The creation time.</param>
    /// <returns>The XML.</returns>
    public static string Build(SddMandate mandate, string type, string reference, string creditorName, string? reason, DateTime createdAt)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        var (version, root, detailName) = type switch
        {
            SedaMessageTypes.Activation => ("pain.009.001.01", "MndtInitnReq", "Mndt"),
            SedaMessageTypes.Modification => ("pain.010.001.01", "MndtAmdmntReq", "UndrlygAmdmntDtls"),
            _ => ("pain.011.001.01", "MndtCxlReq", "UndrlygCxlDtls"),
        };
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:" + version;
        XElement El(string name, params object?[] content) => new(ns + name, content);

        var header = El(
            "GrpHdr",
            El("MsgId", reference),
            El("CreDtTm", createdAt.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)),
            El("InitgPty", El("Nm", creditorName)));
        var detail = El(detailName);
        if (string.Equals(type, SedaMessageTypes.Cancellation, StringComparison.Ordinal))
        {
            var why = reason ?? mandate.RevocationReason ?? mandate.Status;
            detail.Add(El("OrgnlMndtId", mandate.MandateReference), El("CxlRsn", El("AddtlInf", why.Length <= ReasonMaxLength ? why : why[..ReasonMaxLength])));
        }
        else
        {
            var modification = string.Equals(type, SedaMessageTypes.Modification, StringComparison.Ordinal);
            var target = modification ? El("Mndt") : detail;
            if (modification)
            {
                detail.Add(target);
            }

            target.Add(
                El("MndtId", mandate.MandateReference),
                El("Tp", El("LclInstrm", mandate.Scheme)),
                El("DtOfSgntr", mandate.SignatureDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                El("SeqTp", string.Equals(mandate.SequenceMode, SddSequenceModes.OneOff, StringComparison.Ordinal) ? SddSequenceTypes.OneOff : SddSequenceTypes.Recurrent),
                El("Dbtr", El("Nm", mandate.DebtorName)),
                El("DbtrAcct", El("Id", El("IBAN", mandate.DebtorIban))),
                mandate.CreditorIdentifier is null ? null : El("CdtrSchmeId", mandate.CreditorIdentifier));
            if (modification)
            {
                detail.Add(El(
                    "OrgnlMndt",
                    El("OrgnlMndtId", mandate.PreviousMandateReference ?? mandate.MandateReference),
                    mandate.PreviousDebtorIban is null ? null : El("OrgnlDbtrAcct", El("Id", El("IBAN", mandate.PreviousDebtorIban)))));
            }
        }

        var document = new XDocument(new XDeclaration("1.0", "UTF-8", standalone: null), El("Document", El(root, header, detail)));
        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true }))
        {
            document.Save(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
