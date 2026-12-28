// <copyright file="RetailGiftCardTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The kinds of prepaid card.</summary>
public static class RetailGiftCardTypes
{
    /// <summary>A gift card.</summary>
    public const string GiftCard = "gift_card";

    /// <summary>A voucher.</summary>
    public const string Voucher = "voucher";

    /// <summary>Store credit.</summary>
    public const string StoreCredit = "store_credit";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [GiftCard, Voucher, StoreCredit];
}
