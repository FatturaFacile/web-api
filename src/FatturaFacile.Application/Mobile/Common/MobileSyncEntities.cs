// <copyright file="MobileSyncEntities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The entities the offline delta sync exposes (Laravel "mobile.sync_entities"); the bootstrap payload announces them.
/// </summary>
public static class MobileSyncEntities
{
    /// <summary>Gets the names of the entities of the offline sync.</summary>
    public static IReadOnlyList<string> Names { get; } =
    [
        "products", "warehouses", "contacts", "work_orders", "appointments", "expenses", "time_entries", "work_sites",
        "employee_shifts", "payslip_documents",
    ];
}
