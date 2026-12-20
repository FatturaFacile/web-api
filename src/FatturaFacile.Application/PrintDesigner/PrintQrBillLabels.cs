// <copyright file="PrintQrBillLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The standard texts of the Swiss payment part (receipt and payment section), translated by the keys printDesigner.qrBill.*.</summary>
public static class PrintQrBillLabels
{
    /// <summary>The title of the receipt.</summary>
    public const string Receipt = "Receipt";

    /// <summary>The title of the payment section.</summary>
    public const string PaymentPart = "PaymentPart";

    /// <summary>The heading of the account and creditor.</summary>
    public const string AccountPayableTo = "AccountPayableTo";

    /// <summary>The heading of the payment reference.</summary>
    public const string Reference = "Reference";

    /// <summary>The heading of the additional information.</summary>
    public const string AdditionalInformation = "AdditionalInformation";

    /// <summary>The heading of the debtor.</summary>
    public const string PayableBy = "PayableBy";

    /// <summary>The heading of the blank field for a debtor that is not known.</summary>
    public const string PayableByNameAddress = "PayableByNameAddress";

    /// <summary>The heading of the currency.</summary>
    public const string Currency = "Currency";

    /// <summary>The heading of the amount.</summary>
    public const string Amount = "Amount";

    /// <summary>The caption of the acceptance point.</summary>
    public const string AcceptancePoint = "AcceptancePoint";

    /// <summary>Gets the keys of the texts.</summary>
    public static IReadOnlyList<string> Keys { get; } =
        [Receipt, PaymentPart, AccountPayableTo, Reference, AdditionalInformation, PayableBy, PayableByNameAddress, Currency, Amount, AcceptancePoint];

    /// <summary>Gets the English text of a label, used when a translation is missing.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The text.</returns>
    public static string English(string key) => key switch
    {
        Receipt => "Receipt",
        PaymentPart => "Payment part",
        AccountPayableTo => "Account / Payable to",
        Reference => "Reference",
        AdditionalInformation => "Additional information",
        PayableBy => "Payable by",
        PayableByNameAddress => "Payable by (name/address)",
        Currency => "Currency",
        Amount => "Amount",
        AcceptancePoint => "Acceptance point",
        _ => key,
    };

    /// <summary>Gets the translation key of a label.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The key of the translation.</returns>
    public static string TranslationKey(string key) => "printDesigner.qrBill." + key;
}
