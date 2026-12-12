// <copyright file="TreasuryTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// An internal transfer between two bank accounts of the company.
/// </summary>
/// <param name="FromBankAccountId">The bank account the money leaves.</param>
/// <param name="ToBankAccountId">The bank account the money reaches.</param>
/// <param name="Amount">The positive amount.</param>
/// <param name="Date">The day of the transfer.</param>
/// <param name="Description">The description, or <see langword="null"/> for the default one.</param>
/// <param name="IdempotencyKey">The client key.</param>
public sealed record TreasuryTransfer(Guid FromBankAccountId, Guid ToBankAccountId, decimal Amount, DateOnly Date, string? Description, string IdempotencyKey);
