// <copyright file="ExpenseLineFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>What the fiscal rules of a jurisdiction need to know about an expense line.</summary>
/// <param name="CategoryCode">The category.</param>
/// <param name="IsMeal">True for a meal.</param>
/// <param name="IsLodging">True for lodging.</param>
/// <param name="IsTransport">True for a transport.</param>
/// <param name="CategoryVatRecoverable">True when the category allows the recovery of the VAT.</param>
/// <param name="PaymentMethod">The payment method.</param>
/// <param name="DeclaredTraceable">True when the employee declared a traceable payment.</param>
/// <param name="AmountInBase">The amount in the currency of the report.</param>
/// <param name="VatAmount">The VAT amount in the currency of the report.</param>
/// <param name="MerchantTaxId">The tax number of the merchant.</param>
/// <param name="BlockNonTraceable">True when a payment that cannot be traced blocks the submission.</param>
public sealed record ExpenseLineFacts(
    string CategoryCode,
    bool IsMeal,
    bool IsLodging,
    bool IsTransport,
    bool CategoryVatRecoverable,
    string PaymentMethod,
    bool DeclaredTraceable,
    decimal AmountInBase,
    decimal VatAmount,
    string? MerchantTaxId,
    bool BlockNonTraceable);
