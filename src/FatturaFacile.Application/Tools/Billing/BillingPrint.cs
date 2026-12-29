// <copyright file="BillingPrint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The content of an invoice or quote, rewritten with the characters that can be printed.</summary>
/// <param name="Sender">The sender.</param>
/// <param name="Contact">The e-mail address and phone number of the sender.</param>
/// <param name="VatNumber">The VAT number, empty without VAT.</param>
/// <param name="Customer">The customer.</param>
/// <param name="Number">The number.</param>
/// <param name="Lines">The lines that are printed.</param>
/// <param name="Notes">The lines of the notes.</param>
public sealed record BillingPrint(
    SwissQrBillAddress Sender,
    string Contact,
    string VatNumber,
    SwissQrBillAddress Customer,
    string Number,
    IReadOnlyList<BillingPrintLine> Lines,
    IReadOnlyList<string> Notes);
