// <copyright file="MigrationSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The supported source systems.</summary>
public static class MigrationSources
{
    /// <summary>The archive of electronic invoices.</summary>
    public const string FatturaPaArchive = "FatturaPaXmlZipArchive";

    private static readonly string[] Tabular = ["csv", "txt", "xlsx", "xml", "zip"];

    private static readonly string[] Trade =
        [MigrationEntities.Customers, MigrationEntities.Vendors, MigrationEntities.Products, MigrationEntities.HistoricalInvoices];

    private static readonly string[] Accounting =
    [
        MigrationEntities.ChartOfAccounts, MigrationEntities.Customers, MigrationEntities.Vendors, MigrationEntities.Products,
        MigrationEntities.OpeningGlBalances, MigrationEntities.OpenArApItems,
    ];

    /// <summary>Gets every source.</summary>
    public static IReadOnlyList<MigrationSource> All { get; } =
    [
        new("FattureInCloud", "IT", Tabular, Trade),
        new("DipendentiInCloud", "IT", Tabular, [MigrationEntities.Employees]),
        new("Bexio", "CH", Tabular, Accounting),
        new("Abacus", "CH", Tabular, Accounting),
        new("BananaAccounting", "CH", Tabular, [MigrationEntities.ChartOfAccounts, MigrationEntities.OpeningGlBalances, MigrationEntities.Customers, MigrationEntities.Vendors]),
        new("DaneaEasyfatt", "IT", Tabular, Trade),
        new("TeamSystem", "IT", Tabular, Trade),
        new("Zucchetti", "IT", Tabular, Trade),
        new("Odoo", "CROSS_BORDER", Tabular, Trade),
        new(FatturaPaArchive, "IT", ["zip", "xml"], Trade),
        new("GenericCsvXlsx", "CROSS_BORDER", Tabular, Trade),
    ];

    /// <summary>Finds a source.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The source, or null.</returns>
    public static MigrationSource? Find(string? code) => All.FirstOrDefault(s => string.Equals(s.Code, code, StringComparison.Ordinal));
}
