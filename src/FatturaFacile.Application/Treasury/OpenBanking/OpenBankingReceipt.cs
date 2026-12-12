// <copyright file="OpenBankingReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>The answer of a provider to a payment.</summary>
/// <param name="ExternalPaymentId">The identifier at the provider.</param>
/// <param name="Status">The status.</param>
public sealed record OpenBankingReceipt(string ExternalPaymentId, string Status);
