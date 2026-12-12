// <copyright file="OpenBankingPaymentOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>A payment to initiate at a provider.</summary>
/// <param name="DebtorIban">The IBAN of the account.</param>
/// <param name="CreditorIban">The IBAN of the creditor.</param>
/// <param name="CreditorName">The name of the creditor.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RemittanceInformation">The remittance information, if any.</param>
public sealed record OpenBankingPaymentOrder(string DebtorIban, string CreditorIban, string CreditorName, decimal Amount, string Currency, string? RemittanceInformation);
