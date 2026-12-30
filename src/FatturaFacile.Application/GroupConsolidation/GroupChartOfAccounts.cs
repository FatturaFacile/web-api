// <copyright file="GroupChartOfAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The group chart of accounts the packages are mapped to; the names are the "CONS.ACC" translation keys of the frontend.</summary>
public static class GroupChartOfAccounts
{
    /// <summary>Gets the accounts, by code.</summary>
    public static IReadOnlyList<GroupChartAccountDto> Accounts { get; } =
    [
        Account("1000", "asset", "cash", "cash", reserved: null),
        Account("1100", "asset", "receivables", "operating", reserved: null),
        Account("1110", "asset", "receivables", "operating", "intercompany"),
        Account("1120", "asset", "receivables", "investing", "intercompany"),
        Account("1200", "asset", "inventory", "operating", reserved: null),
        Account("1210", "asset", "inventory", "operating", "intercompany"),
        Account("1300", "asset", "other_assets", "operating", "deferred_tax"),
        Account("1400", "asset", "fixed_assets", "investing", reserved: null),
        Account("1410", "asset", "fixed_assets", "non_cash", reserved: null),
        Account("1500", "asset", "intangibles", "investing", reserved: null),
        Account("1520", "asset", "intangibles", "investing", "fair_value"),
        Account("1600", "asset", "investments", "investing", "elimination"),
        Account("1610", "asset", "investments", "investing", "equity_method"),
        Account("1700", "asset", "intangibles", "investing", "goodwill"),
        Account("1710", "asset", "intangibles", "non_cash", "goodwill"),
        Account("1800", "asset", "other_assets", "operating", reserved: null),
        Account("2000", "liability", "payables", "operating", reserved: null),
        Account("2010", "liability", "payables", "operating", "intercompany"),
        Account("2020", "liability", "loans", "financing", "intercompany"),
        Account("2100", "liability", "loans", "financing", reserved: null),
        Account("2200", "liability", "tax_liabilities", "operating", "deferred_tax"),
        Account("2300", "liability", "provisions", "operating", reserved: null),
        Account("2400", "liability", "other_liabilities", "operating", reserved: null),
        Account("3000", "equity", "equity", "financing", reserved: null),
        Account("3100", "equity", "equity", "financing", reserved: null),
        Account("3200", "equity", "equity", "financing", reserved: null),
        Account("3300", "equity", "equity", "non_cash", "translation"),
        Account("3400", "equity", "equity", "financing", reserved: null),
        Account("3500", "equity", "equity", "non_cash", "consolidation_reserve"),
        Account("3900", "equity", "nci", "financing", "minority_interest"),
        Account("4000", "revenue", "revenue", cashFlowClass: null, reserved: null),
        Account("4010", "revenue", "revenue", cashFlowClass: null, "intercompany"),
        Account("4100", "revenue", "financial", cashFlowClass: null, reserved: null),
        Account("4110", "revenue", "financial", cashFlowClass: null, "intercompany"),
        Account("4200", "revenue", "financial", cashFlowClass: null, reserved: null),
        Account("4300", "revenue", "financial", cashFlowClass: null, "equity_method"),
        Account("4910", "revenue", "financial", cashFlowClass: null, "consolidation_reserve"),
        Account("4920", "revenue", "revenue", cashFlowClass: null, "intercompany"),
        Account("5000", "expense", "cost_of_sales", cashFlowClass: null, reserved: null),
        Account("5010", "expense", "cost_of_sales", cashFlowClass: null, "intercompany"),
        Account("5100", "expense", "operating_costs", cashFlowClass: null, reserved: null),
        Account("5200", "expense", "operating_costs", cashFlowClass: null, reserved: null),
        Account("5300", "expense", "financial", cashFlowClass: null, reserved: null),
        Account("5310", "expense", "financial", cashFlowClass: null, "intercompany"),
        Account("5400", "expense", "operating_costs", cashFlowClass: null, "goodwill"),
        Account("5410", "expense", "operating_costs", cashFlowClass: null, "goodwill"),
        Account("5500", "expense", "taxes", cashFlowClass: null, reserved: null),
        Account("5510", "expense", "taxes", cashFlowClass: null, "deferred_tax"),
        Account("5900", "expense", "nci_allocation", cashFlowClass: null, "minority_result"),
        Account("6900", "expense", "financial", cashFlowClass: null, "elimination_difference"),
    ];

    private static GroupChartAccountDto Account(string code, string nature, string section, string? cashFlowClass, string? reserved) =>
        new() { Code = code, LabelKey = "CONS.ACC." + code, Nature = nature, Section = section, CashFlowClass = cashFlowClass, Reserved = reserved };
}
