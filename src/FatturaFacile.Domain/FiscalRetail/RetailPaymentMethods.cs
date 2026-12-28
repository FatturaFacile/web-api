// <copyright file="RetailPaymentMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The payment methods of a retail ticket.</summary>
public static class RetailPaymentMethods
{
    /// <summary>Cash; it may exceed what is due, the excess is the change.</summary>
    public const string Cash = "cash";

    /// <summary>Payment card.</summary>
    public const string Card = "card";

    /// <summary>TWINT.</summary>
    public const string Twint = "twint";

    /// <summary>Mobile payment.</summary>
    public const string Mobile = "mobile";

    /// <summary>Gift card.</summary>
    public const string GiftCard = "gift_card";

    /// <summary>Voucher.</summary>
    public const string Voucher = "voucher";

    /// <summary>Store credit.</summary>
    public const string StoreCredit = "store_credit";

    /// <summary>Bank transfer, left on the customer account until it arrives.</summary>
    public const string BankTransfer = "bank_transfer";

    /// <summary>Anything else, left on the customer account.</summary>
    public const string Other = "other";

    /// <summary>Gets all methods.</summary>
    public static IReadOnlyList<string> All { get; } = [Cash, Card, Twint, Mobile, GiftCard, Voucher, StoreCredit, BankTransfer, Other];

    /// <summary>Gets the methods that spend a card of the shop and need its code.</summary>
    public static IReadOnlyList<string> Prepaid { get; } = [GiftCard, Voucher, StoreCredit];
}
