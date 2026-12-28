// <copyright file="FiscalComplianceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The rules of Italy (departments, lottery code, reference of a reversal) and Switzerland (MWST rates, UID, cash rounding).</summary>
public static partial class FiscalComplianceRules
{
    private static readonly decimal[] SwissRates = [8.1m, 2.6m, 3.8m, 0m];

    [GeneratedRegex("^[A-Z0-9]{8}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LotteryPattern { get; }

    [GeneratedRegex(@"^([A-Z0-9]{16}|\d{11})$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TaxIdPattern { get; }

    /// <summary>Checks a draft against the rules of the country of the device.</summary>
    /// <param name="draft">The draft.</param>
    /// <param name="device">The device.</param>
    /// <returns>The prepared receipt.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A rule is broken.</exception>
    public static PreparedReceipt Prepare(ReceiptDraft draft, FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(device);
        if (!FiscalDriverProtocols.CountriesOf(device.DriverProtocol).Contains(device.CountryCode, StringComparer.Ordinal))
        {
            throw FiscalRule.Broken("driver_protocol", "driver_country_mismatch", "The driver cannot be used for this country.", ("driver", device.DriverProtocol), ("country", device.CountryCode));
        }

        CheckLines(draft.Lines);
        return string.Equals(device.CountryCode, "CH", StringComparison.Ordinal) ? Swiss(draft, device) : Italian(draft, device);
    }

    private static void CheckLines(IReadOnlyList<ReceiptLine> rows)
    {
        if (rows.Count == 0)
        {
            throw FiscalRule.Broken("lines", "no_lines", "The receipt has no lines.");
        }

        if (rows.Any(l => l.Quantity <= 0m || l.UnitPrice < 0m || string.IsNullOrWhiteSpace(l.Description)))
        {
            throw FiscalRule.Broken("lines", "line_invalid", "A line needs a description, a quantity above zero and a price of zero or more.");
        }
    }

    private static decimal Total(IReadOnlyList<ReceiptLine> lines)
    {
        var total = lines.Sum(l => l.Gross());
        return total > 0m ? total : throw FiscalRule.Broken("lines", "total_not_positive", "The total of the receipt must be above zero.");
    }

    private static List<VatBreakdownRow> Breakdown(IReadOnlyList<ReceiptLine> lines, Func<ReceiptLine, string?> natureOf, Func<ReceiptLine, int?> departmentOf) =>
    [
        .. lines.GroupBy(l => (l.TaxRate, Nature: natureOf(l)))
            .Select(g => new VatBreakdownRow(g.Key.TaxRate, g.Key.Nature, departmentOf(g.First()), g.Sum(l => l.Net()), g.Sum(l => l.Tax()), g.Sum(l => l.Gross())))
            .OrderByDescending(r => r.Rate)
            .ThenBy(r => r.Nature, StringComparer.Ordinal),
    ];

    private static PreparedReceipt Italian(ReceiptDraft draft, FiscalPrinterDevice device)
    {
        var custom = device.VatDepartmentMappingJson is { } json ? JsonSerializer.Deserialize<Dictionary<string, int>>(json) : null;
        var mapping = ItalianVatDepartments.Mapping(custom);
        List<int> departments = [.. draft.Lines.Select(l => ItalianVatDepartments.DepartmentOf(l, mapping))];
        var total = Total(draft.Lines);
        var (cash, electronic) = TenderSplitter.Split(total, draft.CashAmount, draft.ElectronicAmount);
        var breakdown = Breakdown(draft.Lines, ItalianVatDepartments.NatureOf, l => ItalianVatDepartments.DepartmentOf(l, mapping));
        return new PreparedReceipt(draft, "IT", total, cash, electronic, breakdown)
        {
            LineDepartments = departments,
            LotteryCode = Lottery(draft, electronic),
            CustomerTaxId = CustomerTaxId(draft.CustomerTaxId),
            OriginalReferenceText = ItalianReference(draft),
        };
    }

    private static PreparedReceipt Swiss(ReceiptDraft draft, FiscalPrinterDevice device)
    {
        if (draft.Lines.FirstOrDefault(l => !SwissRates.Contains(l.TaxRate)) is { } wrong)
        {
            throw FiscalRule.Broken("lines", "swiss_vat_rate_invalid", "The MWST rate is not valid: use 8.1, 2.6, 3.8 or 0.", ("rate", wrong.TaxRate));
        }

        if (!string.IsNullOrEmpty(draft.LotteryCode))
        {
            throw FiscalRule.Broken("lottery_code", "lottery_not_applicable", "The lottery code does not apply to Swiss receipts.");
        }

        var uid = SwissUidMwst.Normalize(device.UidMwst)
            ?? throw FiscalRule.Broken("uid_mwst", "uid_mwst_invalid", "A valid UID-MWST is required on Swiss receipts.");
        var total = Total(draft.Lines);
        var (cash, electronic) = TenderSplitter.Split(total, draft.CashAmount, draft.ElectronicAmount);
        var rounded = SwissCashRounding.Round(cash);
        var reference = draft.Original is { ReceiptNumber: { } number } original && !string.Equals(draft.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal)
            ? string.Create(CultureInfo.InvariantCulture, $"REF {number} {original.EmissionDate:yyyy-MM-dd}")
            : null;
        return new PreparedReceipt(draft, "CH", total, rounded, electronic, Breakdown(draft.Lines, _ => null, _ => null))
        {
            CashRoundingDelta = rounded - cash,
            UidMwst = uid,
            OriginalReferenceText = reference,
        };
    }

    private static string? Lottery(ReceiptDraft draft, decimal electronic)
    {
        if (string.IsNullOrEmpty(draft.LotteryCode))
        {
            return null;
        }

        if (!string.Equals(draft.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal))
        {
            throw FiscalRule.Broken("lottery_code", "lottery_not_on_reversal", "The lottery code cannot be used on a void or a return.");
        }

        CheckLotteryFormat(draft.LotteryCode);
        return electronic > 0m
            ? draft.LotteryCode
            : throw FiscalRule.Broken("lottery_code", "lottery_requires_electronic", "The lottery code needs an electronic payment on the receipt.");
    }

    private static void CheckLotteryFormat(string code)
    {
        if (!LotteryPattern.IsMatch(code))
        {
            throw FiscalRule.Broken("lottery_code", "lottery_invalid", "The lottery code must be exactly 8 upper case letters or digits.");
        }
    }

    private static string? CustomerTaxId(string? taxId)
    {
        if (string.IsNullOrWhiteSpace(taxId))
        {
            return null;
        }

        var compact = string.Concat(taxId.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
        return TaxIdPattern.IsMatch(compact)
            ? compact
            : throw FiscalRule.Broken("customer_tax_id", "customer_tax_id_invalid", "The customer tax code must be a Codice Fiscale or a Partita IVA.");
    }

    private static string? ItalianReference(ReceiptDraft draft) =>
        string.Equals(draft.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal) ? null : ReversalReference(draft);

    private static string ReversalReference(ReceiptDraft draft)
    {
        if (draft.Original is not { MatricolaRt: { Length: > 0 } serial, EmissionDate: { } date, ZClosureNumber: { } closure, ReceiptNumber: { } number })
        {
            throw FiscalRule.Broken("original_emission_id", "reference_incomplete", "The original receipt has no RT serial number, date, Z closure or receipt number yet.");
        }

        var keyword = string.Equals(draft.DocumentType, FiscalDocumentTypes.VoidReceipt, StringComparison.Ordinal) ? "VOID" : "REFUND";
        return string.Create(CultureInfo.InvariantCulture, $"{keyword} {closure:0000} {number:0000} {date:ddMMyyyy} {serial}");
    }
}
