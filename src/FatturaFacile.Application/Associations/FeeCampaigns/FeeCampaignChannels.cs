// <copyright file="FeeCampaignChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The payment channels of an annual membership fee.</summary>
public static class FeeCampaignChannels
{
    /// <summary>Swiss QR-bill.</summary>
    public const string SwissQrBill = "swiss_qr_bill";

    /// <summary>SEPA direct debit.</summary>
    public const string SepaSdd = "sepa_sdd";

    /// <summary>Document issued on payment (never sent to SDI).</summary>
    public const string FatturaPa = "fattura_pa";

    /// <summary>Online payment link.</summary>
    public const string Stripe = "stripe";

    /// <summary>Payment at the office or by transfer.</summary>
    public const string Manual = "manual";

    /// <summary>Every channel.</summary>
    public static readonly IReadOnlyList<string> All = [SwissQrBill, SepaSdd, FatturaPa, Stripe, Manual];

    /// <summary>The channels of a jurisdiction, the default first.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>The channels.</returns>
    public static IReadOnlyList<string> AllowedFor(string jurisdiction) =>
        string.Equals(jurisdiction, AssociationJurisdiction.Switzerland, StringComparison.Ordinal)
            ? [SwissQrBill, Manual]
            : [SepaSdd, FatturaPa, Stripe, Manual];
}
