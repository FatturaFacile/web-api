// <copyright file="ItalianVatCuTelematicFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Writes the telematic file of the Certificazione Unica: records A, B, C, a D and E pair per certification, H and Z.
/// Amounts are in euro cents, dates ddmmyyyy.
/// </summary>
public static class ItalianVatCuTelematicFile
{
    private static readonly string[] AmountNames = ["gross", "non_taxable", "taxable", "withheld", "contributions"];

    /// <summary>Lists what stops the export: the company data and every certification must validate.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="certifications">The certifications.</param>
    /// <returns>The issues, empty when the file can be produced.</returns>
    public static IReadOnlyList<ItalianVatCuIssue> Preflight(ItalianVatCuSender sender, IReadOnlyList<ItalianVatCuCertification> certifications)
    {
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(certifications);
        List<ItalianVatCuIssue> issues = [];
        if (!ItalianTaxCodes.IsValidTaxCode(sender.TaxCode))
        {
            issues.Add(ItalianVatCuIssue.Of("cu_company_tax_code_invalid"));
        }

        var badPostalCode = sender.PostalCode.Length > 0 && !(sender.PostalCode.Length == 5 && sender.PostalCode.All(char.IsAsciiDigit));
        var badProvince = sender.Province.Length > 0 && !(sender.Province.Length == 2 && sender.Province.All(char.IsAsciiLetter));
        if (badPostalCode || badProvince)
        {
            issues.Add(ItalianVatCuIssue.Of("cu_company_address_invalid"));
        }

        foreach (var certification in certifications)
        {
            Check(certification, issues);
        }

        if (certifications.Count == 0)
        {
            issues.Add(ItalianVatCuIssue.Of("cu_nothing_to_export"));
        }

        return issues;
    }

    /// <summary>Builds the file.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="year">The year.</param>
    /// <param name="certifications">The certifications, in file order.</param>
    /// <param name="createdAt">The creation instant.</param>
    /// <returns>The file.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The file does not validate.</exception>
    public static ItalianVatExportFile Build(ItalianVatCuSender sender, int year, IReadOnlyList<ItalianVatCuCertification> certifications, DateTime createdAt)
    {
        var issues = Preflight(sender, certifications);
        if (issues.Count > 0)
        {
            throw ItalianVatCuRefusals.FileInvalid(issues.Count, issues[0].Code);
        }

        var yearText = Digits(year);
        var date = FormatDate(createdAt);
        var count = Digits(certifications.Count);
        var totals = new decimal[AmountNames.Length];
        var file = new StringBuilder();
        _ = file.Append(Record(
            'A',
            ItalianVatCuRecordLayout.A,
            [("supplier_type", ItalianVatCuRecordLayout.SupplierType), ("tax_code", sender.TaxCode), ("year", yearText), ("certifications", count), ("creation_date", date)],
            ItalianVatCuRecordLayout.SupplyCode + (year % 100).ToString("00", CultureInfo.InvariantCulture)));
        _ = file.Append(Record(
            'B',
            ItalianVatCuRecordLayout.B,
            [
                ("substitute_tax_code", sender.TaxCode), ("progressive", "1"), ("sender_kind", ItalianVatCuRecordLayout.SupplierType),
                ("sender_tax_code", sender.TaxCode), ("denomination", sender.Denomination), ("street", sender.Street),
                ("postal_code", sender.PostalCode), ("city", sender.City), ("province", sender.Province), ("phone", sender.Phone),
                ("email", sender.Email), ("creation_date", date), ("year", yearText), ("certifications", count),
            ]));
        _ = file.Append(Record(
            'C',
            ItalianVatCuRecordLayout.C,
            [("substitute_tax_code", sender.TaxCode), ("progressive", "1"), ("vat_number", SenderVatNumber(sender)), ("denomination", sender.Denomination), ("year", yearText)]));

        for (var index = 0; index < certifications.Count; index++)
        {
            var certification = certifications[index];
            var progressive = Digits(index + 1);
            var recipient = RecipientTaxCode(certification);
            var amounts = Cents(certification);
            for (var i = 0; i < totals.Length; i++)
            {
                totals[i] += amounts[i];
            }

            _ = file.Append(Record(
                'D',
                ItalianVatCuRecordLayout.D,
                [
                    ("substitute_tax_code", sender.TaxCode), ("progressive", progressive), ("recipient_tax_code", recipient),
                    ("recipient_kind", string.Equals(certification.RecipientKind, ItalianVatCuRecipient.Natural, StringComparison.Ordinal) ? "1" : "2"),
                    ("recipient_name", certification.RecipientName), ("reason", certification.ReasonCode), ("year", yearText),
                    ("certificate_date", certification.IssuedAt is { } issued ? FormatDate(issued) : string.Empty), ("payments", Digits(certification.PaymentsCount)),
                ]));
            _ = file.Append(Record(
                'E',
                ItalianVatCuRecordLayout.E,
                [
                    ("substitute_tax_code", sender.TaxCode), ("progressive", progressive), ("recipient_tax_code", recipient),
                    ("reason", certification.ReasonCode), ("year", yearText),
                    .. AmountNames.Select((name, i) => (name, Digits(amounts[i]))),
                ]));
        }

        _ = file.Append(Record(
            'H',
            ItalianVatCuRecordLayout.H,
            [("substitute_tax_code", sender.TaxCode), ("progressive", "1"), ("certifications", count), .. AmountNames.Select((name, i) => (name, Digits(totals[i])))]));
        var controlLength = ItalianVatCuRecordLayout.Z["control_total"].Length;
        var control = Digits(totals[0]).PadLeft(controlLength, '0')[^controlLength..];
        _ = file.Append(Record(
            'Z',
            ItalianVatCuRecordLayout.Z,
            [
                ("a_records", "1"), ("b_records", "1"), ("c_records", "1"), ("d_records", count), ("e_records", count), ("h_records", "1"),
                ("total_records", Digits(5 + (2 * certifications.Count))), ("control_total", control),
            ]));

        return new ItalianVatExportFile(
            string.Create(CultureInfo.InvariantCulture, $"IT{sender.TaxCode}_CU_{year}.txt"),
            "text/plain; charset=US-ASCII",
            Encoding.ASCII.GetBytes(file.ToString()));
    }

