// <copyright file="Pain002Reader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Reads an ISO 20022 pain.002 payment status report (the elements are found by their local name, so any version of the schema
/// works). The status of each payment is classified as accepted (ACCP, ACSP, ACSC, ACTC, ACWC), rejected (RJCT) or pending
/// (anything else, such as PDNG or RCVD).
/// </summary>
public static class Pain002Reader
{
    /// <summary>
    /// The problem code of a document that is not a usable pain.002 report.
    /// </summary>
    public const string InvalidFileCode = "invalid_pain002_file";

    /// <summary>
    /// The outcome of an accepted payment.
    /// </summary>
    public const string Accepted = "accepted";

    /// <summary>
    /// The outcome of a rejected payment.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The outcome of a payment that is still pending.
    /// </summary>
    public const string Pending = "pending";

    private const string RejectedStatus = "RJCT";

    private static readonly string[] AcceptedStatuses = ["ACCP", "ACSP", "ACSC", "ACTC", "ACWC"];

    /// <summary>
    /// Reads a report.
    /// </summary>
    /// <param name="content">The text of the file.</param>
    /// <returns>The summary of the report.</returns>
    /// <exception cref="BusinessRuleViolationException">The text is not a pain.002 report.</exception>
    public static Pain002ReportDto Parse(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var document = CamtXml.Load(content);
        var report = CamtXml.First(document.Root, "CstmrPmtStsRpt")
            ?? throw new BusinessRuleViolationException(InvalidFileCode, "The file is not a valid pain.002 payment status report.");
        var original = CamtXml.First(report, "OrgnlGrpInfAndSts");
        var transactions = new List<Pain002TransactionDto>();
        foreach (var payment in CamtXml.Children(report, "OrgnlPmtInfAndSts"))
        {
            foreach (var item in CamtXml.Children(payment, "TxInfAndSts"))
            {
                var status = CamtXml.Text(item, "TxSts") ?? CamtXml.Text(payment, "PmtInfSts") ?? "PDNG";
                transactions.Add(new Pain002TransactionDto(
                    CamtXml.Text(item, "OrgnlEndToEndId"),
                    status,
                    OutcomeOf(status),
                    CamtXml.Text(item, "StsRsnInf", "Rsn", "Cd")));
            }
        }

        return new Pain002ReportDto(
            CamtXml.Text(report, "GrpHdr", "MsgId"),
            CamtXml.Text(original, "OrgnlMsgId"),
            CamtXml.Text(original, "GrpSts"),
            transactions.Count(static t => string.Equals(t.Outcome, Accepted, StringComparison.Ordinal)),
            transactions.Count(static t => string.Equals(t.Outcome, Rejected, StringComparison.Ordinal)),
            transactions.Count(static t => string.Equals(t.Outcome, Pending, StringComparison.Ordinal)),
            transactions);
    }

    /// <summary>
    /// Classifies a pain.002 status code.
    /// </summary>
    /// <param name="status">The status code.</param>
    /// <returns><see cref="Accepted"/>, <see cref="Rejected"/> or <see cref="Pending"/>.</returns>
    public static string OutcomeOf(string status)
    {
        var other = string.Equals(status, RejectedStatus, StringComparison.OrdinalIgnoreCase) ? Rejected : Pending;
        return AcceptedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase) ? Accepted : other;
    }
}
