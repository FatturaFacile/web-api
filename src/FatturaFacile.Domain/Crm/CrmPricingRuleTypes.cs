// <copyright file="CrmPricingRuleTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The kinds of a pricing rule.</summary>
public static class CrmPricingRuleTypes
{
    /// <summary>The "volume_discount" value.</summary>
    public const string VolumeDiscount = "volume_discount";

    /// <summary>The "partner_discount" value.</summary>
    public const string PartnerDiscount = "partner_discount";

    /// <summary>The "promotion" value.</summary>
    public const string Promotion = "promotion";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [VolumeDiscount, PartnerDiscount, Promotion];
}
