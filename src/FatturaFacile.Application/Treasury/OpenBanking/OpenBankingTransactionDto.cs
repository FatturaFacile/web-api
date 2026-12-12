// <copyright file="OpenBankingTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>A booked movement of a consented account.</summary>
/// <param name="ExternalId">The identifier at the provider.</param>
/// <param name="BookedAt">The booking day.</param>
/// <param name="Amount">The amount, negative when the money leaves.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Description">The description.</param>
/// <param name="CounterpartName">The counterparty.</param>
/// <param name="CounterpartIban">The IBAN of the counterparty.</param>
/// <param name="Reference">The reference.</param>
public sealed record OpenBankingTransactionDto(
    string ExternalId,
    DateOnly BookedAt,
    decimal Amount,
    string Currency,
    string? Description,
    string? CounterpartName,
    string? CounterpartIban,
    string? Reference);
