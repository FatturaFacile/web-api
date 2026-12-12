// <copyright file="RmaEngineDispositions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// What happens to the physical goods once the warehouse has inspected them (Laravel enum "InspectionDisposition").
/// </summary>
public static class RmaEngineDispositions
{
    /// <summary>The goods go back to a sellable location.</summary>
    public const string RestockSellable = "restock_sellable";

    /// <summary>The goods go to the quarantine and repair bay.</summary>
    public const string QuarantineRepair = "quarantine_repair";

    /// <summary>The goods are written off.</summary>
    public const string ScrapWriteOff = "scrap_write_off";

    /// <summary>The goods belong to the supplier and are returned to it.</summary>
    public const string ReturnToSupplier = "return_to_supplier";

    /// <summary>The maximum length of a disposition.</summary>
    public const int MaxLength = 30;

    /// <summary>Gets every disposition.</summary>
    public static IReadOnlyList<string> All { get; } = [RestockSellable, QuarantineRepair, ScrapWriteOff, ReturnToSupplier];
}
