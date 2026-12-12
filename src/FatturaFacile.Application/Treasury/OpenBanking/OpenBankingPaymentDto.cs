// <copyright file="OpenBankingPaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>A payment initiated at a provider.</summary>
/// <param name="Id">The payment.</param>
/// <param name="CreditorIban">The IBAN of the creditor.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExternalPaymentId">The identifier at the provider.</param>
/// <param name="Status">The status.</param>
public sealed record OpenBankingPaymentDto(Guid Id, string CreditorIban, decimal Amount, string Currency, string ExternalPaymentId, string Status);
