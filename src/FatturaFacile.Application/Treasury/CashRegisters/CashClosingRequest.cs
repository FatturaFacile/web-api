// <copyright file="CashClosingRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// The closing of a day of a cash register.
/// </summary>
/// <param name="CashRegisterId">The cash register.</param>
/// <param name="Date">The day to close.</param>
/// <param name="CountedBalance">The cash counted in the till.</param>
/// <param name="Notes">The notes, if any.</param>
public sealed record CashClosingRequest(Guid CashRegisterId, DateOnly Date, decimal CountedBalance, string? Notes);
