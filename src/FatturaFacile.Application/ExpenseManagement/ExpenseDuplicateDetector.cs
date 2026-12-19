// <copyright file="ExpenseDuplicateDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Finds expense lines that look like the one being entered: the same receipt file, or the same merchant, day and amount.</summary>
/// <param name="lines">The expense lines.</param>
/// <param name="reports">The expense reports.</param>
public sealed partial class ExpenseDuplicateDetector(IRepository<ExpenseLine> lines, IRepository<ExpenseReport> reports)
{
    private const int MaxMatches = 5;

    [GeneratedRegex("[^a-z0-9]+", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NonAlphanumeric { get; }

    /// <summary>Reduces a merchant name to lower-case letters and digits separated by single spaces, accents removed.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The normalized name.</returns>
    public static string NormalizeMerchant(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var decomposed = name.Normalize(NormalizationForm.FormD);
        var ascii = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark))
        {
            _ = ascii.Append(c);
        }

        return NonAlphanumeric.Replace(ascii.ToString().ToLowerInvariant(), " ").Trim();
    }

    /// <summary>Finds the duplicates of a line.</summary>
    /// <param name="sha256">The SHA-256 of the receipt, when there is one.</param>
    /// <param name="merchantName">The merchant.</param>
    /// <param name="date">The day of the expense.</param>
    /// <param name="amountInBase">The amount in the currency of the report.</param>
    /// <param name="excludeLineId">The line itself, which is never its own duplicate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A violation for every duplicate found.</returns>
    public async Task<IReadOnlyList<ExpenseViolation>> FindAsync(string? sha256, string merchantName, DateOnly date, decimal amountInBase, Guid? excludeLineId, CancellationToken cancellationToken)
    {
        List<ExpenseViolation> warnings = [];
        HashSet<Guid> seen = [];
        if (!string.IsNullOrEmpty(sha256))
        {
            var sameFile = await lines.ListAsync(l => l.ReceiptSha256 == sha256, cancellationToken).ConfigureAwait(false);
            foreach (var (line, report) in await LiveAsync(sameFile, excludeLineId, MaxMatches, cancellationToken).ConfigureAwait(false))
            {
                _ = seen.Add(line.Id);
                warnings.Add(Warning("duplicate_receipt_hash", ExpenseSeverities.Blocking, line, report));
            }
        }

        var merchant = NormalizeMerchant(merchantName);
        if (merchant.Length > 0)
        {
            var sameDay = await lines.ListAsync(l => l.NormalizedMerchant == merchant && l.ExpenseDate == date, cancellationToken).ConfigureAwait(false);
            var sameAmount = sameDay.Where(l => l.AmountInBaseCurrency == amountInBase).ToList();
            foreach (var (line, report) in await LiveAsync(sameAmount, excludeLineId, MaxMatches, cancellationToken).ConfigureAwait(false))
            {
                if (!seen.Contains(line.Id))
                {
                    warnings.Add(Warning("duplicate_merchant_date_amount", ExpenseSeverities.Warning, line, report));
                }
            }
        }

        return warnings;
    }

    private static ExpenseViolation Warning(string code, string severity, ExpenseLine line, ExpenseReport report) =>
        ExpenseViolations.Create(
            code,
            severity,
            ("report_number", report.ReportNumber),
            ("merchant", line.MerchantName),
            ("amount", ExpenseMoney.Text(line.AmountInBaseCurrency)),
            ("matched_line_id", line.Id.ToString()));

    private async Task<IReadOnlyList<(ExpenseLine Line, ExpenseReport Report)>> LiveAsync(IReadOnlyList<ExpenseLine> candidates, Guid? excludeLineId, int limit, CancellationToken cancellationToken)
    {
        var rows = candidates.Where(l => l.Id != excludeLineId).ToList();
        if (rows.Count == 0)
        {
            return [];
        }

        var ids = rows.Select(l => l.ExpenseReportId).Distinct().ToList();
        var owners = (await reports.ListAsync(r => ids.Contains(r.Id) && r.Status != ExpenseReportStatuses.Cancelled, cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => r.Id);
        return [.. rows.Where(l => owners.ContainsKey(l.ExpenseReportId)).Take(limit).Select(l => (l, owners[l.ExpenseReportId]))];
    }
}
