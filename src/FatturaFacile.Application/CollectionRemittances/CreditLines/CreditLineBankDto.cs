// <copyright file="CreditLineBankDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>The castelletto of one bank account.</summary>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="BankName">The bank.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="Currency">The currency of the account.</param>
/// <param name="Lines">The active credit lines.</param>
/// <param name="WorstTrafficLight">The worst light of the lines.</param>
/// <param name="ActiveBatches">The remittances that still hold the lines.</param>
public sealed record CreditLineBankDto(
    Guid BankAccountId,
    string? BankName,
    string? Iban,
    string? Currency,
    IReadOnlyList<CreditLineDto> Lines,
    string WorstTrafficLight,
    IReadOnlyList<ActiveBatchDto> ActiveBatches);
