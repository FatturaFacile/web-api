// <copyright file="F24EntratelFileBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>
/// The fixed length flow of the F24 for the Desktop Telematico / Entratel channel (Laravel "F24EntratelFileBuilder"). Every record is
/// 1898 positional characters followed by CR LF: an "A" supplier header, an "M" form record, one "V" record per line and a "Z" trailer.
/// </summary>
public static class F24EntratelFileBuilder
{
    /// <summary>The length of a record, the line end included.</summary>
    public const int RecordLength = 1900;

    private const int DataLength = 1898;
    private const string SupplierCode = "FATTFACILE";
    private const string LayoutVersion = "0100";

    /// <summary>Builds the flow.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="payerIban">The IBAN of the debit account, if any.</param>
    /// <param name="supplier">The supplier header.</param>
    /// <returns>The content of the file.</returns>
    public static string Build(F24Delegation delegation, IReadOnlyList<F24DelegationLine> lines, string? payerIban, F24EntratelSupplier supplier)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(supplier);
        var sorted = lines.OrderBy(l => SectionIndex(l.Section)).ThenBy(l => l.Position).ToList();
        var debit = sorted.Sum(l => l.DebitAmount);
        var credit = sorted.Sum(l => l.CreditAmount);
        var payable = debit - credit;
        var records = new List<string>
        {
            Record(
                "A",
                Text(SupplierCode, 10),
                Text(supplier.FiscalCode, 16),
                Number(supplier.CreatedAt.ToString("yyyyMMdd", CultureInfo.InvariantCulture), 8),
                Number(supplier.CreatedAt.ToString("HHmmss", CultureInfo.InvariantCulture), 6),
                Number(LayoutVersion, 4)),
            FormRecord(delegation, payerIban, sorted.Count, debit, credit),
        };

        records.AddRange(sorted.Select((line, index) => LineRecord(line, index + 1)));
        records.Add(Record(
            "Z",
            Number("1", 6),
            Count(sorted.Count, 6),
            Cents(debit, 15),
            Cents(credit, 15),
            Cents(payable, 15),
            Count(records.Count + 1, 6)));
        return string.Concat(records);
    }

    private static string FormRecord(F24Delegation delegation, string? payerIban, int lineCount, decimal debit, decimal credit)
    {
        var iban = IbanValidator.Normalize(payerIban);
        var italian = ItalianBankCoordinates.IsItalian(iban);
        var payable = debit - credit;
        return Record(
            "M",
            Text(delegation.TaxpayerFiscalCode, 16),
            Text(delegation.TaxpayerName, 60),
            Text(delegation.TaxpayerFirstName, 30),
            Number(delegation.TaxpayerBirthDate?.ToString("ddMMyyyy", CultureInfo.InvariantCulture), 8),
            Text(delegation.TaxpayerBirthPlace, 40),
            Text(delegation.TaxpayerBirthProvince, 2),
            Text(delegation.TaxpayerGender, 1),
            Number(delegation.PaymentDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture), 8),
            Text(iban, 27),
            Text(italian ? iban.Substring(4, 1) : null, 1),
            Text(italian ? iban.Substring(5, 5) : null, 5),
            Text(italian ? iban.Substring(10, 5) : null, 5),
            Text(italian ? iban[15..] : null, 12),
            Cents(debit, 15),
            Cents(credit, 15),
            Cents(payable, 15),
            Count(lineCount, 4),
            payable == 0m ? "S" : "N",
            delegation.HasComplianceVisto ? "S" : "N");
    }

    private static string LineRecord(F24DelegationLine line, int progressive)
    {
        var flags = line.ImuFlags is null ? null : System.Text.Json.JsonSerializer.Deserialize<F24ImuFlags>(line.ImuFlags);
        return Record(
            "V",
            Count(progressive, 4),
            SectionCode(line.Section),
            Text(line.TaxCode, 8),
            Text(line.InstitutionCode, 10),
            Text(line.ReferenceNumber, 17),
            Text(line.Installment, 4),
            Text(line.ReferencePeriod, 6),
            Text(line.ReferencePeriodTo, 6),
            Text(line.ReferenceYear, 4),
            Cents(line.DebitAmount, 15),
            Cents(line.CreditAmount, 15),
            KindCode(line.LineKind),
            Flag(flags?.Ravvedimento),
            Flag(flags?.ChangedProperties),
            Flag(flags?.Advance),
            Flag(flags?.Balance),
            Number(flags?.PropertiesCount?.ToString(CultureInfo.InvariantCulture), 3),
            Cents(flags?.Deduction ?? 0m, 12));
    }

    private static int SectionIndex(string section) => F24Sections.All.TakeWhile(s => !string.Equals(s, section, StringComparison.Ordinal)).Count();

    private static string SectionCode(string section) => section switch
    {
        F24Sections.Erario => "E",
        F24Sections.Inps => "P",
        F24Sections.Regioni => "R",
        F24Sections.Imu => "L",
        _ => "N",
    };

    private static string KindCode(string kind) => kind switch
    {
        F24LineKinds.Compensation => "C",
        F24LineKinds.RavvedimentoInterest => "I",
        F24LineKinds.RavvedimentoPenalty => "P",
        _ => "T",
    };

    private static string Flag(bool? value) => value == true ? "S" : " ";

    private static string Record(string type, params IReadOnlyList<string> fields) => (type + string.Concat(fields)).PadRight(DataLength) + "\r\n";

    private static string Count(int value, int length) => Number(value.ToString(CultureInfo.InvariantCulture), length);

    private static string Cents(decimal amount, int length) =>
        Number(Math.Truncate(Math.Abs(amount) * 100m).ToString("0", CultureInfo.InvariantCulture), length);

    private static string Number(string? value, int length)
    {
        var digits = string.Concat((value ?? string.Empty).Where(char.IsAsciiDigit));
        return (digits.Length > length ? digits[^length..] : digits).PadLeft(length, '0');
    }

    private static string Text(string? value, int length)
    {
        var folded = Fold(value);
        return (folded.Length > length ? folded[..length] : folded).PadRight(length);
    }

    private static string Fold(string? value)
    {
        var upper = (value ?? string.Empty).Trim().ToUpperInvariant()
            .Replace("Æ", "AE", StringComparison.Ordinal)
            .Replace("Œ", "OE", StringComparison.Ordinal)
            .Replace("ß", "SS", StringComparison.Ordinal)
            .Replace("ẞ", "SS", StringComparison.Ordinal)
            .Replace('Ø', 'O')
            .Replace('Ł', 'L');
        var builder = new StringBuilder(upper.Length);
        foreach (var character in upper.Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(character) || " .,'/-".Contains(character, StringComparison.Ordinal))
            {
                _ = builder.Append(character);
            }
        }

        return builder.ToString();
    }
}
