// <copyright file="IntrastatDeclarationChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Checks that a declaration is complete enough to be filed: the header data of the declaration and the fields the customs agency
/// requires for each kind of line.
/// </summary>
public static class IntrastatDeclarationChecker
{
    private const int WithoutTransactions = 1;
    private const int Delegated = 2;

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
            CheckLine(declaration, lines[index], string.Create(CultureInfo.InvariantCulture, $"lines.{index}."), issues);
        }

        return issues;
    }

    /// <summary>Turns the issues of a check into a validation failure, keyed by field.</summary>
    /// <param name="issues">The issues.</param>
    /// <param name="prefix">What goes before every field: empty, or ending with a dot.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException ToException(IReadOnlyList<IntrastatIssue> issues, string prefix = "")
    {
        ArgumentNullException.ThrowIfNull(issues);
        ArgumentNullException.ThrowIfNull(prefix);
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var group in issues.GroupBy(i => prefix + i.Field, StringComparer.Ordinal))
        {
            errors[group.Key] = [.. group.Select(i => i.Message)];
        }

        return new RequestValidationException(errors);
    }

    private static void CheckHeader(IntrastatDeclaration declaration, IReadOnlyList<IntrastatDeclarationLine> lines, List<IntrastatIssue> issues)
    {
        if (string.IsNullOrEmpty(declaration.ObligatedVatNumber))
        {
            issues.Add(new IntrastatIssue("obligated_vat_number", "The obligated vat number field is required."));
        }

        if (declaration.SpecialCaseCode == Delegated && string.IsNullOrEmpty(declaration.DelegateVatNumber))
        {
            issues.Add(new IntrastatIssue("delegate_vat_number", "The delegate vat number field is required for a declaration of a delegate."));
        }

        if (declaration.SpecialCaseCode == WithoutTransactions)
        {
            if (lines.Count > 0)
            {
                issues.Add(new IntrastatIssue("lines", "A declaration without transactions cannot have lines."));
            }
        }
        else if (lines.Count == 0)
        {
            issues.Add(new IntrastatIssue("lines", "The declaration has no lines."));
        }
    }

    private static void CheckLine(IntrastatDeclaration declaration, IntrastatDeclarationLine line, string prefix, List<IntrastatIssue> issues)
    {
        void Require(string field, bool present) => AddRequired(issues, prefix, field, present);
        var goods = line.Section is IntrastatSections.Goods or IntrastatSections.GoodsCorrections;
        var correction = line.Section is IntrastatSections.GoodsCorrections or IntrastatSections.ServicesCorrections;
        var sales = string.Equals(declaration.Flow, IntrastatFlows.Sales, StringComparison.Ordinal);
        if (!IntrastatCountries.IsPartner(line.PartnerCountryCode))
        {
            issues.Add(new IntrastatIssue(prefix + "partner_country_code", "The partner country code must be the code of another member state."));
        }

        Require("partner_vat_number", !(sales || !goods) || !string.IsNullOrEmpty(line.PartnerVatNumber));
        Require("amount_eur", line.AmountEur is > 0 || (line.IsCancellation && line.AmountEur is not null));
        if (goods)
        {
            CheckGoods(declaration, line, sales, Require);
        }
        else
        {
            Require("service_code", !string.IsNullOrEmpty(line.ServiceCode));
            Require("supply_mode", !string.IsNullOrEmpty(line.SupplyMode));
            Require("payment_country_code", !string.IsNullOrEmpty(line.PaymentCountryCode));
            Require("invoice_number", !string.IsNullOrEmpty(line.InvoiceNumber));
            Require("invoice_date", line.InvoiceDate is not null);
        }

        if (correction)
        {
            CheckCorrection(declaration, line, Require);
        }
    }

    private static void CheckGoods(IntrastatDeclaration declaration, IntrastatDeclarationLine line, bool sales, Action<string, bool> require)
    {
        require("cn8_code", !string.IsNullOrEmpty(line.Cn8Code));
        require("transaction_nature_a", !string.IsNullOrEmpty(line.TransactionNatureA));
        require("transaction_nature_b", !string.IsNullOrEmpty(line.TransactionNatureB));
        if (!declaration.IncludesStatisticalData)
        {
            return;
        }

        require("net_mass_kg", line.NetMassKg is not null);
        require("delivery_terms", !string.IsNullOrEmpty(line.DeliveryTerms));
        require("transport_mode", !string.IsNullOrEmpty(line.TransportMode));
        if (sales)
        {
            require("province_code", !string.IsNullOrEmpty(line.ProvinceCode));
        }
        else
        {
            require("origin_country_code", !string.IsNullOrEmpty(line.OriginCountryCode));
        }
    }

    private static void CheckCorrection(IntrastatDeclaration declaration, IntrastatDeclarationLine line, Action<string, bool> require)
    {
        require("sign", line.Sign is "+" or "-");
        require("corrected_year", line.CorrectedYear is not null);
        if (string.Equals(declaration.Periodicity, IntrastatPeriodicities.Quarterly, StringComparison.Ordinal))
        {
            require("corrected_quarter", line.CorrectedQuarter is >= 1);
        }
        else
        {
            require("corrected_month", line.CorrectedMonth is >= 1);
        }
    }

    private static void AddRequired(List<IntrastatIssue> issues, string prefix, string field, bool present)
    {
        if (!present)
        {
            issues.Add(new IntrastatIssue(prefix + field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field is required.")));
        }
    }
}
