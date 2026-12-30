// <copyright file="MigrationEntities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The target entity codes.</summary>
public static class MigrationEntities
{
    /// <summary>Ledger accounts.</summary>
    public const string ChartOfAccounts = "ChartOfAccounts";

    /// <summary>Customers.</summary>
    public const string Customers = "Customers";

    /// <summary>Suppliers.</summary>
    public const string Vendors = "Vendors";

    /// <summary>Products.</summary>
    public const string Products = "Products";

    /// <summary>Employees.</summary>
    public const string Employees = "Employees";

    /// <summary>Opening balances, imported as one draft journal.</summary>
    public const string OpeningGlBalances = "OpeningGlBalances";

    /// <summary>Open receivables and payables.</summary>
    public const string OpenArApItems = "OpenArApItems";

    /// <summary>Past invoices, imported as drafts.</summary>
    public const string HistoricalInvoices = "HistoricalInvoices";

    /// <summary>Gets every code, in the order records are written.</summary>
    public static IReadOnlyList<string> All { get; } =
        [ChartOfAccounts, Customers, Vendors, Products, Employees, OpeningGlBalances, OpenArApItems, HistoricalInvoices];
}
