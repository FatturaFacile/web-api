// <copyright file="PricingModels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The pricing models of a subscription plan.
/// </summary>
public static class PricingModels
{
    /// <summary>One price per period.</summary>
    public const string FlatFee = "flat_fee";

    /// <summary>The base price times the quantity.</summary>
    public const string PerUnit = "per_unit";

    /// <summary>The name a client may send for <see cref="PerUnit"/>; it is stored as per unit.</summary>
    public const string PerSeat = "per_seat";

    /// <summary>Graduated tiers: each unit at the price of the tier it falls in.</summary>
    public const string Tiered = "tiered";

    /// <summary>Volume tiers: every unit at the price of the tier the whole quantity falls in.</summary>
    public const string Volume = "volume";

    /// <summary>The base price per period plus the consumption billed in arrears.</summary>
    public const string Metered = "metered";

    /// <summary>A base price plus tiered consumption.</summary>
    public const string Hybrid = "hybrid";

    /// <summary>Gets the models a plan accepts.</summary>
    public static IReadOnlyList<string> All { get; } = [FlatFee, PerUnit, PerSeat, Tiered, Volume, Metered, Hybrid];

    /// <summary>Gets whether the model needs a ladder of tiers.</summary>
    /// <param name="model">The model.</param>
    /// <returns>True for the tiered and volume models.</returns>
    public static bool NeedsTiers(string model) => string.Equals(model, Tiered, StringComparison.Ordinal) || string.Equals(model, Volume, StringComparison.Ordinal);

    /// <summary>Gets the stored form of a model (a per seat plan is stored as per unit).</summary>
    /// <param name="model">The model.</param>
    /// <returns>The stored model.</returns>
    public static string Stored(string model) => string.Equals(model, PerSeat, StringComparison.Ordinal) ? PerUnit : model;
}
