// <copyright file="DataExportDatasets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DataExport;

/// <summary>What can be exported.</summary>
public static class DataExportDatasets
{
    /// <summary>Issued invoices.</summary>
    public const string Invoices = "invoices";

    /// <summary>Received invoices.</summary>
    public const string Purchases = "purchases";

    /// <summary>Collections received on invoices.</summary>
    public const string Payments = "payments";

    /// <summary>Contacts.</summary>
    public const string Contacts = "contacts";

    /// <summary>The FatturaPA files of a period.</summary>
    public const string AccountantArchive = "accountant_archive";

    /// <summary>Gets the datasets read as rows.</summary>
    public static IReadOnlyList<string> Tables { get; } = [Invoices, Purchases, Payments, Contacts];

    /// <summary>Gets every dataset.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoices, Purchases, Payments, Contacts, AccountantArchive];
}
