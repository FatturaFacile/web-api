// <copyright file="Pain002TransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// One payment of a pain.002 status report.
/// </summary>
/// <param name="EndToEndId">The end-to-end identification of the original transfer.</param>
/// <param name="Status">The status code of the transfer (for example "ACCP" or "RJCT").</param>
/// <param name="Outcome">The outcome: "accepted", "rejected" or "pending".</param>
/// <param name="ReasonCode">The reason code of a rejection, or <see langword="null"/>.</param>
public sealed record Pain002TransactionDto(string? EndToEndId, string Status, string Outcome, string? ReasonCode);
