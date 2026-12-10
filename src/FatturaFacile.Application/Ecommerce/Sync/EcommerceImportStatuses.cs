// <copyright file="EcommerceImportStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// The outcomes of importing one shop order.
/// </summary>
public static class EcommerceImportStatuses
{
    /// <summary>A new sales order was created.</summary>
    public const string Imported = "imported";

    /// <summary>The status of an order that was imported before changed.</summary>
    public const string Updated = "updated";

    /// <summary>The order was imported before and nothing changed.</summary>
    public const string Duplicate = "duplicate";
}
