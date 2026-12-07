// <copyright file="Iso20022FileDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Tells the kind of an ISO 20022 file from the head of its text (Laravel "Iso20022HubController"): a payment status report
/// carries "pain.002" or "CstmrPmtStsRpt", a credit transfer initiation "pain.001" or "CstmrCdtTrfInitn"; anything else is
/// treated as a statement.
/// </summary>
public static partial class Iso20022FileDetector
{
    private const int HeadLength = 2048;

    [GeneratedRegex(@"pain\.002|CstmrPmtStsRpt", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex StatusReportPattern { get; }

    [GeneratedRegex(@"pain\.001|CstmrCdtTrfInitn", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex InitiationPattern { get; }

    /// <summary>
    /// Detects the kind of a file.
    /// </summary>
    /// <param name="content">The text of the file.</param>
    /// <returns>The kind.</returns>
    public static Iso20022FileType Detect(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var head = content.Length > HeadLength ? content[..HeadLength] : content;
        var initiation = InitiationPattern.IsMatch(head) ? Iso20022FileType.PaymentInitiation : Iso20022FileType.Statement;
        return StatusReportPattern.IsMatch(head) ? Iso20022FileType.StatusReport : initiation;
    }
}
