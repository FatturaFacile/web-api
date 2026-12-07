// <copyright file="SwissVatLedgerFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The VAT flows of a period as the general ledger records them: the sales and purchase lines for the calculation and the totals of
/// the output and input VAT accounts for the reconciliation.
/// </summary>
/// <param name="Sales">The sales lines (one per output VAT posting).</param>
/// <param name="Purchases">The purchase lines (one per input VAT posting).</param>
/// <param name="OutputTax">The output VAT: credit minus debit on the output VAT accounts.</param>
/// <param name="InputTax">The input VAT: debit minus credit on the input VAT accounts.</param>
public sealed record SwissVatLedgerFlow(
    IReadOnlyList<SwissVatSaleLineInput> Sales,
    IReadOnlyList<SwissVatPurchaseLineInput> Purchases,
    decimal OutputTax,
    decimal InputTax);
