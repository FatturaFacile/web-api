// <copyright file="IntrastatDeclarationValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Checks a list against the instructions of the INTRA models (Allegato XI and XII of the ADM determination 493869/RU) before it
/// is validated, exported or transmitted: mandatory columns per section and periodicity, code lists and VAT code lengths.
/// </summary>
public static class IntrastatDeclarationValidator
{
    private const int MaxRows = 99_999;
    private const long MaxAmount = 9_999_999_999_999;

    private static readonly string[] StatisticalColumns =
        ["transaction_nature_b", "net_mass_kg", "supplementary_units", "statistical_value_eur", "delivery_terms", "transport_mode", "goods_country_code", "origin_country_code", "province_code"];

    /// <summary>Checks a declaration and its lines.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">The lines, in the order they are listed.</param>
    /// <returns>What is wrong; empty when the declaration can be filed.</returns>
    public static IReadOnlyList<IntrastatIssue> Check(IntrastatDeclaration declaration, IReadOnlyList<IntrastatDeclarationLine> lines)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        var issues = new List<IntrastatIssue>();
        CheckHeader(declaration, lines, issues);
        for (var index = 0; index < lines.Count; index++)
        {
            var row = new Row(lines[index], string.Create(CultureInfo.InvariantCulture, $"lines.{index}."), issues);
            switch (lines[index].Section)
            {
                case IntrastatSections.Goods:
                    CheckGoods(declaration, row);
                    break;
                case IntrastatSections.GoodsCorrections:
                    CheckGoodsCorrection(declaration, row);
                    break;
                case IntrastatSections.Services:
                    CheckServices(declaration, row);
                    break;
                case IntrastatSections.ServicesCorrections:
                    CheckServicesCorrection(declaration, row);
                    break;
                default:
                    row.Fail("section", "Unknown section.");
                    break;
            }
        }

