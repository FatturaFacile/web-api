// <copyright file="NotesPlaceholders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The values that fill the narrative texts.</summary>
public static class NotesPlaceholders
{
    /// <summary>Gets the values.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="bundle">The statements.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The values by placeholder name.</returns>
    public static IReadOnlyDictionary<string, string> Build(StatutoryDossier dossier, StatementBundle bundle, FiscalYear year, Tenant? tenant)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(year);
        var swiss = string.Equals(StatutoryStandards.For(bundle.Standard).Jurisdiction, "CH", StringComparison.Ordinal);
        var income = bundle.Quadrature.IncomeStatementTotals;
        var balance = bundle.Quadrature.BalanceSheetTotals;
        var prefix = bundle.Codes.IsProfit[..^"profit".Length];
        var revenue = income.Of(swiss ? prefix + "rev" : "it.is.a.1");
        var operating = income.Of(swiss ? prefix + "ebit" : "it.is.diff");
        var depreciation = income.Of(swiss ? "ch.is.tc.depr" : "it.is.b.10");
        var format = new NumberFormatInfo { NumberDecimalSeparator = ".", NumberGroupSeparator = "'" };
        string Amount(decimal value) => value.ToString(bundle.Scale == 0 ? "#,##0" : "#,##0.00", format);
        var reference = StatutoryStandards.LegalReference(bundle.Standard);
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["company_name"] = tenant?.LegalName ?? tenant?.Name ?? string.Empty,
            ["fiscal_year"] = year.YearCode,
            ["net_result"] = Amount(income.Of(bundle.Codes.IsProfit)),
            ["currency"] = dossier.Currency,
            ["standard"] = reference,
            ["legal_reference"] = reference,
            ["revenue"] = Amount(revenue),
            ["ebitda"] = Amount(operating + depreciation),
            ["total_assets"] = Amount(balance.Of(bundle.Codes.BsAssets)),
            ["equity"] = Amount(balance.Of(swiss ? "ch.bs.equity" : "it.bs.pn")),
        };
    }
}
