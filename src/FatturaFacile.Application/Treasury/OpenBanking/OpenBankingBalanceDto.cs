// <copyright file="OpenBankingBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>The balance of a consented account.</summary>
/// <param name="Iban">The IBAN.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Balance">The balance.</param>
public sealed record OpenBankingBalanceDto(string Iban, string Currency, decimal Balance);