        return issues;
    }

    /// <summary>Turns the issues of a check into a validation failure, keyed by field.</summary>
    /// <param name="issues">The issues.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException ToException(IReadOnlyList<IntrastatIssue> issues)
    {
        ArgumentNullException.ThrowIfNull(issues);
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var group in issues.GroupBy(i => i.Field, StringComparer.Ordinal))
        {
            errors[group.Key] = [.. group.Select(i => i.Message)];
        }

        return new RequestValidationException(errors);
    }

    private static bool IsSales(IntrastatDeclaration declaration) => string.Equals(declaration.Flow, IntrastatFlows.Sales, StringComparison.Ordinal);

    private static bool IsMonthly(IntrastatDeclaration declaration) => string.Equals(declaration.Periodicity, IntrastatPeriodicities.Monthly, StringComparison.Ordinal);

    private static bool Matches(Regex expected, string? value) => value is not null && expected.IsMatch(value);

    private static void CheckHeader(IntrastatDeclaration declaration, IReadOnlyList<IntrastatDeclarationLine> lines, List<IntrastatIssue> issues)
    {
        void Fail(string field, string message) => issues.Add(new IntrastatIssue(field, message));

        if (!Matches(IntrastatPatterns.ItalianVatNumber, declaration.ObligatedVatNumber))
        {
            Fail("obligated_vat_number", "The VAT number of the obliged party must have 11 digits.");
        }

        if (declaration.DelegateVatNumber is not null && !Matches(IntrastatPatterns.ItalianVatNumber, declaration.DelegateVatNumber))
        {
            Fail("delegate_vat_number", "The VAT number of the delegate must have 11 digits.");
        }

        if (declaration.Year < IntrastatRules.FirstSupportedYear)
        {
            Fail("year", "Only periods from 2022 are supported.");
        }

        if (!IsSales(declaration) && !IsMonthly(declaration))
        {
            Fail("periodicity", "The quarterly INTRA-2 lists are abolished from 2022: purchases are filed monthly.");
        }

        if (declaration.Period < 1 || declaration.Period > IntrastatPeriodicities.MaxPeriod(declaration.Periodicity))
        {
            Fail("period", "The period is out of range for the periodicity.");
        }

        if (!IntrastatCodes.IsContentCode(declaration.ContentCode) || (IsMonthly(declaration) && declaration.ContentCode != 0))
        {
            Fail("content_code", "Codes 8 and 9 are only for quarterly lists after a change of periodicity; use 0 otherwise.");
        }

        if (!IntrastatCodes.IsSpecialCaseCode(declaration.SpecialCaseCode))
        {
            Fail("special_case_code", "Allowed values: 0, 7, 8, 9.");
        }

        if (declaration.ReferenceNumber is < 1 or > IntrastatRules.MaxReferenceNumber)
        {
            Fail("reference_number", "The reference number has at most 6 digits.");
        }

        if (lines.Count == 0)
        {
            Fail("lines", "A list has at least one detail row.");
        }

        if (lines.GroupBy(l => l.Section).Any(g => g.Skip(MaxRows).Any()))
        {
            Fail("lines", "A section has more than 99999 rows.");
        }
    }

    private static void CheckGoods(IntrastatDeclaration declaration, Row row)
    {
        var line = row.Line;
        var sales = IsSales(declaration);
        var statistical = IntrastatRules.RequiresStatisticalData(declaration.Flow, declaration.Periodicity, declaration.IncludesStatisticalData, declaration.HasAnnualFlowsAbove20Million);
        var extended = declaration.HasAnnualFlowsAbove20Million && statistical;

        CheckPartner(row, required: sales, services: false, vatRequired: sales);
        RequireAmount(row, line.StatisticalValueEur is null);

        if (IntrastatCodes.IsTriangularNature(line.TransactionNatureA))
        {
            if (!sales)
            {
                row.Fail("transaction_nature_a", "Triangular operations are not reported in INTRA-2 bis.");
            }

            row.MustBeEmpty(StatisticalColumns, "A triangular operation carries the fiscal data only.");
            return;
        }

        CheckNatureA(row, statistical, allowTriangular: false);
        CheckCn8(row, statistical);

        if (!statistical)
        {
            var reason = IsMonthly(declaration)
                ? "The list is declared without statistical data: set includes_statistical_data or clear the column."
                : "The quarterly INTRA-1 bis carries columns 1 to 7 only.";
            row.MustBeEmpty(StatisticalColumns, reason);
            return;
        }

        CheckNatureB(row, extended);
        if (line.NetMassKg is null && (extended || line.SupplementaryUnits is null))
        {
            row.Fail("net_mass_kg", "The net mass in kg is missing.");
        }

        if (extended && line.StatisticalValueEur is null)
        {
            row.Fail("statistical_value_eur", "The statistical value is required from parties above 20 million euro of annual flows.");
        }

        CheckCode(row, "delivery_terms", line.DeliveryTerms, IntrastatCodes.DeliveryTermGroups.Keys, extended);
        CheckCode(row, "transport_mode", line.TransportMode, IntrastatCodes.TransportModes.Keys, extended);
        if (!IntrastatCountries.IsPartner(line.GoodsCountryCode))
        {
            row.Fail("goods_country_code", "The country of destination or provenance must be a member state code of Tabella A other than IT.");
        }

        CheckCountryFormat(row, "origin_country_code", line.OriginCountryCode, required: true);
        CheckCountryFormat(row, "province_code", line.ProvinceCode, required: true);
    }

    private static void CheckGoodsCorrection(IntrastatDeclaration declaration, Row row)
    {
        var line = row.Line;
        var sales = IsSales(declaration);
        var month = line.CorrectedMonth ?? 0;
        var quarter = line.CorrectedQuarter ?? 0;

        if (line.CorrectedYear is not { } year || year < 2000 || year > declaration.Year)
        {
            row.Fail("corrected_year", "The year of the corrected list is missing or invalid.");
        }

        if (sales)
        {
            if (!((month is >= 1 and <= 12 && quarter == 0) || (quarter is >= 1 and <= 4 && month == 0)))
            {
                row.Fail("corrected_month", "Give either the month (1-12) or the quarter (1-4) of the corrected list, and zero in the other.");
            }
        }
        else if (month is < 1 or > 12 || quarter != 0)
        {
            row.Fail("corrected_month", "Give the month (1-12) of the corrected list; quarters are only for periods up to 2021.");
        }

        CheckPartner(row, required: sales, services: false, vatRequired: sales);
        CheckCode(row, "sign", line.Sign, ["+", "-"], required: true);
        RequireAmount(row, required: true);

        var detailed = month > 0 || !sales;
        if (line.TransactionNatureA is not null || detailed)
        {
            CheckNatureA(row, detailed, allowTriangular: sales);
        }

        CheckCn8(row, detailed);
        if (line.StatisticalValueEur is not null && !IsMonthly(declaration))
        {
            row.Fail("statistical_value_eur", "The quarterly INTRA-1 ter has no statistical value.");
        }

        row.MustBeEmpty(
            ["transaction_nature_b", "net_mass_kg", "supplementary_units", "delivery_terms", "transport_mode", "goods_country_code", "origin_country_code", "province_code", "service_code"],
            "Not a column of the correction section.");
    }

    private static void CheckServices(IntrastatDeclaration declaration, Row row)
    {
        var sales = IsSales(declaration);
        CheckPartner(row, required: true, services: true, vatRequired: sales);
        RequireAmount(row, required: true);
        CheckServiceDetails(row);
        CheckCountryFormat(row, "payment_country_code", row.Line.PaymentCountryCode, sales);
    }

    private static void CheckServicesCorrection(IntrastatDeclaration declaration, Row row)
    {
        var line = row.Line;
        if (!Matches(IntrastatPatterns.UpToSixDigits, line.CorrectedCustomsSection))
        {
            row.Fail("corrected_customs_section", "The customs section of the corrected list (up to 6 digits) is missing.");
        }

        if (line.CorrectedProtocolYear is null or < 2000)
        {
            row.Fail("corrected_protocol_year", "The year of the protocol of the corrected list is missing.");
        }

        if (!Matches(IntrastatPatterns.UpToSixDigits, line.CorrectedProtocolNumber))
        {
            row.Fail("corrected_protocol_number", "The protocol of the corrected list (up to 6 digits, without the CIN check character) is missing.");
        }

        if (line.CorrectedLineNumber is null or < 1 or > MaxRows)
        {
            row.Fail("corrected_line_number", "The row number of section 3 to correct is missing.");
        }

        if (line.IsCancellation)
        {
            row.MustBeEmpty(
                ["partner_country_code", "partner_vat_number", "amount_eur", "amount_currency", "invoice_number", "invoice_date", "service_code", "supply_mode", "payment_method", "payment_country_code"],
                "A cancellation leaves every other column empty.");
            return;
        }

        CheckServices(declaration, row);
    }

    private static void CheckServiceDetails(Row row)
    {
        var line = row.Line;
        if (!Matches(IntrastatPatterns.ServiceCode, line.ServiceCode))
        {
            row.Fail("service_code", "The CPA service code (6 digits) is missing or invalid.");
        }

        if (line.InvoiceNumber is { } number && (number.Length > 15 || !IntrastatPatterns.InvoiceNumber.IsMatch(number)))
        {
            row.Fail("invoice_number", "The invoice number has at most 15 ASCII characters.");
        }

        CheckCode(row, "supply_mode", line.SupplyMode, IntrastatCodes.SupplyModes.Keys, required: false);
        CheckCode(row, "payment_method", line.PaymentMethod, IntrastatCodes.PaymentMethods.Keys, required: false);
        row.MustBeEmpty(["transaction_nature_a", "cn8_code", .. StatisticalColumns], "Not a column of the services sections.");
    }

    private static void CheckPartner(Row row, bool required, bool services, bool vatRequired)
    {
        var country = row.Line.PartnerCountryCode;
        var known = false;
        if (country is null)
        {
            if (required)
            {
                row.Fail("partner_country_code", "The member state of the partner is missing.");
            }
        }
        else if (!IntrastatCountries.IsPartner(country))
        {
            row.Fail("partner_country_code", "Not a member state code of Tabella A (Greece is EL).");
        }
        else if (services && string.Equals(country, IntrastatCountries.NorthernIreland, StringComparison.Ordinal))
        {
            row.Fail("partner_country_code", "Services with Northern Ireland (XI) are not reported.");
        }
        else
        {
            known = true;
        }

        var vat = row.Line.PartnerVatNumber;
        if (vat is null)
        {
            if (vatRequired)
            {
                row.Fail("partner_vat_number", "The VAT code of the partner is missing.");
            }
        }
        else if (known && !IntrastatCountries.IsValidVatCode(country!, vat))
        {
            var lengths = string.Join(" or ", IntrastatCountries.VatLengths[country!]);
            row.Fail("partner_vat_number", $"The VAT code of {country} has {lengths} characters, without the country code.");
        }
    }

    private static void RequireAmount(Row row, bool required)
    {
        if (row.Line.AmountEur is null)
        {
            if (required)
            {
                row.Fail("amount_eur", "The amount in euro is missing.");
            }
        }
        else if (row.Line.AmountEur > MaxAmount)
        {
            row.Fail("amount_eur", "The amount has more than 13 digits.");
        }
    }

    private static void CheckNatureA(Row row, bool required, bool allowTriangular)
    {
        var nature = row.Line.TransactionNatureA;
        if (nature is null)
        {
            if (required)
            {
                row.Fail("transaction_nature_a", "The nature of the transaction (column A) is missing.");
            }
        }
        else if (!IntrastatCodes.TransactionNatures.ContainsKey(nature) && !(allowTriangular && IntrastatCodes.IsTriangularNature(nature)))
        {
            row.Fail("transaction_nature_a", "Not a code of Tabella B, column A.");
        }
    }

    private static void CheckNatureB(Row row, bool required)
    {
        var natureB = row.Line.TransactionNatureB;
        if (natureB is null)
        {
            if (required)
            {
                row.Fail("transaction_nature_b", "The nature of the transaction (column B) is required from parties above 20 million euro of annual flows.");
            }

            return;
        }

        var natureA = row.Line.TransactionNatureA ?? string.Empty;
        if (!IntrastatCodes.TransactionNatureColumnB.TryGetValue(natureA, out var allowed) || !allowed.Contains(natureB, StringComparer.Ordinal))
        {
            row.Fail("transaction_nature_b", "Not a code of Tabella B, column B, for the given column A.");
        }
        else if (IntrastatCodes.NotReportedTransactionNatures.Contains(natureA + natureB, StringComparer.Ordinal))
        {
            row.Fail("transaction_nature_b", "Nature 12 (direct trade with private consumers) is not reported in the INTRA lists.");
        }
    }

    private static void CheckCn8(Row row, bool required)
    {
        if (row.Line.Cn8Code is null)
        {
            if (required)
            {
                row.Fail("cn8_code", "The combined nomenclature code (CN8) is missing.");
            }
        }
        else if (!IntrastatPatterns.Cn8.IsMatch(row.Line.Cn8Code))
        {
            row.Fail("cn8_code", "The combined nomenclature code has 8 digits.");
        }
    }

    private static void CheckCode(Row row, string field, string? value, IEnumerable<string> allowed, bool required)
    {
        if (value is null)
        {
            if (required)
            {
                row.Fail(field, $"The {field.Replace('_', ' ')} field is required.");
            }
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            row.Fail(field, $"The {field.Replace('_', ' ')} must be one of: {string.Join(", ", allowed)}.");
        }
    }

    private static void CheckCountryFormat(Row row, string field, string? value, bool required)
    {
        if (value is null)
        {
            if (required)
            {
                row.Fail(field, $"The {field.Replace('_', ' ')} field is required.");
            }
        }
        else if (!IntrastatPatterns.TwoLetters.IsMatch(value))
        {
            row.Fail(field, $"The {field.Replace('_', ' ')} is a two-letter code.");
        }
    }

    private sealed record Row(IntrastatDeclarationLine Line, string Prefix, List<IntrastatIssue> Issues)
    {
        public void Fail(string field, string message) => Issues.Add(new IntrastatIssue(Prefix + field, message));

        public void MustBeEmpty(IEnumerable<string> fields, string message)
        {
            foreach (var field in fields)
            {
                if (ValueOf(field) is not null)
                {
                    Fail(field, message);
                }
            }
        }

        private object? ValueOf(string field) => field switch
        {
            "partner_country_code" => Line.PartnerCountryCode,
            "partner_vat_number" => Line.PartnerVatNumber,
            "amount_eur" => Line.AmountEur,
            "amount_currency" => Line.AmountCurrency,
            "transaction_nature_a" => Line.TransactionNatureA,
            "transaction_nature_b" => Line.TransactionNatureB,
            "cn8_code" => Line.Cn8Code,
            "net_mass_kg" => Line.NetMassKg,
            "supplementary_units" => Line.SupplementaryUnits,
            "statistical_value_eur" => Line.StatisticalValueEur,
            "delivery_terms" => Line.DeliveryTerms,
            "transport_mode" => Line.TransportMode,
            "goods_country_code" => Line.GoodsCountryCode,
            "origin_country_code" => Line.OriginCountryCode,
            "province_code" => Line.ProvinceCode,
            "invoice_number" => Line.InvoiceNumber,
            "invoice_date" => Line.InvoiceDate,
            "service_code" => Line.ServiceCode,
            "supply_mode" => Line.SupplyMode,
            "payment_method" => Line.PaymentMethod,
            "payment_country_code" => Line.PaymentCountryCode,
            _ => null,
        };
    }
}
