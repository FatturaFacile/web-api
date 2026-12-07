// <copyright file="WithholdingCertificationCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Writes the CSV file of the annual withholding certifications: one row per supplier, withholding type and reason with the number
/// of payments, the gross amount, the taxable amount and the tax withheld.
/// </summary>
public static class WithholdingCertificationCsvWriter
{
    /// <summary>
    /// Writes the file of a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="lines">The lines of the settlements of the year.</param>
    /// <returns>The CSV file.</returns>
    public static LedgerExportFile Write(int year, IReadOnlyList<WithholdingSettlementLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        StringBuilder text = new();
        _ = text.Append("year,supplier_id,withholding_type,reason,payments,gross_paid,taxable_amount,withheld_amount\r\n");
        var groups = lines
            .GroupBy(l => (l.SupplierId, l.WithholdingType, Reason: l.Reason ?? string.Empty))
            .OrderBy(g => g.Key.SupplierId)
            .ThenBy(g => g.Key.WithholdingType, StringComparer.Ordinal)
            .ThenBy(g => g.Key.Reason, StringComparer.Ordinal);
        foreach (var group in groups)
        {
            _ = text
                .Append(year.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(group.Key.SupplierId).Append(',')
                .Append(group.Key.WithholdingType).Append(',')
                .Append(group.Key.Reason).Append(',')
                .Append(group.Count().ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(Amount(group.Sum(l => l.GrossPaid))).Append(',')
                .Append(Amount(group.Sum(l => l.TaxableAmount))).Append(',')
                .Append(Amount(group.Sum(l => l.WithheldAmount))).Append("\r\n");
        }

        return new LedgerExportFile(Encoding.UTF8.GetBytes(text.ToString()), "text/csv", string.Create(CultureInfo.InvariantCulture, $"withholding-certification-{year}.csv"));
    }

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
