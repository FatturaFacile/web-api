// <copyright file="EbillFallbackChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The paper or e-mail channels an invoice goes through when its debtor cannot receive an eBill.</summary>
public static class EbillFallbackChannels
{
    /// <summary>An e-mail with the QR-bill.</summary>
    public const string EmailQrBill = "email_qr_bill";

    /// <summary>A postal letter with the payment slip.</summary>
    public const string PostalMod190 = "postal_mod190";

    /// <summary>Both the e-mail and the letter.</summary>
    public const string Both = "both";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [EmailQrBill, PostalMod190, Both];
}
