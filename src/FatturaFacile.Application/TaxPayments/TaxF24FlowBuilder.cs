// <copyright file="TaxF24FlowBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Fixed-width telematic flows of a delegation (Laravel "F24TelematicFlowBuilder"): CRLF terminated records, zero padded amounts in cents and
/// upper-case ASCII text padded on the right.
/// </summary>
public static class TaxF24FlowBuilder
{
    /// <summary>The record length of the CBI home banking flow.</summary>
    public const int CbiLength = 120;

    /// <summary>The record length of the Entratel flow.</summary>
    public const int EntratelLength = 300;

    /// <summary>Builds the CBI home banking flow.</summary>
    /// <param name="f24">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <param name="createdAt">The creation time.</param>
    /// <returns>The flow.</returns>
    public static string Cbi(TaxF24Delegation f24, IReadOnlyList<TaxF24Line> rows, DateTime createdAt)
    {
        ArgumentNullException.ThrowIfNull(f24);
        ArgumentNullException.ThrowIfNull(rows);
        var records = new List<string>
        {
            Record(CbiLength, "IB", Alpha(Short(f24.Reference), 8), Numeric(createdAt.ToString("yyyyMMdd", CultureInfo.InvariantCulture), 8), Alpha("F24", 3)),
            Record(CbiLength, "10", Numeric("1", 7), Numeric(Day(f24.PaymentDueDate), 8), Cents(f24.TotalDebit, 15), Cents(f24.TotalCreditOffset, 15), Cents(f24.FinalNetBalance, 15)),
            Record(CbiLength, "20", Alpha(f24.TaxpayerFiscalCode, 16), Alpha(f24.VatNumber, 11), Alpha(f24.TaxpayerName, 60)),
        };
        var ordered = Ordered(rows);
        for (var index = 0; index < ordered.Count; index++)
        {
            var line = ordered[index];
            records.Add(Record(
                CbiLength,
                "30",
                Numeric(Text(index + 1), 4),
                Alpha(SectionCode(line.Section), 1),
                Alpha(line.TaxCode, 6),
                Alpha(line.EntityCode, 8),
                Alpha(line.Installment, 4),
                Alpha(line.ReferenceNumber, 10),
                Numeric(line.ReferenceYear ?? string.Empty, 4),
                Cents(line.DebitAmount, 13),
                Cents(line.CreditAmount, 13)));
        }

        records.Add(Record(CbiLength, "EF", Numeric(Text(records.Count + 1), 6), Cents(f24.FinalNetBalance, 15)));
        return string.Join("\r\n", records) + "\r\n";
    }

    /// <summary>Builds the Agenzia delle Entrate F24 / Entratel flow.</summary>
    /// <param name="f24">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <param name="createdAt">The creation time.</param>
    /// <param name="supplierFiscalCode">The fiscal code of the sender.</param>
    /// <returns>The flow.</returns>
    public static string Entratel(TaxF24Delegation f24, IReadOnlyList<TaxF24Line> rows, DateTime createdAt, string supplierFiscalCode)
    {
        ArgumentNullException.ThrowIfNull(f24);
        ArgumentNullException.ThrowIfNull(rows);
        var records = new List<string>
        {
            Record(EntratelLength, "A", Alpha(supplierFiscalCode, 16), Numeric(createdAt.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture), 14), Alpha("F24", 3), Alpha(Short(f24.Reference), 8)),
            Record(EntratelLength, "M", Alpha(f24.TaxpayerFiscalCode, 16), Alpha(f24.VatNumber, 11), Alpha(f24.TaxpayerName, 60), Numeric(Day(f24.PaymentDueDate), 8), Cents(f24.TotalDebit, 15), Cents(f24.TotalCreditOffset, 15), Cents(f24.FinalNetBalance, 15)),
        };
        var ordered = Ordered(rows);
        for (var index = 0; index < ordered.Count; index++)
        {
            var line = ordered[index];
            records.Add(Record(
                EntratelLength,
                "V",
                Numeric(Text(index + 1), 4),
                Alpha(SectionCode(line.Section), 1),
                Alpha(line.TaxCode, 8),
                Alpha(line.EntityCode, 10),
                Alpha(line.ReferenceNumber, 17),
                Alpha(line.Installment, 4),
                Numeric(line.ReferenceYear ?? string.Empty, 4),
                Cents(line.DebitAmount, 15),
                Cents(line.CreditAmount, 15)));
        }

        records.Add(Record(EntratelLength, "Z", Numeric("1", 6), Numeric(Text(ordered.Count), 6), Cents(f24.TotalDebit, 15), Cents(f24.TotalCreditOffset, 15)));
        return string.Join("\r\n", records) + "\r\n";
    }

    /// <summary>Orders lines by section, keeping their order within a section.</summary>
    /// <param name="rows">The lines.</param>
    /// <returns>The ordered lines.</returns>
    public static IReadOnlyList<TaxF24Line> Ordered(IReadOnlyList<TaxF24Line> rows)
    {
        var order = TaxF24Sections.All.ToList();
        return [.. rows.OrderBy(l => order.IndexOf(l.Section)).ThenBy(l => l.Position)];
    }

    private static string Record(int length, string type, params string[] fields) => (type + string.Concat(fields)).PadRight(length);

    private static string Text(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Day(DateOnly date) => date.ToString("ddMMyyyy", CultureInfo.InvariantCulture);

    private static string Cents(decimal amount, int width) =>
        Numeric(Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture), width);

    private static string Numeric(string value, int width)
    {
        var digits = new string([.. value.Where(char.IsAsciiDigit)]);
        return digits.Length > width ? digits[^width..] : digits.PadLeft(width, '0');
    }

    private static string Alpha(string? value, int width)
    {
        var folded = (value ?? string.Empty).Trim().ToUpperInvariant().Normalize(NormalizationForm.FormD);
        var ascii = new string([.. folded.Where(c => char.IsAsciiLetterOrDigit(c) || " .,'/-".Contains(c, StringComparison.Ordinal))]);
        return ascii.Length > width ? ascii[..width] : ascii.PadRight(width);
    }

    private static string Short(string reference)
    {
        var clean = new string([.. reference.ToUpperInvariant().Where(char.IsAsciiLetterOrDigit)]);
        return clean.Length > 8 ? clean[^8..] : clean;
    }

    private static string SectionCode(string section) => section switch
    {
        TaxF24Sections.Inps => "P",
        TaxF24Sections.Regioni => "R",
        TaxF24Sections.ImuAndLocalTaxes => "L",
        TaxF24Sections.Inail => "I",
        _ => "E",
    };
}
