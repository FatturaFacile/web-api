// <copyright file="Pain008File.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The SEPA direct debit initiation pain.008 (001.02 or 001.08), one block per scheme and sequence type.</summary>
public static class Pain008File
{
    /// <summary>Writes the message.</summary>
    /// <param name="context">The creditor side.</param>
    /// <param name="lines">The receivables.</param>
    /// <returns>The XML.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The data does not allow the operation.</exception>
    public static string Build(RemittanceContext context, IReadOnlyList<RemittanceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(lines);
        if (context.CreditorIdentifier is not { } creditorId || !CollectionIdentifiers.IsValidSepaCreditorId(creditorId))
        {
            throw CollectionErrors.InvalidCreditorIdentifier();
        }

        foreach (var line in lines)
        {
            if (!IsComplete(line))
            {
                throw CollectionErrors.InvalidFileData("mandate", line.InvoiceNumber);
            }

            if (!IbanValidator.IsValid(line.DebtorIban))
            {
                throw CollectionErrors.InvalidFileData("debtor_iban", line.InvoiceNumber);
            }
        }

        var version = string.Equals(context.Pain008Version, "001.02", StringComparison.Ordinal) ? "001.02" : "001.08";
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:pain.008." + version;
        var messageId = string.Create(CultureInfo.InvariantCulture, $"SDD{context.BatchNumber:000000}{context.GeneratedAt:yyyyMMddHHmmss}");
        XElement El(string name, params object?[] content) => new(ns + name, content);
        var bicElement = string.Equals(version, "001.02", StringComparison.Ordinal) ? "BIC" : "BICFI";
        XElement Agent(string name, string? bic) => El(
            name,
            El("FinInstnId", bic is { Length: > 0 } && CollectionIdentifiers.IsValidBic(bic) ? El(bicElement, bic) : El("Othr", El("Id", "NOTPROVIDED"))));
        XElement Account(string name, string iban) => El(name, El("Id", El("IBAN", iban)));

        var groups = lines.GroupBy(l => (Instrument: string.Equals(l.Scheme, MandateSchemes.SepaB2B, StringComparison.Ordinal) ? "B2B" : "CORE", Sequence: l.SequenceType!));
        var blocks = groups.Select((group, index) => El(
            "PmtInf",
            El("PmtInfId", string.Create(CultureInfo.InvariantCulture, $"{messageId}-{index + 1}")),
            El("PmtMtd", "DD"),
            El("BtchBookg", "true"),
            El("NbOfTxs", group.Count().ToString(CultureInfo.InvariantCulture)),
            El("CtrlSum", Amount(group.Sum(l => l.Amount))),
            El("PmtTpInf", El("SvcLvl", El("Cd", "SEPA")), El("LclInstrm", El("Cd", group.Key.Instrument)), El("SeqTp", group.Key.Sequence)),
            El("ReqdColltnDt", context.ExecutionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            El("Cdtr", El("Nm", Name(context.CreditorName))),
            Account("CdtrAcct", context.CreditorIban),
            Agent("CdtrAgt", context.CreditorBic),
            El("ChrgBr", "SLEV"),
            El("CdtrSchmeId", El("Id", El("PrvtId", El("Othr", El("Id", creditorId), El("SchmeNm", El("Prtry", "SEPA")))))),
            group.Select(line => El(
                "DrctDbtTxInf",
                El("PmtId", El("EndToEndId", line.EndToEndId)),
                new XElement(ns + "InstdAmt", new XAttribute("Ccy", context.Currency), Amount(line.Amount)),
                El("DrctDbtTx", El("MndtRltdInf", El("MndtId", line.MandateReference), El("DtOfSgntr", line.MandateSignedAt!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))),
                Agent("DbtrAgt", line.DebtorBic),
                El("Dbtr", El("Nm", Name(line.DebtorName))),
                Account("DbtrAcct", line.DebtorIban),
                El("RmtInf", El("Ustrd", Pain008Builder.Clean(string.Create(CultureInfo.InvariantCulture, $"Fattura {line.InvoiceNumber} del {line.InvoiceDate:dd'/'MM'/'yyyy}"), 140)))))));
        var header = El(
            "GrpHdr",
            El("MsgId", messageId),
            El("CreDtTm", context.GeneratedAt.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)),
            El("NbOfTxs", lines.Count.ToString(CultureInfo.InvariantCulture)),
            El("CtrlSum", Amount(lines.Sum(l => l.Amount))),
            El("InitgPty", El("Nm", Name(context.CreditorName))));
        return XmlText.Write(El("Document", El("CstmrDrctDbtInitn", header, blocks)));
    }

    private static bool IsComplete(RemittanceLine line) =>
        line is { Scheme: { } scheme, MandateReference: not null, MandateSignedAt: not null, SequenceType: not null } && MandateSchemes.IsSepa(scheme);

    private static string Name(string value) => Pain008Builder.Clean(value, 70);

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
