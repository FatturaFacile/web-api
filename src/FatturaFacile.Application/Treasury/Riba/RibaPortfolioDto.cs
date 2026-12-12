// <copyright file="RibaPortfolioDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// The Ri.Ba. portfolio (Laravel "RibaPortfolioController::portfolio"): count and amount of the receipts by status, and the receipts that
/// still wait for an outcome, by due date.
/// </summary>
/// <param name="ByStatus">The totals, keyed by the status of the receipts (only the statuses that occur).</param>
/// <param name="OpenReceipts">The pending and presented receipts, by due date.</param>
public sealed record RibaPortfolioDto(IReadOnlyDictionary<string, RibaStatusTotalDto> ByStatus, IReadOnlyList<RibaOpenReceiptDto> OpenReceipts);
