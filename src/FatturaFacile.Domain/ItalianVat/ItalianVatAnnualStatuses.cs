// <copyright file="ItalianVatAnnualStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The states of an annual VAT reconciliation.
/// </summary>
public static class ItalianVatAnnualStatuses
{
    /// <summary>The year can still be recalculated.</summary>
    public const string Draft = "draft";

    /// <summary>The year is closed.</summary>
    public const string Finalized = "finalized";
}
