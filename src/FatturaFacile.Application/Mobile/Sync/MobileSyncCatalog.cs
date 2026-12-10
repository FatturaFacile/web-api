// <copyright file="MobileSyncCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// The entities the offline delta sync exposes (Laravel "mobile.sync_entities"). The reference data and the own records of the
/// employee are open to every member; the others need read access to the module that owns them.
/// </summary>
public static class MobileSyncCatalog
{
    /// <summary>The employee shifts.</summary>
    public const string EmployeeShifts = "employee_shifts";

    /// <summary>The work sites.</summary>
    public const string WorkSites = "work_sites";

    /// <summary>The documents of the employee drawer.</summary>
    public const string PayslipDocuments = "payslip_documents";

    /// <summary>The contacts.</summary>
    public const string Contacts = "contacts";

    /// <summary>The warehouses.</summary>
    public const string Warehouses = "warehouses";

    /// <summary>Gets the entities, in the order the app announces them.</summary>
    public static IReadOnlyList<MobileSyncEntry> All { get; } =
    [
        new("products", Module: null),
        new(Warehouses, Module: null),
        new(Contacts, "crm"),
        new("work_orders", "workshop"),
        new("appointments", "crm"),
        new("expenses", "hr"),
        new("time_entries", Module: null),
        new(WorkSites, Module: null),
        new(EmployeeShifts, Module: null),
        new(PayslipDocuments, Module: null),
    ];

    /// <summary>Finds an entity by its name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The entity, or <see langword="null"/> when the sync does not offer it.</returns>
    public static MobileSyncEntry? Find(string? name) => All.FirstOrDefault(e => string.Equals(e.Name, name, StringComparison.Ordinal));
}
