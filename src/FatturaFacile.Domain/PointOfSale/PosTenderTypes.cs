// <copyright file="PosTenderTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>Tender types of a payment line.</summary>
public static class PosTenderTypes
{
    /// <summary>Cash.</summary>
    public const string Cash = "cash";

    /// <summary>Card terminal.</summary>
    public const string CardEft = "card_eft";

    /// <summary>TWINT.</summary>
    public const string Twint = "twint";

    /// <summary>Gift card or voucher.</summary>
    public const string GiftCard = "gift_card";

    /// <summary>Loyalty points.</summary>
    public const string LoyaltyPoints = "loyalty_points";

    /// <summary>Charged to the customer account.</summary>
    public const string CustomerAccount = "customer_account";

    /// <summary>Gets every tender.</summary>
    public static IReadOnlyList<string> All { get; } = [Cash, CardEft, Twint, GiftCard, LoyaltyPoints, CustomerAccount];
}
