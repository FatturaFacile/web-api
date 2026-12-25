// <copyright file="CustomsImportBillStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The states of an import customs bill.</summary>
public static class CustomsImportBillStatuses
{
    /// <summary>Recorded, not in the ledger.</summary>
    public const string Draft = "draft";

    /// <summary>In the ledger.</summary>
    public const string Posted = "posted";
}
