// <copyright file="PaymentBatchMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The payment methods of a payment batch (Laravel "StorePaymentBatchRequest").
/// </summary>
public static class PaymentBatchMethods
{
    /// <summary>A SEPA credit transfer.</summary>
    public const string SepaCreditTransfer = "sepa_credit_transfer";

    /// <summary>A SEPA instant credit transfer.</summary>
    public const string SepaInstant = "sepa_instant";

    /// <summary>A SEPA direct debit.</summary>
    public const string SepaDirectDebit = "sepa_direct_debit";

    /// <summary>A Swiss credit transfer with a QR bill.</summary>
    public const string SwissQrPain001 = "swiss_qr_pain001";

    /// <summary>A Ri.Ba. collection: it has its own file and outcome.</summary>
    public const string Riba = "riba";

    /// <summary>An F24 tax payment.</summary>
    public const string F24 = "f24";

    /// <summary>Gets every method, as the form accepts them.</summary>
    public static IReadOnlyList<string> All { get; } = [SepaCreditTransfer, SepaInstant, SepaDirectDebit, SwissQrPain001, Riba, F24];
}
