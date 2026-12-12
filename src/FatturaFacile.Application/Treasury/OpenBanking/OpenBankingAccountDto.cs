// <copyright file="OpenBankingAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>The balance and the movements of a consented account.</summary>
/// <param name="Balance">The balance.</param>
/// <param name="Transactions">The movements.</param>
public sealed record OpenBankingAccountDto(OpenBankingBalanceDto Balance, IReadOnlyList<OpenBankingTransactionDto> Transactions);
