// <copyright file="F24TelematicFileBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>
/// The fixed width (200 characters, CRLF) telematic flow of a delegation (Laravel "F24TelematicFileBuilder"): header "HD", taxpayer "TX",
/// one record per line ("ER", "IN", "RG", "IM", "IL"), totals "TT" and trailer "EF".
/// </summary>
public static class F24TelematicFileBuilder
{
    /// <summary>The length of a record.</summary>
    public const int RecordLength = 200;

    /// <summary>Builds the flow.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="createdAt">The creation moment.</param>
    /// <returns>The content.</returns>
    public static string Build(F24Delegation delegation, IReadOnlyList<F24DelegationLine> lines, DateTime createdAt)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(lines);
        var records = new List<string>
        {
            Record("HD", Text(delegation.Id.ToString("N").ToUpperInvariant(), 8), Number(createdAt.ToString("yyyyMMdd", CultureInfo.InvariantCulture), 8), Number("0100", 4)),
            Record(
                "TX",
                Text(delegation.TaxpayerFiscalCode, 16),
                Text(delegation.TaxpayerName, 60),
                Text(delegation.TaxpayerFirstName, 30),
                Number(Day(delegation.TaxpayerBirthDate), 8),
                Text(delegation.TaxpayerBirthPlace, 40),
                Text(delegation.TaxpayerBirthProvince, 2),
                Text(delegation.TaxpayerGender, 1),
                Number(Day(delegation.PaymentDate), 8)),
        };

        var progressive = 0;
        foreach (var line in lines.OrderBy(l => SectionIndex(l.Section)).ThenBy(l => l.Position))
        {
            progressive++;
            records.Add(Record(
                RecordType(line.Section),
                Number(progressive.ToString(CultureInfo.InvariantCulture), 4),
                Text(line.TaxCode, 8),
                Text(line.InstitutionCode, 10),
                Text(line.ReferenceNumber, 17),
                Text(line.Installment, 4),
                Text(line.ReferencePeriod, 6),
                Text(line.ReferenceYear, 4),
                Cents(line.DebitAmount),
                Cents(line.CreditAmount)));
        }

        var debit = lines.Sum(l => l.DebitAmount);
        var credit = lines.Sum(l => l.CreditAmount);
        records.Add(Record("TT", Cents(debit), Cents(credit), Cents(debit - credit), Number(progressive.ToString(CultureInfo.InvariantCulture), 4)));
        records.Add(Record("EF", Number((records.Count + 1).ToString(CultureInfo.InvariantCulture), 6)));
        return string.Join("\r\n", records) + "\r\n";
    }

    private static int SectionIndex(string section) => F24Sections.All.TakeWhile(s => !string.Equals(s, section, StringComparison.Ordinal)).Count();

    private static string RecordType(string section) => section switch
    {
        F24Sections.Erario => "ER",
        F24Sections.Inps => "IN",
        F24Sections.Regioni => "RG",
        F24Sections.Imu => "IM",
        _ => "IL",
    };

    private static string Record(string type, params string[] fields) => (type + string.Concat(fields)).PadRight(RecordLength);

    private static string Day(DateOnly? date) => date?.ToString("ddMMyyyy", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Cents(decimal amount) => Number(decimal.Truncate(Math.Abs(amount) * 100m).ToString("0", CultureInfo.InvariantCulture), 15);

    private static string Number(string value, int length)
    {
        var digits = new string([.. value.Where(char.IsAsciiDigit)]);
        return digits.Length > length ? digits[^length..] : digits.PadLeft(length, '0');
    }

    private static string Text(string? value, int length)
    {
        var folded = (value ?? string.Empty).Trim().ToUpperInvariant().Normalize(NormalizationForm.FormD);
        var ascii = new string([.. folded.Where(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c) || " .,'/-".Contains(c, StringComparison.Ordinal))]);
        return ascii.Length > length ? ascii[..length] : ascii.PadRight(length);
    }
}