    private static void Check(ItalianVatCuCertification certification, List<ItalianVatCuIssue> issues)
    {
        var recipient = certification.RecipientName;
        var found = ItalianVatCuRules.Validate(certification.Content());
        issues.AddRange(found.Select(issue => issue with
        {
            Params = new Dictionary<string, object>(issue.Params, StringComparer.Ordinal) { ["recipient"] = recipient },
        }));

        var taxCode = RecipientTaxCode(certification);
        if (taxCode.Length > 0 && !ItalianTaxCodes.IsValidTaxCode(taxCode) && !found.Any(i => string.Equals(i.Code, "cu_tax_code_invalid", StringComparison.Ordinal)))
        {
            issues.Add(ItalianVatCuIssue.Of("cu_tax_code_invalid", ("tax_code", taxCode), ("recipient", recipient)));
        }

        var amounts = Cents(certification);
        for (var index = 0; index < AmountNames.Length; index++)
        {
            var length = ItalianVatCuRecordLayout.E[AmountNames[index]].Length;
            if (Digits(amounts[index]).Length > length)
            {
                issues.Add(ItalianVatCuIssue.Of("cu_field_too_long", ("field", AmountNames[index]), ("length", length), ("recipient", recipient)));
            }
        }
    }

    private static decimal[] Cents(ItalianVatCuCertification certification) =>
    [
        Cents(certification.GrossAmount),
        Cents(certification.NonTaxableAmount),
        Cents(certification.TaxableAmount),
        Cents(certification.WithheldAmount),
        Cents(certification.ContributionsAmount),
    ];

    private static decimal Cents(decimal amount) => decimal.Truncate(ItalianVatMoney.Round2(Math.Abs(amount)) * 100m);

    private static string Digits(decimal value) => value.ToString("0", CultureInfo.InvariantCulture);

    private static string FormatDate(DateTime date) => date.ToString("ddMMyyyy", CultureInfo.InvariantCulture);

    private static string RecipientTaxCode(ItalianVatCuCertification certification) =>
        ((string.IsNullOrEmpty(certification.RecipientTaxCode) ? certification.RecipientVatNumber : certification.RecipientTaxCode) ?? string.Empty)
            .Trim()
            .ToUpperInvariant();

    private static string SenderVatNumber(ItalianVatCuSender sender)
    {
        var vat = sender.VatNumber.StartsWith("IT", StringComparison.OrdinalIgnoreCase) ? sender.VatNumber[2..] : sender.VatNumber;
        var fallback = sender.TaxCode.Length == 11 && sender.TaxCode.All(char.IsAsciiDigit) ? sender.TaxCode : string.Empty;
        return ItalianTaxCodes.IsValidVatNumber(vat) ? vat : fallback;
    }

    private static string Record(char family, IReadOnlyDictionary<string, ItalianVatCuField> layout, (string Name, string Value)[] values, string? supplyCode = null)
    {
        var buffer = new char[ItalianVatCuRecordLayout.RecordLength - 2];
        Array.Fill(buffer, ' ');
        buffer[0] = family;
        buffer[^1] = ItalianVatCuRecordLayout.EndMarker;
        supplyCode?.CopyTo(0, buffer, ItalianVatCuRecordLayout.SupplyCodePosition - 1, supplyCode.Length);

        foreach (var (name, value) in values)
        {
            var field = layout[name];
            var text = field.Kind switch
            {
                ItalianVatCuFieldKind.Numeric => Numeric(value, field.Length, name),
                ItalianVatCuFieldKind.Date => value.PadRight(field.Length),
                ItalianVatCuFieldKind.Alpha => Alpha(value, field.Length),
                _ => throw new InvalidOperationException("Unknown field kind."),
            };
            text.CopyTo(0, buffer, field.Start - 1, field.Length);
        }

        return new string(buffer) + "\r\n";
    }

    private static string Alpha(string value, int length)
    {
        var clean = ItalianVatCuText.Sanitize(value);
        return (clean.Length > length ? clean[..length] : clean).PadRight(length);
    }

    private static string Numeric(string value, int length, string field)
    {
        var digits = value.TrimStart('0');
        return digits.Length > length || !digits.All(char.IsAsciiDigit)
            ? throw ItalianVatCuRefusals.FileInvalid(1, "cu_field_too_long:" + field)
            : digits.PadLeft(length, '0');
    }
}
