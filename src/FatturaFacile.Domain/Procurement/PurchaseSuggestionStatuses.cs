// <copyright file="PurchaseSuggestionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The statuses of a purchase suggestion (the column is free text in Laravel; these are the values the module writes).
/// </summary>
public static class PurchaseSuggestionStatuses
{
    /// <summary>
    /// A suggestion that still waits for a decision.
    /// </summary>
    public const string Open = "open";

    /// <summary>
    /// A suggestion that was ordered.
    /// </summary>
    public const string Converted = "converted";

    /// <summary>
    /// A suggestion that a buyer discarded.
    /// </summary>
    public const string Dismissed = "dismissed";
}
