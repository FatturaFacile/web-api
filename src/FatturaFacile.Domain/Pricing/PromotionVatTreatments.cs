// <copyright file="PromotionVatTreatments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// How the VAT of a free gift is treated.
/// </summary>
public static class PromotionVatTreatments
{
    /// <summary>The VAT of the gift is charged to the customer (rivalsa, art. 18 DPR 633/72).</summary>
    public const string WithRecourse = "WITH_VAT_RECOURSE";

    /// <summary>The VAT of the gift is a cost of the seller.</summary>
    public const string WithoutRecourse = "WITHOUT_VAT_RECOURSE";

    /// <summary>Gets every treatment.</summary>
    public static IReadOnlyList<string> All { get; } = [WithRecourse, WithoutRecourse];
}
